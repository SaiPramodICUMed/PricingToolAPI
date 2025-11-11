namespace PricingTool.API.Models
{
    public class PTask : Task
    {
        public PTask() { }
        public PTask(Task other) : base(other) { }

        public new int DueDays
        {
            get
            {
                return (int)(this.Deadline.Date - DateTime.UtcNow.Date).TotalDays;
            }
        }
        public int DueHours
        {
            get
            {
                return (int)(this.Deadline.Date - DateTime.UtcNow.Date).TotalHours;
            }
        }

        private static string GetResource(string key)
        {
            // Replace with your actual resource lookup logic if needed
            return key switch
            {
                "None" => "None",
                "Today" => "Today",
                "Day" => "Day",
                "Days" => "Days",
                _ => key
            };
        }

        public string DueDisplayed
        {
            get
            {
                int totalDays = (int)(this.Deadline.Date - DateTime.UtcNow.Date).TotalDays;

                if (totalDays < -10000)
                    return GetResource("None");

                string dueDisplayed = "";

                if (totalDays == 0)
                {
                    dueDisplayed = GetResource("Today");
                }
                else
                {
                    if (totalDays == 1)
                        dueDisplayed = totalDays + " " + GetResource("Day");
                    else
                        dueDisplayed = totalDays + " " + GetResource("Days");
                }
                return dueDisplayed;
            }
        }
        public string SecondaryDueDisplayed
        {
            get
            {
                if (!this.SecondaryDeadline.HasValue)
                    return GetResource("None");

                int totalDays = (int)(this.SecondaryDeadline.Value.Date - DateTime.UtcNow.Date).TotalDays;
                string dueDisplayed = "";

                if (totalDays == 0)
                {
                    dueDisplayed = GetResource("Today");
                }
                else
                {
                    if (totalDays == 1)
                        dueDisplayed = totalDays + " " + GetResource("Day");
                    else
                        dueDisplayed = totalDays + " " + GetResource("Days");
                }
                return dueDisplayed;
            }
        }
    }
}
