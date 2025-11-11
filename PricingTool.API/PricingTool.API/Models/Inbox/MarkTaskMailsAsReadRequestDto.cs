namespace PricingTool.API.Models.Inbox
{
    public class MarkTaskMailsAsReadRequestDto
    {
        public int TaskId { get; set; }
        public int UserId { get; set; }
    }
}
