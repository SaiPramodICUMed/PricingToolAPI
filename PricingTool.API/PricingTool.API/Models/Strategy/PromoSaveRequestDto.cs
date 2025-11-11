namespace PricingTool.API.Models.Strategy
{
    public class PromoSaveRequestDto
    {
        public int PromoItemID { get; set; } // pass 0 for a new promo (SP treats 0 as "insert")
        public List<int> ItemIDs { get; set; } = new();
        public int CountryID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Numerator { get; set; }
        public int Denominator { get; set; }
        public int ValueType { get; set; }
        public bool HasPromoVolume { get; set; }
        public bool IsPriceEditable { get; set; }
        public bool AllowCustomVolume { get; set; }
        public decimal PromoLimit1 { get; set; }
        public decimal PromoLimit2 { get; set; }
        public decimal PromoLimit3 { get; set; }
        public decimal PromoLimit4 { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<int> Pricelists { get; set; } = new();
        public List<int> Segments { get; set; } = new();
    }
}
