namespace PricingTool.API.Models
{
    public class GetMinMaxRequestDto
    {
        public string ViewName { get; set; }
        public string FieldName { get; set; }
        public string Filter { get; set; }
    }
}
