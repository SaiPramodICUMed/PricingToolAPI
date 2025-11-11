namespace PricingTool.API.Models.Pricing
{
    public class AddTaskRequest
    {
        public int UserId { get; set; }
        public int HistoryStartDate { get; set; }
        public int HistoryEndDate { get; set; }
        public int SalesHistoryMaxPeriod { get; set; }
        public List<PriceListIdCheckedId> PriceLists { get; set; } = new();
        public List<int> Accounts { get; set; } = new();
        public List<int> Sites { get; set; } = new();
        public int SegmentId { get; set; }
        public int? GroupId { get; set; }
        public string TaskName { get; set; }
        public string CurrencyCode { get; set; }
        public int TaskTypeId { get; set; }
        public int ApprovalId { get; set; }
        public int? CreateTaskType { get; set; }
        public string NewCustomerName { get; set; }
        public int DataSource { get; set; }
        public int Sales { get; set; }
        public int? DirectIndirect { get; set; }
        public int CountryId { get; set; } = -2;
        public DateTime? PriceListExpiry { get; set; }
        public decimal? PriceChange { get; set; }
        public string BaseURL { get; set; }
        public List<ItemPricing> SpecifiedItems { get; set; } = new();
    }
}
