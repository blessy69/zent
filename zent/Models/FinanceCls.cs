namespace zent.Models
{
    public class FinanceCls
    {
        // User & Account details (for input/output)
        public int User_Id { get; set; }
        public int regId {  get; set; }
        public string? UName { set; get; }
        public int age { set; get; }
        public string? phone {  set; get; }
        public string? email { set; get; }
        public string? gender {  set; get; }
        public string? username {  set; get; }
        public string? Passw {  set; get; }
        public string? ltype {  set; get; }
        public int AccId { get; set; }
        public string? AccType { get; set; } // Account type name (e.g., 'Cash', 'Savings')
        public decimal CurBalance { get; set; } // Use decimal for currency

        // Transaction details (for input/output)
        public int TId { get; set; }
        public int CId { get; set; }
        public string? CName { get; set; } // Category Name
        public decimal Amount { get; set; }
        public string? Descri { get; set; }
        public DateTime TDate { get; set; } // Assuming TDate is a date column
        public string? TType { get; set; } // 'Income' or 'Expense'
        public List<FinanceCls> TransactionList { get; set; } = new List<FinanceCls>();
        public List<FinanceCls> AccountBalanceList { get; set; } = new List<FinanceCls>();
        public List<FinanceCls>? AccountList { get; set; }

        // Holds the list of categories for the Category Dropdown
        public List<FinanceCls>? CategoryList { get; set; }
    }
}
