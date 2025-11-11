namespace PricingTool.API.Models.Strategy
{
    public class GetSummaryDataForSegmentsRequestDto
    {
        public int SegmentType { get; set; }
        public string ValueType { get; set; }
        public int UserId { get; set; }
        public int? SelectedCountryId { get; set; }
    }
}
