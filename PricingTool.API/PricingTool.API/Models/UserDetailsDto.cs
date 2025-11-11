namespace PricingTool.API.Models
{
    public class UserDetailsDto
    {
        public int UserId { get; set; }
        public int RegionId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public int CultureCodeId { get; set; }
        public string CultureCode { get; set; }
        public string StrategyTabAccess { get; set; }
        public int RoleId { get; set; }
        public string CurrencyCode { get; set; }
        public string SummaryReportType { get; set; }
        public bool GeneralActionAlert { get; set; }
        public bool ChangeReportAlert { get; set; }
        public bool CommentsAlert { get; set; }
        public string CurrencyFormat { get; set; }
        public string UserGroup { get; set; }
        public decimal Rate { get; set; }
        public bool ViewAllSpotCodes { get; set; }
        public string UserRole { get; set; }
        public string Country { get; set; }
        public bool IsAdmin { get; set; }
        public int NumberFormatId { get; set; }
        public string TimeZone { get; set; }
        public bool EnableEmail { get; set; }
        public int GridPageSize { get; set; }
        public string CoverMessage { get; set; }
        public int CoverMode { get; set; }
        public int ActivityStatus { get; set; }
        public string ExtViewOptions { get; set; }
        public int ActiveCountryId { get; set; }
        public bool TaskOpenNewTab { get; set; }
    }
}
