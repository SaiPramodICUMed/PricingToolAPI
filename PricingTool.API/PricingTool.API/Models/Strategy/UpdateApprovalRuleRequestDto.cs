namespace PricingTool.API.Models.Strategy
{
    public class UpdateApprovalRuleRequestDto
    {
        public int UserID { get; set; }
        public int ApprovalRuleID { get; set; }
        public decimal Parameter { get; set; }
        public int Level { get; set; }
    }
}
