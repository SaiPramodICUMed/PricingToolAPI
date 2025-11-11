namespace PricingTool.API.Models.Strategy
{
    public class DeleteApprovalRuleResponseDto
    {
        // 1 from SP means success, 0 means failure
        public int ReturnCode { get; set; }
        public bool Success => ReturnCode == 1;
    }
}
