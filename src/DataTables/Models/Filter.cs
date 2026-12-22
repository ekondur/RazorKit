namespace RazorKit.DataTables.Models
{
    internal class Filter
    {
        public string Field { get; set; }
        public string Value { get; set; }
        [Newtonsoft.Json.JsonProperty(NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore)]
        public string[] Values { get; set; }
        public Operand Operand { get; set; }
    }
}
