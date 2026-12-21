using RazorKit.DataTables.Data;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace RazorKit.DataTables
{
    /// <summary>Server-side DataTables query extensions.</summary>
    public static class RKDataExtensions
    {
        /// <summary>
        /// Filters, orders and pages a query. Counts are calculated before paging.
        /// A length of -1 requests all matching rows.
        /// </summary>
        public static DataResult<T> ToDataResult<T>(this IQueryable<T> query, DataRequest request) where T : class
        {
            if (query == null) throw new ArgumentNullException(nameof(query));
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (request.Start < 0) throw new ArgumentOutOfRangeException(nameof(request.Start));
            if (request.Length < -1) throw new ArgumentOutOfRangeException(nameof(request.Length));

            var predicate = ExpressionBuilder.Predicate<T>(request);
            var total = query.Count();
            if (predicate != null) query = query.Where(predicate);
            var filtered = predicate == null ? total : query.Count();

            query = ApplyOrdering(query, request);
            if (request.ShouldPage)
            {
                query = query.Skip(request.Start).Take(request.Length);
            }

            return new DataResult<T>
            {
                draw = request.Draw,
                recordsTotal = total,
                recordsFiltered = filtered,
                data = query.ToList()
            };
        }

        private static IQueryable<T> ApplyOrdering<T>(IQueryable<T> query, DataRequest request)
        {
            if (request.Columns == null || request.Columns.Count == 0) return query;

            IOrderedQueryable<T> ordered = null;
            if (request.Order != null)
            {
                foreach (var order in request.Order)
                {
                    if (order == null || order.Column < 0 || order.Column >= request.Columns.Count) continue;
                    var column = request.Columns[order.Column];
                    if (column?.Orderable != true) continue;
                    var property = ExpressionBuilder.ColumnProperty<T>(column);
                    if (property == null) continue;

                    var descending = string.Equals(order.Dir, "desc", StringComparison.OrdinalIgnoreCase);
                    if (!descending && !string.Equals(order.Dir, "asc", StringComparison.OrdinalIgnoreCase)) continue;
                    ordered = Sort(ordered ?? query, property, descending, ordered != null);
                }
            }
            if (ordered != null) return ordered;

            // Skip command columns and missing properties when choosing a default sort.
            foreach (var column in request.Columns)
            {
                if (column?.Orderable != true) continue;
                var property = ExpressionBuilder.ColumnProperty<T>(column);
                if (property != null) return Sort(query, property, false, false);
            }
            return query;
        }

        private static IOrderedQueryable<T> Sort<T>(IQueryable<T> query, PropertyInfo property, bool descending, bool thenBy)
        {
            var method = thenBy
                ? (descending ? nameof(Queryable.ThenByDescending) : nameof(Queryable.ThenBy))
                : (descending ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy));
            var row = Expression.Parameter(typeof(T), "row");
            var key = Expression.Lambda(Expression.Property(row, property), row);
            var call = Expression.Call(typeof(Queryable), method, new[] { typeof(T), property.PropertyType },
                query.Expression, Expression.Quote(key));
            return (IOrderedQueryable<T>)query.Provider.CreateQuery<T>(call);
        }
    }
}
