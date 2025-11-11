namespace PricingTool.API.Models.Strategy
{
    public class AddCompetitorResponseDto
    {
        // The stored proc returns the new CompetitorID via RETURN
        public int CreatedCompetitorId { get; set; }
        public bool Success { get; set; }
    }
}
