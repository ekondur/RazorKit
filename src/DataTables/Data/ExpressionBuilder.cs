using System;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Linq;
using System.Reflection;

namespace RazorKit.DataTables.Data
{
    internal static class ExpressionBuilder
    {
        internal static PropertyInfo ColumnProperty<T>(DataColumn column)
        {
            // Name can be a display alias; Data normally contains the JSON property name.
            return Property<T>(column.Name) ?? Property<T>(column.Data);
        }

        private static PropertyInfo Property<T>(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;

            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public;
            PropertyInfo property;
            try
            {
                property = typeof(T).GetProperty(name, flags) ??
                    typeof(T).GetProperty(name, flags | BindingFlags.IgnoreCase);
            }
            catch (AmbiguousMatchException)
            {
                return null;
            }
            return property?.GetGetMethod() != null && property.GetIndexParameters().Length == 0
                ? property : null;
        }

        internal static Expression<Func<T, bool>> Predicate<T>(DataRequest request)
        {
            var row = Expression.Parameter(typeof(T), "row");
            Expression required = null;
            Expression global = null;

            if (request.Filters != null)
            {
                foreach (var filter in request.Filters)
                {
                    if (filter == null) continue;
                    var property = Property<T>(filter.Field);
                    var condition = Compare(row, property, filter.Operand, filter.Value, filter.Values);
                    required = required == null ? condition : Expression.AndAlso(required, condition);
                }
            }

            var search = request.Search?.Value;
            if (request.Columns != null)
            {
                foreach (var column in request.Columns)
                {
                    if (column?.Searchable != true) continue;
                    if (string.IsNullOrEmpty(search) && string.IsNullOrEmpty(column.Search?.Value)) continue;
                    var property = ColumnProperty<T>(column);
                    var operand = property?.PropertyType == typeof(string) ? DataOperand.Contains : DataOperand.Equal;
                    if (!string.IsNullOrEmpty(search))
                    {
                        var condition = Compare(row, property, operand, search);
                        global = global == null ? condition : Expression.OrElse(global, condition);
                    }
                    if (!string.IsNullOrEmpty(column.Search?.Value))
                    {
                        var condition = Compare(row, property, operand, column.Search.Value);
                        required = required == null ? condition : Expression.AndAlso(required, condition);
                    }
                }
            }

            // Global terms match any searchable column; all column and explicit filters must match.
            var body = global == null ? required : required == null ? global : Expression.AndAlso(global, required);
            return body == null ? null : Expression.Lambda<Func<T, bool>>(body, row);
        }

        private static object ConvertValue(Type type, string value)
        {
            if (value == null) return null;
            var converter = TypeDescriptor.GetConverter(type);
            if (!converter.CanConvertFrom(typeof(string))) return null;

            try
            {
                return converter.ConvertFromInvariantString(value);
            }
            catch (Exception ex) when (ex is FormatException || ex is ArgumentException ||
                                       ex is OverflowException || ex is NotSupportedException ||
                                       ex.InnerException is FormatException || ex.InnerException is OverflowException)
            {
                return null;
            }
        }

        private static Expression Compare(ParameterExpression row, PropertyInfo property, DataOperand operand,
            string value, string[] values = null)
        {
            // An invalid comparison cannot match, even for a negative filter.
            if (property == null) return Expression.Constant(false);
            var member = Expression.Property(row, property);
            var type = Nullable.GetUnderlyingType(member.Type) ?? member.Type;
            if (operand == DataOperand.IsNull)
            {
                if (type == member.Type && type.IsValueType) return Expression.Constant(false);
                return Expression.Equal(member, Expression.Constant(null, member.Type));
            }
            if (operand == DataOperand.Between)
            {
                if (values?.Length != 2) return Expression.Constant(false);
                return Expression.AndAlso(
                    Compare(row, property, DataOperand.GreaterThanOrEqual, values[0]),
                    Compare(row, property, DataOperand.LessThanOrEqual, values[1]));
            }
            if (operand == DataOperand.In || operand == DataOperand.NotIn)
            {
                if (values == null || values.Length == 0) return Expression.Constant(false);
                var set = Array.CreateInstance(member.Type, values.Length);
                for (int i = 0; i < values.Length; i++)
                {
                    var item = ConvertValue(type, values[i]);
                    if (item == null) return Expression.Constant(false);
                    set.SetValue(item, i);
                }
                Expression contains = Expression.Call(typeof(Enumerable), nameof(Enumerable.Contains),
                    new[] { member.Type }, Expression.Constant(set), member);
                return operand == DataOperand.In ? contains : Expression.Not(contains);
            }

            var converted = ConvertValue(type, value);
            if (converted == null) return Expression.Constant(false);
            Expression constant = Expression.Constant(converted, type);
            if (type != member.Type) constant = Expression.Convert(constant, member.Type);

            try
            {
                switch (operand)
                {
                    case DataOperand.Equal: return Expression.Equal(member, constant);
                    case DataOperand.NotEqual: return Expression.NotEqual(member, constant);
                    case DataOperand.GreaterThan: return Expression.GreaterThan(member, constant);
                    case DataOperand.GreaterThanOrEqual: return Expression.GreaterThanOrEqual(member, constant);
                    case DataOperand.LessThan: return Expression.LessThan(member, constant);
                    case DataOperand.LessThanOrEqual: return Expression.LessThanOrEqual(member, constant);
                    case DataOperand.Contains:
                    case DataOperand.StartsWith:
                    case DataOperand.EndsWith:
                        if (type != typeof(string)) return Expression.Constant(false);
                        return Expression.AndAlso(
                            Expression.NotEqual(member, Expression.Constant(null, typeof(string))),
                            Expression.Call(member, operand.ToString(), null, constant));
                    default: return Expression.Constant(false);
                }
            }
            catch (InvalidOperationException)
            {
                // The operator is not defined for this property type.
                return Expression.Constant(false);
            }
        }
    }
}
