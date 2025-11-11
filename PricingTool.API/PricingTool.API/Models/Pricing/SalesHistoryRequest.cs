namespace PricingTool.API.Models.Pricing
{
    public class SalesHistoryRequest
    {
        public List<PriceListIdCheckedId> PriceLists { get; set; } = new();
        public List<int> Accounts { get; set; } = new();
        public List<int> Sites { get; set; } = new();
        public int UserId { get; set; }
        public int? GroupID { get; set; }
        public int CreateTaskType { get; set; }
        public int? CountryID { get; set; }
    }
}
