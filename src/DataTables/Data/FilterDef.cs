namespace RazorKit.DataTables.Data
{
    public class FilterDef
    {
        public string Field { get; set; }
        public string Value { get; set; }
        public DataOperand Operand { get; set; }
        public DataOperator Operator { get; set; }
    }

    public enum DataOperand
    {
        Equal,
        NotEqual,
        GreaterThan,
        LessThan,
        GreaterThanOrEqual,
        LessThanOrEqual,
        Contains,
        StartsWith,
        EndsWith,
        /// <summary>Include both endpoints of the range.</summary>
        Between,
        /// <summary>Match any member of a set.</summary>
        In,
        /// <summary>Exclude all members of a set.</summary>
        NotIn,
        /// <summary>Match a null field.</summary>
        IsNull
    }

    public enum DataOperator
    {
        And,
        Or
    }
}
