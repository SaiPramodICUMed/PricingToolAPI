namespace PricingTool.API.Models.Admin
{
    public class AddUserLinkRequestDto
    {
        public int FromUserID { get; set; }
        public int ToUserID { get; set; }
    }
}
