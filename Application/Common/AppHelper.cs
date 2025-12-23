
using Microsoft.AspNetCore.Http;

namespace Application.Common
{
    public class AppHelper
    {
        public static void AddHeaderIfNotExists(HttpContext httpContext, string key, string value)
        {
            if (!httpContext.Response.Headers.ContainsKey(key))
            {
                httpContext.Response.Headers.Append(key, value);
            }
        }
    }
}
