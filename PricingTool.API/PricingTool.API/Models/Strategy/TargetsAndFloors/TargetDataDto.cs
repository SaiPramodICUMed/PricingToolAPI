namespace PricingTool.API.Models.Strategy.TargetsAndFloors
{
    public class TargetDataDto
    {
        public int ItemID { get; set; }
        public int SegmentID { get; set; }
        public int CountryID { get; set; }
        public int TargetUpdateID { get; set; }
        public decimal SegmentTargetPrice { get; set; }
        public decimal SegmentFloorSales { get; set; }
        public decimal SegmentFloorManager { get; set; }
        public decimal MarginFloorSales { get; set; }
        public decimal MarginFloorManager { get; set; }
        public string Item { get; set; }
        public string Description { get; set; }
        public string SegmentName { get; set; }
    }
}
