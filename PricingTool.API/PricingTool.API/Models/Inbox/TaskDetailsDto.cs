namespace PricingTool.API.Models.Inbox
{
    public class TaskDetailsDto
    {
        public int TaskId { get; set; }
        public int CreatorId { get; set; }
        public int? ApprovalID { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Comments { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int TaskTypeID { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool Immediately { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? Deadline { get; set; }
        public string Status { get; set; } = string.Empty;
        public string TaskStatus { get; set; } = string.Empty;
        public string CurrencyFormat { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = string.Empty;
        public bool NewCustomer { get; set; }
        public int? HistoryStartDate { get; set; }
        public int? HistoryEndDate { get; set; }
        public int? HistoryMaxPeriod { get; set; }
        public int CountryId { get; set; }
        public string CountryName { get; set; } = string.Empty;
        public int CreateTaskType { get; set; }
        public bool CreatorViewAllSpots { get; set; }
        public int? CustomerSegmentId { get; set; }
        public string CustomerSegment { get; set; } = string.Empty;
        public bool LotMode { get; set; }
        public DateTime? Created { get; set; }
        public DateTime? SecondaryDeadline { get; set; }
        public int ItemCount { get; set; }
        public bool ShowLotNumbers { get; set; }
        public bool ShowLotSubnumbers { get; set; }
        public string TenderReference { get; set; } = string.Empty;
        public string TenderType { get; set; } = string.Empty;
        public bool TenderExclusivity { get; set; }
        public bool TenderPriceQualityEnabled { get; set; }
        public decimal? TenderPriceQualityValue { get; set; }
        public decimal? TenderVolumeCommitment { get; set; }
        public bool TenderStartImmediately { get; set; }
        public DateTime? TenderStartDate { get; set; }
        public int? TenderLength { get; set; }
        public bool TenderExtensionOption { get; set; }
        public decimal? TenderExtensionMultiplier { get; set; }
        public int? TenderExtensionMonths { get; set; }
        public bool TenderCustomDates { get; set; }
        public string DeclineStatus { get; set; } = string.Empty;
        public string GPOName { get; set; } = string.Empty;
        public string GPOProductDesc { get; set; } = string.Empty;
        public string GPODealType { get; set; } = string.Empty;
        public decimal? GPOAccessMultiplier { get; set; }
        public decimal? GPOChannelMultiplier { get; set; }
        public decimal? GPODealMiltiplier { get; set; }
        public int? GPOContractID { get; set; }
        public bool GPOModelCreated { get; set; }
        public DateTime? LastModified { get; set; }
        public int? LastActedUserId { get; set; }
        public string TaskTypeGroup { get; set; } = string.Empty;
        public string TaskType { get; set; } = string.Empty;
        public int DirectIndirect { get; set; }
        public string DirectIndirectName { get; set; } = string.Empty;
        public string GPOPriceAgainst { get; set; } = string.Empty;
        public decimal? AdminFee { get; set; }
    }
}
