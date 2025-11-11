namespace PricingTool.API.Models.Strategy
{
    public class GetAllCustomersBySegmentTypeRequestDto
    {
        public int SegmentType { get; set; }
        public int UserId { get; set; }
        public int? SelectedCountryId { get; set; }
    }
}
