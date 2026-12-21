using Newtonsoft.Json;
using RazorKit.DataTables.Converters;

namespace RazorKit.DataTables.Models
{
    internal class AjaxSource
    {
        internal AjaxSource Copy() => (AjaxSource)MemberwiseClone();

        public string Url { get; set; }
        public string Type { get; set; }
        internal Convention Convention { get; set; }

        [JsonConverter(typeof(NoQuotesStringConverter))]
        public string Data { get; set; }
    }
}
