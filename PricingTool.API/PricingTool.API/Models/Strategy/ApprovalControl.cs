namespace PricingTool.API.Models.Strategy
{
    public class ApprovalControl : BaseModel<ApprovalControl>
    {
        public ApprovalControl()
        {

        }

        public ApprovalControl(ApprovalControl a)
            : base(a)
        {

        }

        public string ControlCode { get; set; }
        public string Name { get; set; }
        public int ParameterType { get; set; }

        public decimal Value { get; set; }
        public string ControlKey { get; set; }
        public bool IsBroken { get; set; }
        public decimal Parameter { get; set; }
        public string Visibility { get; set; }
        public bool IsApprovalNeeded { get; set; }
        public string Format { get; set; }

        public bool IsString { get; set; }
        public string SValue { get; set; }
        public bool Approved { get; set; }
    }
}
