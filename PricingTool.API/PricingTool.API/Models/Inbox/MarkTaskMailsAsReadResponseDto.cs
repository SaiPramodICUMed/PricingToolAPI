namespace PricingTool.API.Models.Inbox
{
    public class MarkTaskMailsAsReadResponseDto
    {
        // Stored proc returns 1 on success per definition
        public int ReturnCode { get; set; }
        public bool Success => ReturnCode == 1;
    }
}
