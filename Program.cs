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
        builder.Services.AddTransient<AnalyticsDbContext>();
        builder.Services.AddSingleton<Func<AnalyticsDbContext>>(sp => sp.GetRequiredService<AnalyticsDbContext>);
        
        var connectionString = builder.Configuration.GetConnectionString("ClickHouse");
        builder.Services.AddTransient<ClickHouseConnection>(opt => new ClickHouseConnection(connectionString));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }
        
        var apiKey = builder.Configuration.GetValue<string>("ApiKey");
        if (!string.IsNullOrEmpty(apiKey))
            app.Use(async (context, next) =>
            {
                if (!context.Request.Headers.TryGetValue("X-API-KEY", out var extractedApiKey) ||
                    extractedApiKey != apiKey)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Unauthorized");
                    return;
                }
                await next();
            });

        app.UseHttpsRedirection();

        app.MapPost("/addEvent",
            (AddEventRequest request, IAnalyticsPresenter analyticsPresenter) => analyticsPresenter.AddEvent(request))
            .WithName("AddEvent");
        
        app.MapPost("/addEvents",
            (AddEventsRequest request, IAnalyticsPresenter analyticsPresenter) => analyticsPresenter.AddEvents(request.Events))
            .WithName("AddEvents");

        app.Run();
    }
}