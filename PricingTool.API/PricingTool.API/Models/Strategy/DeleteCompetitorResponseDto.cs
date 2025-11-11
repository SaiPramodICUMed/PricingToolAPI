namespace PricingTool.API.Models.Strategy
{
    public class DeleteCompetitorResponseDto
    {
        public int RowsAffected { get; set; }
        public bool Success => RowsAffected > 0;
    }
}
