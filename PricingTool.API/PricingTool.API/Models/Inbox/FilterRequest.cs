namespace PricingTool.API.Models.Inbox
{
    public class FilterRequest
    {
        public string ViewName { get; set; }
        public int FirstRow { get; set; }
        public int LastRow { get; set; }
        public string SortBy { get; set; }
        public string SortByDirection { get; set; }
        public string Filter { get; set; }
        public string FieldList { get; set; } = "*";
        public int? Timeout { get; set; }
    }
}
