namespace PricingTool.API.Models.Pricing
{
    public class GetNewTaskSegmentIdResponseDto
    {
        // The stored procedure returns the chosen SegmentId via RETURN:
        // -2 = ambiguous / not found per SP, otherwise positive segment id
        public int SegmentId { get; set; }
        public bool Success => SegmentId > 0;
    }
}
