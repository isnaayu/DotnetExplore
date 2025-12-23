
using Application.Common.Setting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Application.Services
{
    public class BackgroundJob : BackgroundService
    {
        private readonly BgJobSettings _bgJobSettings;
        private readonly IBackgroundJobHandler _backgroundJobHandler;

        public BackgroundJob(IConfiguration configuration, IBackgroundJobHandler backgroundJobHandler)
        {
            _backgroundJobHandler = backgroundJobHandler;
            _bgJobSettings = configuration.GetSection(nameof(BgJobSettings)).Get<BgJobSettings>();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (_bgJobSettings.Enable)
            {
                var timer = new PeriodicTimer(TimeSpan.FromMinutes(_bgJobSettings.IntervalInMinutes));

                while (await timer.WaitForNextTickAsync(stoppingToken))
                {
                    await _backgroundJobHandler.RunAsync();
                }
            }
        }
    }
}

