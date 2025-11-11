namespace PricingTool.API.Models.Strategy
{
    public class UpdateCompetitorRequestDto
    {
        public int CompetitorId { get; set; }
        public string CompetitorName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int CountryId { get; set; }
    }
}
