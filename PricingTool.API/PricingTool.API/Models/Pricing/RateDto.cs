namespace PricingTool.API.Models.Pricing
{
    public class RateDto
    {
        public string Currency { get; set; } = string.Empty;
        public string CurrencySymbol { get; set; } = string.Empty;
        public decimal Rate { get; set; }
    }
}
