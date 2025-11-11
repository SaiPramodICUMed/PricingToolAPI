namespace PricingTool.API.Models.Admin
{
    public class SetUsersCountryResponseDto
    {
        public int RowsAffected { get; set; }
        public bool Success => RowsAffected > 0;
    }
}
