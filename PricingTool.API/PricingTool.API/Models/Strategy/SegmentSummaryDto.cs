namespace PricingTool.API.Models.Strategy
{
    public class SegmentSummaryDto
    {
        public string SegmentName { get; set; }
        public decimal Value { get; set; }
        public decimal ValueForUnknown { get; set; }
    }
}
