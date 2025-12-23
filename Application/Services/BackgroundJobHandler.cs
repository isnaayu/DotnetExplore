using Application.Common.Constants;
using Application.Common.Setting;
using Infrastructure.Persistance.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

namespace Application.Services
{
    public class BackgroundJobHandler : IBackgroundJobHandler
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;

        public BackgroundJobHandler(IServiceScopeFactory scopeFactory, IConfiguration configuration)
        {
            _configuration = configuration;
            _scopeFactory = scopeFactory;
        }
        
        public async Task RunAsync()
        {
            var apiKeySettings = _configuration.GetSection(nameof(PublicApiSettings));
            var apiKeySetting = apiKeySettings.Get<PublicApiSettings>();
            
            using var scope = _scopeFactory.CreateScope();
            var _usersRepository = scope.ServiceProvider.GetRequiredService<IUsersRepository>();
            var users = await _usersRepository.GetAllAsync(CancellationToken.None);
            var param = "?country=us";
            
            if (users != null)
            {
                using var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("X-API-KEY", apiKeySetting.ApiKey);
                var url = Constant.NEWS_API_URL + Constant.GET_TOP_HEADLINE + param;

                var response = await httpClient.GetAsync(url);
                var json = JsonSerializer.Deserialize<JsonElement>(await response.Content.ReadAsStringAsync());
                Console.WriteLine("Users found: " + json);
            }

        }
    }
}
