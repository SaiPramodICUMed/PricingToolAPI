namespace PricingTool.API.Models.Strategy
{
    public class AddApprovalRuleRequestDto
    {
        public int CountryId { get; set; }
        public int ApprovalId { get; set; }
        // ControlCode is CHAR(4) in the DB - keep as string (the SP will accept it)
        public string ControlCode { get; set; } = string.Empty;
        public decimal Parameter { get; set; }
        public int? Level { get; set; }
        public List<int> TaskTypeIDs { get; set; } = new();
    }
}
