namespace PricingTool.API.Models.Strategy
{
    public class GetAllSegmentsRequestDto
    {
        public int CountryId { get; set; }
        public bool Deleted { get; set; } = false;
    }
}
