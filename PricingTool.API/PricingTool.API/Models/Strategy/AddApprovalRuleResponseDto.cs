namespace PricingTool.API.Models.Strategy
{
    public class AddApprovalRuleResponseDto
    {
        // Returns ApprovalRuleID from the stored proc RETURN (or 0 if not inserted)
        public int ApprovalRuleId { get; set; }
        public bool Success => ApprovalRuleId > 0;
    }
}
