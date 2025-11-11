namespace PricingTool.API.Models
{
    public class UserCountryDto
    {
        public string CountryName { get; set; }
        public int CountryId { get; set; }
        public string Currency { get; set; }
        public decimal Rate { get; set; }
        public string CurrencyCode { get; set; }
        public int NumberFormatId { get; set; }
        public int RegionId { get; set; }
        public string RegionName { get; set; }
        public bool GPOEnabled { get; set; }
        public decimal PriceChange { get; set; }
    }
}
