namespace PricingTool.API.Models.Pricing
{
    public class SalesHistoryData
    {
        public decimal AccountSales { get; set; }
        public decimal GroupSales { get; set; }
        public decimal AllSales { get; set; }
        public int MaxPeriod { get; set; }
        public int ItemsCount { get; set; }

        //public List<PriceList> PriceLists { get; set; }
    }
}
