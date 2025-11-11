namespace PricingTool.API.Models.Strategy
{
    public class UpdateCompetitorsOrderRequestDto
    {
        // List of competitor IDs in the desired order
        public List<int> CompetitorIDs { get; set; } = new();

        public int UserId { get; set; }
        public int CountryID { get; set; }
    }
}
