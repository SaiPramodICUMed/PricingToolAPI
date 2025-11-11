namespace PricingTool.API.Models.Admin
{
    public class UpdateCountrySettingsRequest
    {
        public int CountryId { get; set; }
        public int CultureCodeId { get; set; }
        public string CurrencyCode { get; set; }
        public int NumberFormatId { get; set; }
        public string TimeZone { get; set; }
        public int ListPriceHeader { get; set; }
        public int DealerListPriceHeader { get; set; }
        public bool ListPriceRestriction { get; set; }
    }

}
