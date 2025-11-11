namespace PricingTool.API.Models.Strategy
{
    public class DeleteSegmentResponseDto
    {
        // Stored proc returns 1 on success, 0 on failure
        public int ReturnCode { get; set; }
        public bool Success => ReturnCode == 1;
    }
}
