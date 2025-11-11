namespace PricingTool.API.Models.Admin
{
    public class AddUserLinkResponseDto
    {
        public int RowsAffected { get; set; }
        public bool Success => RowsAffected > 0;
    }
}
