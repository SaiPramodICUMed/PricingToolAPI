namespace PricingTool.API.Models.Admin
{
    public class TranslationDto
    {
        public int ResourceID { get; set; }
        public string ResourceKey { get; set; }
        public string ResourceType { get; set; }
        public string ResourceValue { get; set; }
        public string CultureCode { get; set; }
        public string Language { get; set; }
    }

}
