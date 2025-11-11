namespace PricingTool.API.Models.Strategy
{
    public class SegmentDto
    {
        public int SegmentId { get; set; }
        public string SegmentName { get; set; }
        public int CountryId { get; set; }
        public int SegmentTypeId { get; set; }
        public string SegmentTypeName { get; set; }
        public string CountryName { get; set; }
        public string Reference { get; set; }
        public bool Deleted { get; set; }
        public string Description { get; set; }
        // Add other fields from dbo.Segments, dbo.lkpSegmentType, and dbo.Countries as needed
    }
}
