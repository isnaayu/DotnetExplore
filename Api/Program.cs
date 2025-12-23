using Api;
using Api.Extensions;
using Application.Common.Constants;
using Application.Extensions;
using Application.Middlewares;
using Infrastructure.Logging;
using Microsoft.OpenApi.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.json",
        optional: true,
        reloadOnChange: true);

var environment = builder.Environment.EnvironmentName;
builder.Configuration.AddJsonFile($"appsettings.{environment}.json",
    optional: true,
    reloadOnChange: true);
builder.Configuration.AddEnvironmentVariables();

builder.Host.UseSerilog((context, logConfig) =>
{
    logConfig
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("ApplicationName", typeof(Program).Assembly.GetName().Name)
        .Enrich.WithProperty("Environment", context.HostingEnvironment)
        .Enrich.With(new ThreadPriorityEnricher());
});

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddApiLayer(builder.Configuration);
builder.Services.RegisterEndpointsFromAssemblyContaining<IApiMarker>();
// Add services to the container.

//builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{

    c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Description = "API Key needed to access the endpoints. Use header: " + HeaderConstant.ApiKey,
        In = ParameterLocation.Header,
        Name = HeaderConstant.ApiKey,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "ApiKey" }
            },
            new string[] {}
        }
    });
});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.Equals("Local") || app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<SecurityHeaderMiddleware>();
app.UseMiddleware<ApiKeyMiddleware>();
app.UseSerilogRequestLogging(opt => opt.EnrichDiagnosticContext = RequestEnricher.LogAdditionalInfo);

app.UseHttpsRedirection();

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();
app.MapEndpoint();

app.Run();
