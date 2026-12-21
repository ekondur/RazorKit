using RazorKit.DataTables.Models;
using RazorKit.DataTables.Utilities;
using System;
using System.Linq.Expressions;
using System.Globalization;

namespace RazorKit.DataTables.Builders
{
    /// <summary>
    /// Filters Configuration.
    /// </summary>
    public class FilterBuilder<T>
    {
        private readonly DatatableJs _datatable;
        private string _field;

        internal FilterBuilder(DatatableJs datatable)
        {
            _datatable = datatable;
        }

        /// <summary>
        /// Add the specified property for filter.
        /// </summary>
        /// <typeparam name="TProp">The type of the property.</typeparam>
        /// <param name="property">The property.</param>
        /// <returns></returns>
        public FilterBuilder<T> Add<TProp>(Expression<Func<T, TProp>> property)
        {
            _field = ExpressionHelpers<T>.PropertyName(property);
            return this;
        }

        private FilterBuilder<T> Append(Operand operand, object value)
        {
            if (_field == null)
                throw new InvalidOperationException("Call Add before choosing a filter operator.");
            if (value == null)
                throw new ArgumentNullException(nameof(value));

            // Preserve precision and the time component across cultures.
            string text;
            if (value is DateTime date)
                text = date.ToString("O", CultureInfo.InvariantCulture);
            else if (value is DateTimeOffset offset)
                text = offset.ToString("O", CultureInfo.InvariantCulture);
            else
                text = Convert.ToString(value, CultureInfo.InvariantCulture);

            _datatable.Filters.Add(new Filter { Field = _field, Operand = operand, Value = text });
            return this;
        }

        /// <summary>
        /// Equals the specified value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public FilterBuilder<T> Equal(object value)
        {
            return Append(Operand.Equal, value);
        }

        /// <summary>
        /// Nots the equal.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public FilterBuilder<T> NotEqual(object value)
        {
            return Append(Operand.NotEqual, value);
        }

        /// <summary>
        /// Greaters the than.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public FilterBuilder<T> GreaterThan(object value)
        {
            return Append(Operand.GreaterThan, value);
        }

        /// <summary>
        /// Determines whether this instance contains the object.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public FilterBuilder<T> Contains(object value)
        {
            return Append(Operand.Contains, value);
        }

        /// <summary>
        /// Endses the with.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public FilterBuilder<T> EndsWith(object value)
        {
            return Append(Operand.EndsWith, value);
        }

        /// <summary>
        /// Greaters the than or equal.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public FilterBuilder<T> GreaterThanOrEqual(object value)
        {
            return Append(Operand.GreaterThanOrEqual, value);
        }

        /// <summary>
        /// Lesses the than.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public FilterBuilder<T> LessThan(object value)
        {
            return Append(Operand.LessThan, value);
        }

        /// <summary>
        /// Lesses the than or equal.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public FilterBuilder<T> LessThanOrEqual(object value)
        {
            return Append(Operand.LessThanOrEqual, value);
        }

        /// <summary>
        /// Startses the with.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public FilterBuilder<T> StartsWith(object value)
        {
            return Append(Operand.StartsWith, value);
        }
    }
}
