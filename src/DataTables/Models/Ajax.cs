using Newtonsoft.Json;
using RazorKit.DataTables.Converters;

namespace RazorKit.DataTables.Models
{
    internal class AjaxSource
    {
        internal string ReloadElement { get; set; }
        internal bool ResetPaging { get; set; }
        internal bool CancelPrevious { get; set; }
        internal string ErrorHandler { get; set; }
        internal System.Collections.Generic.Dictionary<string, string> Parameters { get; } =
            new System.Collections.Generic.Dictionary<string, string>();
        public int? Timeout { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string BeforeSend { get; set; }

        internal AjaxSource Copy() => (AjaxSource)MemberwiseClone();

        public string Url { get; set; }
        public string Type { get; set; }
        internal Convention Convention { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string Data { get; set; }
    }
}
