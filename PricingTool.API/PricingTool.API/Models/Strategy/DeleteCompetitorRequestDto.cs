namespace PricingTool.API.Models.Strategy
{
    public class DeleteCompetitorRequestDto
    {
        public int UserId { get; set; }
        public int CompetitorId { get; set; }
        public int CountryId { get; set; }
    }
}
