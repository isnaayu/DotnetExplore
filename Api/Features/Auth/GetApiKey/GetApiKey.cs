using Application.Common.Response;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using System.Text;

namespace Api.Features.Auth.GetApiKey
{
    public class GetApiKey : IEndpoint
    {
        private readonly IDistributedCache _distributedCache;
        public GetApiKey(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }

        public void MapEndpoint(WebApplication app)
        {
            app.MapPost("/api/v1/user/apiKey", Handle).WithName("GetApiKey").WithOpenApi();
        }

        private async Task<IResult> Handle(
        HttpContext context,
        [FromQuery] string apiKey
        ) 
        { 
            var btyes = await  _distributedCache.GetAsync(apiKey);
            var result = Encoding.UTF8.GetString(btyes);
            var response = new SuccessResponse<string>(result);
            return Results.Ok(response);
        }
    }

}
