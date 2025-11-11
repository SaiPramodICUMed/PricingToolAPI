namespace PricingTool.API.Models.Strategy
{
    public class AddNewSegmentRequestDto
    {
        public int SegmentTypeId { get; set; }
        public string SegmentName { get; set; } = string.Empty;
        // Stored proc expects @countryId as varchar(50) - keep it string to match the SP
        public string CountryId { get; set; } = string.Empty;
    }
}
