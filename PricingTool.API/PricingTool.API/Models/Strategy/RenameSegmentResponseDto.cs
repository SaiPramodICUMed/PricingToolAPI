namespace PricingTool.API.Models.Strategy
{
    public class RenameSegmentResponseDto
    {
        // Number of rows updated by the stored procedure
        public int RowsAffected { get; set; }

        // Convenience flag
        public bool Success { get; set; }
    }
}
