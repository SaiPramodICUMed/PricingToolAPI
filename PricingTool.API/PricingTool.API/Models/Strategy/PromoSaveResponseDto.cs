namespace PricingTool.API.Models.Strategy
{
    public class PromoSaveResponseDto
    {
        public bool Success { get; set; }
        public int ReturnCode { get; set; } // the stored proc returns 1 on success (as coded). Use to inspect other codes.
                                            // Note: the stored procedure does not return the new PromoItemID, only RETURN 1.
                                            // If you need the new id, the SP must be changed to SELECT or output it; currently we cannot retrieve it here.
    }
}
