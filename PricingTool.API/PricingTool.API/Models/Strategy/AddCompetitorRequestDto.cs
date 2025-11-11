namespace PricingTool.API.Models.Strategy
{
    public class AddCompetitorRequestDto
    {
        public string CompetitorName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int CountryId { get; set; }
    }
}
