using Application.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Application.Middlewares
{
    public class SecurityHeaderMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            IHeaderDictionary headers = context.Response.Headers;
            StringValues emptyHeaderValue = string.Empty;
            headers.Remove("X-Powered-By");
            headers.Remove("Server");
            headers.Remove("X-AspNet-Version");

            context.Response.OnStarting(() =>
            {
                AppHelper.AddHeaderIfNotExists(context, "Content-Security-Policy", "default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; font-src 'self'; connect-src 'self'; frame-ancestors 'none'; base-uri 'self'; form-action 'self';");
                AppHelper.AddHeaderIfNotExists(context, "X-Content-Type-Options", "nosniff");
                AppHelper.AddHeaderIfNotExists(context,"X-Frame-Options", "DENY");
                AppHelper.AddHeaderIfNotExists(context,"X-XSS-Protection", "0");
                AppHelper.AddHeaderIfNotExists(context, "X-permitted-Cross-Domain-Policies", "none");
                AppHelper.AddHeaderIfNotExists(context,"Referrer-Policy", "no-referrer");
                AppHelper.AddHeaderIfNotExists(context, "Permissions-Policy", "interest-cohort=(), autoplay=(), encrypted-media=(), fullscreen=(), geolocation=(), microphone=(), midi=(), camera=(), gyroscope=(), magnetometer=(), usb=()");
                return Task.CompletedTask;
            });
            await next(context);
        }
    }
}
