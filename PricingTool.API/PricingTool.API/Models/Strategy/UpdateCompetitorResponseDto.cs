namespace PricingTool.API.Models.Strategy
{
    public class UpdateCompetitorResponseDto
    {
        public int RowsAffected { get; set; }
        public bool Success => RowsAffected > 0;
    }
}
