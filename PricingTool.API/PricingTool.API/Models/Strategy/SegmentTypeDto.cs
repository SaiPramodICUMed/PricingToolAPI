namespace PricingTool.API.Models.Strategy
{
    public class SegmentTypeDto
    {
        public int SegmentTypeId { get; set; }
        public string SegmentTypeName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        // Add any other fields returned by lkpSegmentType if needed
    }
}
