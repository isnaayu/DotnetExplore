using Application.Common.Constants;
using Application.Security.Authetication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace Application.Middlewares
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _requestDelegate;
        private const string ApiKeyHeaderName = HeaderConstant.ApiKey;
        private readonly IChacedApiKeyValidation _chacedApiKeyValidation;
        public ApiKeyMiddleware(RequestDelegate requestDelegate, IChacedApiKeyValidation chacedApiKeyValidation)
        {
            _requestDelegate = requestDelegate;
            _chacedApiKeyValidation = chacedApiKeyValidation;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var endpoint = context.GetEndpoint();
            if(endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null)
            {
                await _requestDelegate(context);
                return;
            }
            if(!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var apiKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Api Key is missing");
                return;
            }
            if(! await _chacedApiKeyValidation.IsValidApiKeyAsync(apiKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Invalid Api Key");
                return;
            }
            await _requestDelegate(context);
        }



    }
}
