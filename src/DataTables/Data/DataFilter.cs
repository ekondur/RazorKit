namespace RazorKit.DataTables.Data
{
    public class DataFilter
    {
        public string Field { get; set; }
        public string Value { get; set; }
        /// <summary>Range endpoints or set members supplied by the client.</summary>
        public string[] Values { get; set; }
        public DataOperand Operand { get; set; }
    }
}
