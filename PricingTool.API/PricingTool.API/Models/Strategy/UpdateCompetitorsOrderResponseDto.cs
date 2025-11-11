namespace PricingTool.API.Models.Strategy
{
    public class UpdateCompetitorsOrderResponseDto
    {
        // Number of rows updated (the stored proc returns @@ROWCOUNT)
        public int RowsAffected { get; set; }

        // Convenience boolean
        public bool Success => RowsAffected > 0;
    }
}
