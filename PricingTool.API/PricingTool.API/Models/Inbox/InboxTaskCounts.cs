namespace PricingTool.API.Models.Inbox
{
    public class InboxTaskCounts
    {
        public int Inbox { get; set; }
        public int InProgress { get; set; }
        public int Draft { get; set; }
        public int AwaitingResults { get; set; }
    }
}
