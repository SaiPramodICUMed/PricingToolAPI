namespace PricingTool.API.Models.Admin
{
    public class RemoveUserRequestDto
    {
        public int UserID { get; set; }
        public int CountryID { get; set; }
        public int DeleteStatus { get; set; }
    }
}
