namespace PricingTool.API.Models.Pricing
{
    public class UserApprovalRoleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ApprovalLevel { get; set; }
        public int ApprovalType { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
    }

}
