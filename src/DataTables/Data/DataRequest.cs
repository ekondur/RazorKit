using RazorKit.DataTables.Data;
using System.Collections.Generic;

namespace RazorKit.DataTables
{
    /// <summary>
    /// DataRequest Instance
    /// </summary>
    public class DataRequest
    {
        public int Draw { get; set; }
        public int Start { get; set; }
        private int? _length;

        /// <summary>Number of rows to return. Use -1 for all filtered rows.</summary>
        public int Length
        {
            get => _length.GetValueOrDefault();
            set => _length = value;
        }

        // Client-side Ajax requests omit paging fields altogether. An explicit zero is an empty page.
        internal bool ShouldPage => Length != -1 && (_length.HasValue || Draw > 0 || Start > 0);

        public List<DataColumn> Columns { get; set; }
        public List<DataOrder> Order { get; set; }
        public DataSearch Search { get; set; }
        public List<DataFilter> Filters { get; set; }

        public DataRequest()
        {
            Filters = new List<DataFilter>();
            Order = new List<DataOrder>();
            Columns = new List<DataColumn>();
        }
    }
}
