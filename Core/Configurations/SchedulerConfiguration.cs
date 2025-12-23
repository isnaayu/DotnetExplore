
using Core.Common.Settings;
using Core.Services;
using Quartz;

namespace Core.Configurations
{
    public static class SchedulerConfiguration
    {

        public static void AddQuartzScheduler(this IServiceCollection services, IConfiguration configuration)
        {
            var schedulerSettings = configuration.GetSection(nameof(SchedulerSettings)).Get<SchedulerSettings>();

            services.AddHttpClient<SchedulerService>();

            services.AddQuartz(q =>
            {
                var jobKey1 = new JobKey(schedulerSettings.JobKey+"_1");
                q.AddJob<SchedulerService>(opts => opts.WithIdentity(jobKey1));

                q.AddTrigger(opts => opts
                    .ForJob(jobKey1)
                    .WithIdentity(schedulerSettings.Identity+"_1")
                    .WithCronSchedule("0 0 8-17 * * ?"));

                var jobKey2 = new JobKey(schedulerSettings.JobKey + "_2");
                q.AddJob<SchedulerService>(opts => opts.WithIdentity(jobKey2));

                q.AddTrigger(opts => opts
                    .ForJob(jobKey2)
                    .WithIdentity(schedulerSettings.Identity + "_2")
                    .WithCronSchedule("0 30 8-17 * * ?"));
            });

            services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);
        }

    }
}
