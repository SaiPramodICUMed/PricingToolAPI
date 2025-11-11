namespace PricingTool.API.Models.Pricing
{
    public class GetUserApprovalRolesRequest
    {
        public int UserId { get; set; }
        public int? TaskId { get; set; }
        public int? CountryId { get; set; }
    }

}
