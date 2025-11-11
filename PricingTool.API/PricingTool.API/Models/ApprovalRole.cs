namespace PricingTool.API.Models
{
    public class ApprovalRole : BaseModel<ApprovalRole>
    {
        public ApprovalRole()
        {

        }

        public ApprovalRole(ApprovalRole ug)
            : base(ug)
        {

        }

        public int Id { get; set; }
        public string Name { get; set; }
        virtual public int ApprovalLevel { get; set; }
        public bool Required { get; set; }
        public int ApprovalType { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
    }
}
