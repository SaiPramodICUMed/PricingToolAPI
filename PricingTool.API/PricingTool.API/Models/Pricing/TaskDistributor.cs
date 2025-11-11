namespace PricingTool.API.Models.Pricing
{
    public class TaskDistributor : BaseModel<TaskDistributor>
    {
        public TaskDistributor()
        {
        }
        public TaskDistributor(TaskDistributor other)
                  : base(other)
        {
        }
        public int DistributorId { get; set; }
        public string DistributorName { get; set; }

    }
}
