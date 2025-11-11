namespace PricingTool.API.Models.Pricing
{
    public class TaskTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        // The stored proc returns column named "Group" — use a different CLR property name to avoid keyword confusion
        public int Group { get; set; }
    }
}
