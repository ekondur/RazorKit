using System;
using System.Linq;

namespace RazorKit.DataTables.Builders
{
    /// <summary>Configures the control used to filter a column.</summary>
    public sealed class ColumnFilterBuilder
    {
        internal string Kind { get; private set; }
        internal object Options { get; private set; }
        internal string ElementId { get; private set; }

        private void Configure(string kind)
        {
            if (Kind != null) throw new InvalidOperationException("Choose one filter per column.");
            Kind = kind;
        }

        /// <summary>Match a substring.</summary>
        public void Text() => Configure("text");

        /// <summary>Filter by minimum and maximum values.</summary>
        public void NumberRange() => Configure("number");

        /// <summary>Filter by calendar dates, including the end date.</summary>
        public void DateRange() => Configure("date");

        /// <summary>Choose true, false or all rows.</summary>
        public void Boolean() => Configure("boolean");

        /// <summary>Choose a named enum value, using its numeric representation.</summary>
        public void Enum<TEnum>() where TEnum : struct, System.Enum
        {
            Configure("enum");
            Options = System.Enum.GetValues(typeof(TEnum)).Cast<TEnum>()
                .Select(item => new { value = item.ToString("D"), label = item.ToString() });
        }

        /// <summary>Match one or more selected values.</summary>
        public void MultiSelect(params string[] values)
        {
            if (values == null || values.Length == 0 || values.Any(string.IsNullOrEmpty))
                throw new ArgumentException("Supply non-empty options.", nameof(values));
            Configure("multi");
            Options = values.Distinct().Select(value => new { value, label = value });
        }

        /// <summary>Use a select rendered by Html.TomSelect before this table.</summary>
        public void TomSelect(string elementId)
        {
            if (string.IsNullOrWhiteSpace(elementId)) throw new ArgumentException(nameof(elementId));
            Configure("multi");
            ElementId = elementId;
        }
    }
}
