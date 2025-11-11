namespace PricingTool.API.Models.Strategy
{
    public class AddAccountToSegmentRequestDto
    {
        public string ID { get; set; }
        public string Segment { get; set; }
        // stored proc uses varchar(1) for SegmentType, keep it string here
        public string SegmentType { get; set; } = "1";
    }
}
