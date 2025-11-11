namespace PricingTool.API.Models.Pricing
{
    public class GetNewTaskSegmentIdRequestDto
    {
        public int UserId { get; set; }
        public int CountryId { get; set; }
        // 0 = default, 5 = PriceLists per SP logic
        public int CreateTaskType { get; set; } = 2;

        // These three are table-valued parameters in the SP
        // Represent them as lists of ints in the DTO and convert to DataTable for the TVP
        public List<int> PriceLists { get; set; } = new();
        public List<int> Accounts { get; set; } = new();
        public List<int> Sites { get; set; } = new();

        // optional
        public int? GroupId { get; set; }
    }
}
