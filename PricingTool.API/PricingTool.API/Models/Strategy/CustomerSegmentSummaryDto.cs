namespace PricingTool.API.Models.Strategy
{
    public class CustomerSegmentSummaryDto
    {
        public int CustomerCount { get; set; }
        public decimal GrossSales { get; set; }
        public decimal NetSales{ get; set; }
        public decimal GM { get; set; }
        public decimal GMPerc { get; set; }
    }
}
