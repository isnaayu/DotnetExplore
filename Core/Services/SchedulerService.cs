
using Core.Common.Constans;
using Quartz;

namespace Core.Services
{
    public class SchedulerService : ISchedulerService, IJob
    {
        private readonly ILogger<SchedulerService> _logger;
        private readonly HttpClient _httpClient;

        public SchedulerService(
            ILogger<SchedulerService> logger,
            HttpClient httpClient)
        {
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            var ct = context.CancellationToken;
            var jobType = context.JobDetail.Key.Name;

            if (jobType == "SchedulerBotApp_1")
                await CheckUsersOverdue("LON", ct);
            else if (jobType == "SchedulerBotApp_2")
                await CheckUsersOverdue("DEP", ct);
            //var response = await _httpClient.GetAsync(Constants.BOT_APP_URL + Constants.BOT_APP_GET_USERS, context.CancellationToken);
            //var body = await response.Content.ReadAsStringAsync();
            //_logger.LogInformation("Users found: {Users}", body);
            //await CheckUsersOverdue(context.CancellationToken);
        }


        public async Task CheckUsersOverdue(string type,CancellationToken cancellationToken)
        {
            _logger.LogInformation("Checking users overdue for type: {Type}", type);
            var url = Constants.BOT_APP_URL + Constants.BOT_APP_GET_USERS;

            _logger.LogInformation("Calling {Url}", url);
            using var response = await _httpClient.GetAsync(url, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Users found: {body}");
                _logger.LogInformation("Users found: {Users}", body);
            }
            else
            {
                _logger.LogWarning("Request failed: {Status} | Body: {Body}", response.StatusCode, body);
            }
        }
    }
}
