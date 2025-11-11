namespace PricingTool.API.Models.Inbox
{
    public class TaskValueByRoleDto
    {
        public decimal? Value { get; set; }
        public string ApprovalName { get; set; } = string.Empty;
        public int TaskCount { get; set; }
    }
}
