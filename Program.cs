using System.Text.Json;
using AnalyticsServer.Caching;
using AnalyticsServer.Model;
using AnalyticsServer.Model.Pool;
using AnalyticsServer.Presentation;
using AnalyticsServer.Repository;
using AnalyticsServer.Request;
using ClickHouse.Client.ADO;

namespace AnalyticsServer;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddHostedService<AnalyticsEventBufferService>();

        builder.Services.AddScoped<IAnalyticsPresenter, AnalyticsPresenter>();
        builder.Services.AddSingleton<IDataPool, DataPool>();
        builder.Services.AddSingleton<IObjectPool, ObjectPool>();
        builder.Services.AddSingleton<ICacheService<string>, CacheService<string>>();
        builder.Services.AddScoped<AnalyticsModel>();
        builder.Services.AddTransient<IAnalyticsDbContext, AnalyticsDbContext>();
        builder.Services.AddSingleton<Func<IAnalyticsDbContext>>(sp => sp.GetRequiredService<IAnalyticsDbContext>);
        
        builder.Services.AddLogging(config =>
        {
            config.AddSimpleConsole(options =>
            {
                options.TimestampFormat = "[yyyy-MM-dd HH:mm:ss] ";
                options.IncludeScopes = true;
                // You can set other options here if needed
            });
        });


        var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING") ??
                               builder.Configuration.GetConnectionString("ClickHouse");
        builder.Services.AddTransient<ClickHouseConnection>(opt => new ClickHouseConnection(connectionString));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }
        
        app.UseMiddleware<RequestsCounterMiddleware>();

        var apiKey = Environment.GetEnvironmentVariable("API_KEY") ??
                     builder.Configuration.GetValue<string>("ApiKey");
        // Without a key the API-key check below is skipped entirely, so outside
        // Development a missing key must stop the app instead of opening the API.
        if (string.IsNullOrEmpty(apiKey) && !app.Environment.IsDevelopment())
            throw new InvalidOperationException(
                "API key is not configured. Set the API_KEY environment variable.");
        if (!string.IsNullOrEmpty(apiKey))
            app.Use(async (context, next) =>
            {
                if (context.Request.Path.StartsWithSegments("/adjust"))
                {
                    await next();
                    return;
                }
                
                if (!context.Request.Headers.TryGetValue("X-API-KEY", out var extractedApiKey) ||
                    extractedApiKey != apiKey)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Unauthorized");
                    return;
                }

                await next();
            });
        
        app.Use(async (context, next) =>
        {
            if (HttpMethods.IsPost(context.Request.Method))
            {
                try
                {
                    await next();
                }
                catch (JsonException jsonEx)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsJsonAsync(new { error = $"Json parse error: {jsonEx.Message}" });
                    return;
                }
                catch (Exception ex)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsJsonAsync(new { error = $"Error: {ex.Message}" });
                    return;
                }
            }
            else
            {
                await next();
            }
        });

        app.MapPost("/addEvent",
                async (HttpRequest request, IAnalyticsPresenter analyticsPresenter) =>
                {
                    var req = await request.ReadFromJsonAsync<AddEventRequest>();
                    if (req == null) throw new Exception("Can't parse request");
                    return analyticsPresenter.AddEvent(req);
                })
            .WithName("AddEvent");

        app.MapPost("/addEvents",
            async (HttpRequest request, IAnalyticsPresenter analyticsPresenter) =>
            {
                var req = await request.ReadFromJsonAsync<AddEventsRequest>();
                if (req == null) throw new Exception("Can't parse request");
                return analyticsPresenter.AddEvents(req.Events);
            })
            .WithName("AddEvents");

        app.MapGet("/adjust/{type}",
                (string type, HttpContext context, IAnalyticsPresenter analyticsPresenter) =>
                    analyticsPresenter.AddAdjustEvent(type, context))
            .WithName("AdjustInstall");

        app.Run();
    }
}