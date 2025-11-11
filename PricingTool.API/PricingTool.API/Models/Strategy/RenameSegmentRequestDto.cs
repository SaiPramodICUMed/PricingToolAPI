namespace PricingTool.API.Models.Strategy
{
    public class RenameSegmentRequestDto
    {
        public int SegmentCurrentId { get; set; }
        public string SegmentNewName { get; set; } = string.Empty;
    }
}
