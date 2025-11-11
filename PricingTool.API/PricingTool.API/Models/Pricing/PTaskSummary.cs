using PricingTool.API.Models.Strategy;

namespace PricingTool.API.Models.Pricing
{
    public class PTaskSummary : TaskSummary
    {
        public PTaskSummary()
        {
        }

        public PTaskSummary(TaskSummary taskSummary)
            : base(taskSummary)
        {

        }

        public PApprovalPermissions ViewPermissions { get; set; }

        public List<PApprovalControl> ApprovalControls { get; set; }

        public string TenderLengthString
        {
            get
            {
                return Util.Auth.DaysToString.Convert(TenderLength);
            }
        }

        public bool ShowResults
        {
            get
            {
                return TaskType == "Tender" && IsCompleted;
            }
        }

        public bool IsCompleted
        {
            get
            {
                return Status == "Completed" || Status == "Awaiting Results";
            }
        }

        public bool IsFullyCompleted
        {
            get
            {
                return Status == "Completed";
            }
        }
    }
}
