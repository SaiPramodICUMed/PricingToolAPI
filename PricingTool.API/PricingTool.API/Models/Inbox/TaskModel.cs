namespace PricingTool.API.Models.Inbox
{
    public class TaskModel
    {
        //public List<TaskValueByRoleDto> UrgentTasks { get; set; }
        //public List<TaskValueByRoleDto> ThisWeekTasks { get; set; }
        //public List<TaskValueByRoleDto> LateTask { get; set; }

        public int urgentNo { get; set; } = 0;
        public int thisWeekNo { get; set; } = 0;
        public int laterNo { get; set; } = 0;
        public decimal? urgentValue { get; set; } = 0;
        public decimal? thisWeekValue { get; set; } = 0;
        public decimal? laterValue { get; set; } = 0;

        public int totalNo { get; set; } = 0;
        public decimal? totalValue { get; set; } = 0;

        public List<string> approvalNames { get; set; } = new List<string>();

        public List<decimal?> urgentTasksCount { get; set; } = new List<decimal?>();
        public List<decimal?> thisWeekTasksCount { get; set; } = new List<decimal?>();
        public List<decimal?> laterTasks { get; set; } = new List<decimal?>();
    }
}
