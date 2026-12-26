using Newtonsoft.Json;
using RazorKit.DataTables.Converters;
using System.Collections.Generic;
using System.Linq;

namespace RazorKit.DataTables.Models
{
    internal class DatatableJs
    {
        public object ColumnControl { get; set; }
        internal DatatableJs CopyForRender()
        {
            // Rendering only modifies the Ajax callback and the column list.
            var copy = (DatatableJs)MemberwiseClone();
            copy.Ajax = Ajax?.Copy();
            copy.Columns = Columns.Select(column => column.Copy()).ToList();
            return copy;
        }

        public bool? Processing { get; set; }
        public bool? ScrollX { get; set; }
        public bool? StateSave { get; set; }
        public bool? ServerSide { get; set; }
        public bool? Ordering { get; set; }
        public int? SearchDelay { get; set; }
        internal string ClearFiltersText { get; set; } = "Clear all filters";
        public bool? Searching { get; set; }
        public object Search { get; set; }
        public bool? Paging { get; set; }
        public string Dom { get; set; }
        public string Caption { get; set; }
        public int? PageLength { get; set; }

        public IList<object[]> Order { get; set; }
        public IList<object> Data { get; set; }
        public IList<Column> Columns { get; set; } = new List<Column>();
        public IList<IList<object>> LengthMenu { get; set; }
        public IList<object> Buttons { get; set; }

        public Language Language { get; set; }
        public AjaxSource Ajax { get; set; }

        public Dictionary<string, object> Layout { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string CreatedRow { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string DrawCallback { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string FooterCallback { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string FormatNumber { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string HeaderCallback { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string InfoCallback { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string PreDrawCallback { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string RowCallback { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string StateLoadCallback { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string StateLoadParams { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string StateLoaded { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string StateSaveCallback { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string StateSaveParams { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string InitComplete { get; set; }

        public object Select { get; set; }
        public object ColReorder { get; set; }
        public object RowReorder { get; set; }
        public object RowGroup { get; set; }
        public object Keys { get; set; }
        public object FixedColumns { get; set; }
        public object FixedHeader { get; set; }
        public object Responsive { get; set; }
        public object AutoFill { get; set; }

        internal string Style { get; set; } = "display dataTable";
        internal IList<Filter> Filters { get; set; } = new List<Filter>();
        internal string Name { get; set; } = "DataTableId";
        internal IList<Command> Commands { get; set; } = new List<Command>();
        internal CommandGroup CommandGroup { get; set; }
    }
}
