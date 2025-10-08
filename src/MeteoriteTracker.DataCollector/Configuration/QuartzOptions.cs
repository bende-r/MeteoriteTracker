namespace MeteoriteTracker.DataCollector.Configuration
{
    public class QuartzOptions
    {
        public const string SectionName = "Quartz";

        public string MeteoriteSyncJobCronSchedule { get; set; }
    }
}