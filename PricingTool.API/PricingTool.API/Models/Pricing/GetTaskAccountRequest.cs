namespace PricingTool.API.Models.Pricing
{
    public class GetTaskAccountRequest
    {
        public int UserId { get; set; }
        public List<int> AccountIds { get; set; }
        public List<int> SiteIds { get; set; }
    }
}
