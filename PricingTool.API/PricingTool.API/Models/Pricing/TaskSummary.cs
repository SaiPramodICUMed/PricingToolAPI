using PricingTool.API.Models.Strategy;

namespace PricingTool.API.Models.Pricing
{
    public class TaskSummary : BaseModel<TaskSummary>
    {
        public TaskSummary()
        {
        }
        public TaskSummary(TaskSummary taskSummary)
             : base(taskSummary)
        {
        }

        public int TaskId { get; set; }
        public string TaskName { get; set; }
        public int FloorBreaks { get; set; }
        public int MissingVolume { get; set; }
        public int NoTarget { get; set; }
        public int AboveASP { get; set; }
        public int BelowASP { get; set; }
        public int SamePrice { get; set; }

        public decimal SumPrevGrossSales { get; set; }
        public decimal SumNewGrossSales { get; set; }
        public decimal SumPrevNetSales { get; set; }
        public decimal SumNewNetSales { get; set; }
        public decimal SumPrevGrossMargin { get; set; }
        public decimal SumNewGrossMargin { get; set; }
        public decimal SumPriceVariance { get; set; }
        public decimal SumVolumeVariance { get; set; }
        public decimal SumNewItemsVariance { get; set; }
        public decimal SumUnsaleableVariance { get; set; }
        public decimal SumPrevRebates { get; set; }
        public decimal SumNewRebates { get; set; }
        public decimal SumPrevFreeVolImpact { get; set; }
        public decimal SumNewFreeVolImpact { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal SalesChangePercent
        {
            get { return (SumPrevGrossSales != 0) ? (SumNewGrossSales - SumPrevGrossSales) * 100 / SumPrevGrossSales : 0; }
        }
        public decimal SumPrevGMPercent
        {
            get { return (SumPrevNetSales != 0) ? SumPrevGrossMargin * 100 / SumPrevNetSales : 0; }
        }
        public decimal SumNewGMPercent
        {
            get { return (SumNewNetSales != 0) ? SumNewGrossMargin * 100 / SumNewNetSales : 0; }
        }
        public int TotalItems { get; set; }
        public decimal GMChangePercent
        {
            get
            { return (SumPrevGrossMargin != 0) ? (SumNewGrossMargin - SumPrevGrossMargin) * 100 / SumPrevGrossMargin : 0; }
        }
        public DateTime Created { get; set; }
        public string UserWholeName { get; set; }
        public decimal SumPrevRebatePerc { get; set; }
        public decimal SumNewRebatePerc { get; set; }
        public decimal SumPrevFreeVolumePerc { get; set; }
        public decimal SumNewFreeVolumePerc { get; set; }

        public decimal SumGMVolumeVariance { get; set; }
        public decimal SumGMPriceVariance { get; set; }
        public decimal SumGMNewItemsVariance { get; set; }
        public decimal SumGMUnSaleableVariance { get; set; }
        public decimal SumGMTotalVariance { get; set; }

        public int SentToCustomerStatus { get; set; }
        public DateTime SentToCustomerDate { get; set; }

        public string Segment { get; set; }
        public int SegmentId { get; set; }
        public string TaskType { get; set; }
        public string Customer { get; set; }

        public decimal GrossSalesOfAboveASP { get; set; }
        public decimal GrossSalesOfSamePrice { get; set; }
        public decimal GrossSalesOfBelowASP { get; set; }
        public decimal GrossSalesOfFloorBreaks { get; set; }
        public int? ApprovalId { get; set; }
        public int ApprovalType { get; set; }
        public string OriginalCreatorName { get; set; }
        public DateTime? AssignedDate { get; set; }
        public DateTime? AssigneeSubmitDate { get; set; }
        public int? LastActedUserId { get; set; }

        public int HistoryStartDate { get; set; }
        public int HistoryEndDate { get; set; }
        public int HistoryMaxPeriod { get; set; }

        public int PriceRuleId { get; set; }

        public int CreateTaskType { get; set; }

        public List<Customer> Customers { get; set; }
        public List<string> PriceListNames { get; set; }
        public List<string> BuyingGroupNames { get; set; }
        public string CountryName { get; set; }
        public int CountryId { get; set; }

        public int Discounts { get; set; }
        public int Samples { get; set; }
        public int Lots { get; set; }

        public string Status { get; set; }
        public string LastActedUser { get; set; }
        public DateTime? LastModifiedDate { get; set; }

        public int ItemsStatusInvalidPrices { get; set; }
        public int ItemsStatusUnsaleables { get; set; }
        public int ItemsStatusFloorBreaks { get; set; }
        public int ItemsStatusNoTargets { get; set; }
        public int ItemsStatusMissingInputs { get; set; }
        public int ItemsStatusMissingReasons { get; set; }
        public int ItemsStatusTotalCount { get; set; }
        public int ItemsStatusChanged { get; set; }
        public int ItemsStatusGroupViolation { get; set; }
        public int ItemsStatusGroupPrices { get; set; }
        public int ItemsStatusGPOPrices { get; set; }

        public int TenderLength { get; set; }
        public bool LotMode { get; set; }

        public decimal DealGuageFloor { get; set; }
        public decimal DealGuageTarget { get; set; }
        public decimal DealGuageNewGrossSales { get; set; }
        public decimal DealGuageCustomerSegmentAvg { get; set; }
        public decimal DealGuagePrice { get; set; }
        public decimal PriceDealDelta { get; set; }
    }
}
