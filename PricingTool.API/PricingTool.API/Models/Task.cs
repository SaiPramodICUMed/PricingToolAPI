using PricingTool.API.Models.Pricing;

namespace PricingTool.API.Models
{
    public class Task : BaseModel<Task>
    {

        public Task()
        {

        }

        public Task(Task other)
            : base(other)
        {

        }

        public int TaskId { get; set; }
        public string FAO { get; set; }
        public string Name { get; set; }
        public string CustomerSegment { get; set; }
        public int? CustomerSegmentId { get; set; }
        public string Region { get; set; }
        public string Owner { get; set; }
        public string Format { get; set; }
        public string Status { get; set; }
        public int Value { get; set; }
        public int FloorBreaks { get; set; }
        public decimal FloorBreaksP { get; set; }
        public DateTime Due { get; set; }
        public string TaskStatus { get; set; }
        public DateTime Created { get; set; }
        public DateTime? LastModified { get; set; }
        public int? LastActedUserId { get; set; }
        public int CreatorId { get; set; }
        public int? ApprovalID { get; set; }


        public int TaskTypeID { get; set; }
        public int TaskTypeGroup { get; set; }
        public string TaskType { get; set; }
        public DateTime Deadline { get; set; }

        public DateTime StartDate { get; set; }
        public int ExpiryDate { get; set; } //public int TaskLength { get; set; }
        private bool immediately;
        public bool Immediately
        {
            get { return immediately; }
            set { immediately = value; if (value) this.StartDate = DateTime.Now.Date; }
        }

        public bool TaskLengthByMonths { get; set; }
        public DateTime TaskEndDate
        {
            get
            {
                return this.StartDate.AddDays(this.ExpiryDate);
            }
            set
            {
                this.ExpiryDate = (value - this.StartDate).Days;
            }
        }
        public int? TaskLengthMonths
        {
            get
            {
                if (ExpiryDate > 0)
                {
                    DateTime c = DateTime.MinValue, d = this.TaskEndDate, s = this.StartDate;
                    for (int i = 0; c < d; i++)
                    {
                        c = s.AddMonths(i);

                        if (c == d)
                        {
                            switch (i)
                            {
                                case 1:
                                case 3:
                                case 6:
                                case 12:
                                case 24:
                                case 36:
                                case 48:
                                case 60:
                                case 72:
                                case 84:
                                    return i;
                                default:
                                    return null;
                            }
                        }
                    }
                }

                return null;
            }
            set
            {
                if (this.TaskLengthByMonths && value.HasValue)
                {
                    this.TaskEndDate = this.StartDate.AddMonths(value.Value);
                }
            }
        }


        public string Contact { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }
        public string Comments { get; set; }
        public string Email { get; set; }

        public string CurrencyCode { get; set; }
        public string CurrencyFormat { get; set; }

        public int NewCustomer { get; set; }

        public string Customer { get; set; }
        public string PriceLists { get; set; }
        public int HistoryStartDate { get; set; }
        public int HistoryEndDate { get; set; }
        public int HistoryMaxPeriod { get; set; }
        public int ItemCount { get; set; }
        public int CommentsCount { get; set; }
        public int InboxType { get; set; }
        public string CountryName { get; set; }
        public int CountryId { get; set; }

        public bool CreatorViewAllSpots { get; set; }
        public int CreateTaskType { get; set; }
        public int DueDays { get; set; }

        public int AssigneeId { get; set; }
        public DateTime? SecondaryDeadline { get; set; }
        public bool LotMode { get; set; }

        public int Cover { get; set; }
        public string UserName { get; set; }

        public bool UserIdRealFAO { get; set; }

        public bool ShowLotNumbers { get; set; }
        public bool ShowLotSubnumbers { get; set; }

        /* Tender Details */
        public string TenderReference { get; set; }
        public string TenderType { get; set; }
        public int TenderTypeId { get; set; }
        public bool TenderExclusivity { get; set; }
        public bool TenderVolumeCommitment { get; set; }

        public bool TenderPriceQualityEnabled { get; set; }
        public int TenderPriceQualityValue { get; set; }

        public bool TenderCustomDates { get; set; }

        public DateTime TenderStartDate { get; set; }

        private bool tenderStartImmediately;
        public bool TenderStartImmediately
        {
            get { return tenderStartImmediately; }
            set { tenderStartImmediately = value; if (value) this.TenderStartDate = DateTime.Now.Date; }
        }

        public int TenderLength { get; set; }

        public bool TenderLengthByMonths { get; set; }
        public DateTime TenderEndDate
        {
            get
            {
                return this.TenderStartDate.AddDays(TenderLength);
            }
            set
            {
                this.TenderLength = (value - this.TenderStartDate).Days;
            }
        }
        public int? TenderLengthMonths
        {
            get
            {
                if (TenderLength > 0)
                {
                    DateTime c = DateTime.MinValue, d = this.TenderEndDate, s = this.TenderStartDate;
                    for (int i = 0; c < d; i++)
                    {
                        c = s.AddMonths(i);

                        if (c == d)
                        {
                            return i;
                        }
                    }
                }

                return null;
            }
            set
            {
                if (this.TenderLengthByMonths && value.HasValue)
                {
                    this.TenderEndDate = this.TenderStartDate.AddMonths(value.Value);
                }
            }
        }

        public bool TenderExtensionOption { get; set; }
        public int TenderExtensionMultiplier { get; set; }
        public int? TenderExtensionMonths { get; set; }
        public int DeclineStatus { get; set; }

        public string GPOName { get; set; }
        public string GPOProductDesc { get; set; }
        public int? GPODealType { get; set; }
        public decimal? GPOAccessMultiplier { get; set; }
        public decimal? GPOChannelMultiplier { get; set; }
        public decimal? GPODealMiltiplier { get; set; }
        public bool GPOModelCreated { get; set; }
        public string GPOContractID { get; set; }
        public int DirectIndirect { get; set; }
        public List<TaskDistributor> Distributors { get; set; }
        public bool IsGPO
        {
            get
            {
                return this.TaskTypeGroup == 5 /* GPO */;
            }
        }
        public int GPOPriceAgainst { get; set; }

        public List<PriceListIdCheckedId> PriceListIDs { get; set; }
        public List<int> AccountIDs { get; set; }
        public List<int> SiteIDs { get; set; }
        public List<int> GroupIDs { get; set; }

        public decimal? AdminFee { get; set; }
        public bool GPOAlyticDataLoaded { get; set; }

        public bool IsSubmitted
        {
            get
            {
                return this.TaskStatus != "Draft";
            }
        }

        public enum GPOAlyticReportingStructureStatues : int
        {
            NoStructure = 0,
            Processing = 1,
            StructureReady = 2,
            StructureException = 3,
        }
        public enum GPOAlyticReportingDataStatues : int
        {
            DataIsNotReady = 0,
            Processing = 1,
            DataReady = 2,
        }

        public string URL { get; set; }
    }
}
