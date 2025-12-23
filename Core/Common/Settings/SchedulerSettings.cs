namespace Core.Common.Settings
{
    public class SchedulerSettings
    {
        public bool Enable { get; set; }
        public string JobKey { get; set; }
        public string CronExpression { get; set; }
        public string Identity { get; set; }

    }
}
