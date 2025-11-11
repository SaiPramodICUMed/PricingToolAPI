using PricingTool.API.Models.Util.Database;

namespace PricingTool.API.Models.Pricing
{
    public class PriceListIdCheckedId
    {
        public long? PK { get; set; }
        public int PriceListId { get; set; }
        public DateTime? Expiry { get; set; }
        public int CheckedId { get; set; }
    }
}
