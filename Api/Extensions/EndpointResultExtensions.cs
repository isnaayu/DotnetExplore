using Application.Common.Errors;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Api.Extensions
{
    public static class EndpointResultExtensions
    {
        public static IResult ToProblem(this Error error, HttpContext context)
        {
            return CreateProblem(error, context);
        }
        public static IResult ToProblem(this List<Error> errors, HttpContext context)
        {
            if(errors.Count is 0)
            {
                return Results.Problem();
            }
            return CreateProblem(errors, context);
        }
        public static IResult ToProblem(this IDictionary<string, string[]> errors, HttpContext context)
        {
            if(errors.Count is 0)
            {
                return Results.Problem();
            }
            return CreateProblem(errors, context);
        }
        public static IResult CreateProblem(Error error, HttpContext context)
        {
            bool isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Local";
            var traceId = Activity.Current?.Id ?? context?.TraceIdentifier;
            var instance = isDevelopment ? null : $"{context.Request.Method} {context.Request.Path}";
            var problemDetails = new ProblemDetails
            {
                Title = error.Code,
                Status = GetStatusCode(error.Code),
                Detail = error.Message,
                Instance = instance,
                Extensions =
                {
                    { "traceId", traceId },
                    { "timestamp", DateTime.UtcNow }
                }
            };
            return Results.Problem(problemDetails);
        }
        public static IResult CreateProblem(List<Error> errors, HttpContext context)
        {
            bool isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Local";
            var traceId = Activity.Current?.Id ?? context?.TraceIdentifier;
            var instance = isDevelopment ? null : $"{context.Request.Method} {context.Request.Path}";
            var validationProblems = new HttpValidationProblemDetails(errors.ToDictionary(k => k.Code, v => new[] { v.Message }));
            validationProblems.Title = "bad_request";
            validationProblems.Status = GetStatusCode(errors.First().Code);
            validationProblems.Detail = "One or more validation errors occurred.";
            validationProblems.Instance = instance;
            validationProblems.Extensions.Add("traceId", traceId);
            validationProblems.Extensions.Add("timestamp", DateTime.UtcNow);
            return Results.BadRequest(validationProblems);

        }

        public static IResult CreateProblem(IDictionary<string, string[]> errors, HttpContext context)
        {
            bool isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Local";
            var traceId = Activity.Current?.Id ?? context?.TraceIdentifier;
            var instance = isDevelopment ? null : $"{context.Request.Method} {context.Request.Path}";
            var validationProblems = new ValidationProblemDetails(errors);
            validationProblems.Title = "bad_request";
            validationProblems.Status = (int)StatusCodes.Status400BadRequest;
            validationProblems.Detail = "One or more validation errors occurred.";
            validationProblems.Instance = instance;
            validationProblems.Extensions.Add("traceId", traceId);
            validationProblems.Extensions.Add("timestamp", DateTime.UtcNow);
            return Results.BadRequest(validationProblems);

        }

        private static int GetStatusCode(string code) => code switch
        {
            "conflict" => StatusCodes.Status409Conflict,
            "bad_request" => StatusCodes.Status400BadRequest,
            "not_found" => StatusCodes.Status404NotFound,
            "unauthorized" => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status500InternalServerError
        };

    }
}
