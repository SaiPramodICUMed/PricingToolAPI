namespace PricingTool.API.Models.Admin
{
    public class DeleteUserLinkRequestDto
    {
        public int FromUserID { get; set; }
        public int ToUserID { get; set; }
    }
}
