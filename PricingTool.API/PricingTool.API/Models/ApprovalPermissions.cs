namespace PricingTool.API.Models
{
    public class ApprovalPermissions : BaseModel<ApprovalPermissions>
    {
        public ApprovalPermissions()
        {

        }

        public ApprovalPermissions(ApprovalPermissions approvalPermissions)
            : base(approvalPermissions)
        {

        }

        public bool ShowApproveButtons { get; set; }
        public bool ShowCompleteDeclineButton { get; set; }
        public bool ShowCompleteButton { get; set; }
        public Nullable<DateTime> ApprovedDate { get; set; }
        public Nullable<DateTime> SubmittedDate { get; set; }
        public bool ShowEdit { get; set; }
        public bool ShowRestore { get; set; }
        public bool ShowCancel { get; set; }
        public bool ShowDetails { get; set; }
        public bool ShowAssignButton { get; set; }
        public bool ShowDeleteButton { get; set; }
        public bool NoAccess { get; set; }
        //public bool ShowSetResultsCompleteButton { get; set; }

        public Nullable<DateTime> SentToCustomerDate { get; set; }
        public bool ShowSendToCustomerButton { get; set; }
        public bool ShowCustomerServiceArea { get; set; }

        public bool ShowEditDueDateButton { get; set; }
        public bool ShowAllocate { get; set; }
        public bool ShowShareGPOTask { get; set; }

    }
}
