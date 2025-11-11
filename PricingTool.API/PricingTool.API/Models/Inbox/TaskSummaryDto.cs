namespace PricingTool.API.Models.Inbox
{
    public class TaskSummaryDto
    {
        public int TaskId { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public int SentToCustomerStatus { get; set; }
        public DateTime? SentToCustomerDate { get; set; }
        public int FloorBreaks { get; set; }
        public decimal FloorBreaksP { get; set; }
        public int NoTarget { get; set; }
        public int AboveASP { get; set; }
        public int BelowASP { get; set; }
        public int SamePrice { get; set; }
        public decimal SumPrevGrossSales { get; set; }
        public decimal SumNewGrossSales { get; set; }
        public decimal SumPrevCashRebates { get; set; }
        public decimal SumSalesImpact { get; set; }
        public decimal SumPrevNetSales { get; set; }
        public decimal SumNewNetSales { get; set; }
        public decimal SumPrevGrossMargin { get; set; }
        public decimal SumNewGrossMargin { get; set; }
        public decimal SumPriceVariance { get; set; }
        public decimal SumVolumeVariance { get; set; }
        public decimal SumUnsaleableVariance { get; set; }
        public decimal SumNewItemsVariance { get; set; }
        public decimal SumGMVolumeVariance { get; set; }
        public decimal SumGMPriceVariance { get; set; }
        public decimal SumGMNewItemsVariance { get; set; }
        public decimal SumGMUnSaleableVariance { get; set; }
        public decimal SumGMTotalVariance { get; set; }
        public decimal SumPrevRebates { get; set; }
        public decimal SumNewRebates { get; set; }
        public decimal SumPrevFreeVolImpact { get; set; }
        public decimal SumNewFreeVolImpact { get; set; }
        public decimal TotalDiscount { get; set; }
        public string Segment { get; set; } = string.Empty;
        public string SegmentId { get; set; } = string.Empty;
        public string TaskType { get; set; } = string.Empty;
        public DateTime? Created { get; set; }
        public DateTime? AssignedDate { get; set; }
        public DateTime? AssigneeSubmitDate { get; set; }
        public string OriginalCreatorName { get; set; } = string.Empty;
        public string UserWholeName { get; set; } = string.Empty;
        public decimal GrossSalesOfAboveASP { get; set; }
        public decimal GrossSalesOfSamePrice { get; set; }
        public decimal GrossSalesOfBelowASP { get; set; }
        public decimal GrossSalesOfFloorBreaks { get; set; }
        public int ApprovalId { get; set; }
        public int ApprovalType { get; set; }
        public int? HistoryStartDate { get; set; }
        public int? HistoryEndDate { get; set; }
        public int? HistoryMaxPeriod { get; set; }
        public int CreateTaskType { get; set; }
        public string CountryName { get; set; } = string.Empty;
        public int CountryId { get; set; }
        public int Samples { get; set; }
        public int Lots { get; set; }
        public int TotalItems { get; set; }
        public string Status { get; set; } = string.Empty;
        public string LastActedUser { get; set; } = string.Empty;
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
        public decimal DealGuageFloor { get; set; }
        public decimal DealGuageTarget { get; set; }
        public decimal DealGuageNewGrossSales { get; set; }
        public decimal DealGuageCustomerSegmentAvg { get; set; }
        public decimal DealGuagePrice { get; set; }
        public decimal PriceDealDelta { get; set; }
        public bool LotMode { get; set; }
    }
}
