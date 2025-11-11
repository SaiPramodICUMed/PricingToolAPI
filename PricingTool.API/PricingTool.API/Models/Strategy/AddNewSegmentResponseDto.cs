namespace PricingTool.API.Models.Strategy
{
    public class AddNewSegmentResponseDto
    {
        public string Message { get; set; } = string.Empty;

        // Convenience flag
        public bool Success => string.Equals(Message, "success", System.StringComparison.OrdinalIgnoreCase);
    }
}
