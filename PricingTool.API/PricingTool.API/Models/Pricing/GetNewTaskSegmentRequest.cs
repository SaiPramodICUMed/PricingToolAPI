namespace PricingTool.API.Models.Pricing
{
    public class GetNewTaskSegmentRequest
    {
        public int UserId { get; set; }
        public int CountryId { get; set; }
        public int CreateTaskType { get; set; }
        public List<int> AccountIds { get; set; }
        public List<int> SiteIds { get; set; }
        public List<PriceListIdCheckedId> PriceLists { get; set; }
        public int? GroupId { get; set; }
    }
}
