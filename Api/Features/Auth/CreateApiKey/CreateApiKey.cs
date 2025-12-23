using Application.Interfaces;
using Infrastructure.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;

namespace Api.Features.Auth.CreateApiKey
{
    public class CreateApiKey : IEndpoint
    {
        private readonly IDistributedCache _cache;

        public CreateApiKey(IDistributedCache cache)
        {
            _cache = cache;
        }

        public void MapEndpoint(WebApplication app)
        {
            app.MapPost("/api/v1/auth/apikey", Handle)
                .WithMetadata(new AllowAnonymousAttribute())
                .WithName("CreateApiKey")
                .WithOpenApi();
        }

        private async Task<IResult> Handle(
            HttpContext context,
            [FromQuery] string projectId,
            ILogger<CreateApiKey> logger,
            CancellationToken cancellationToken
        )
        {
            if (string.IsNullOrEmpty(projectId))
                return Results.BadRequest("projectId is required");

            await _cache.SetAsync(projectId, projectId);
            logger.LogDebug("set cacheApiKey");

            return Results.Ok(new { message = "API Key created", projectId });
        }
    }
}
