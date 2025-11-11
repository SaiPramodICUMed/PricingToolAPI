namespace PricingTool.API.Models.Strategy
{
    public class ApprovalRuleDto
    {
        public int ApprovalRuleId { get; set; }
        public int ApprovalId { get; set; }
        public string ApprovalName { get; set; }
        public string ApprovalControl { get; set; }
        public int CountryId { get; set; }
        public string ControlCode { get; set; }
        public decimal Parameter { get; set; }
        public string CountryName { get; set; }
        public int ParameterType { get; set; }
        public int ApprovalLevel { get; set; }
        public int HasTaskType { get; set; }
    }
}
