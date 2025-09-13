using AnalyticsServer.Model;
using AnalyticsServer.Presentation;
using AnalyticsServer.Request;
using ClickHouse.EntityFrameworkCore.Extensions;

namespace AnalyticsServer;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        
        builder.Services.AddScoped<IAnalyticsPresenter, AnalyticsPresenter>();
        builder.Services.AddScoped<AnalyticsModel>();
        
        var connectionString = builder.Configuration.GetConnectionString("ClickHouse");
        builder.Services.AddDbContext<AnalyticsDbContext>(options =>
            options.UseClickHouse(connectionString));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.MapPost("/addEvent",
            (AddEventRequest request, IAnalyticsPresenter analyticsPresenter) => analyticsPresenter.AddEvent(request))
            .WithName("AddEvent");
        
        app.MapPost("/addEvents",
            (AddEventsRequest request, IAnalyticsPresenter analyticsPresenter) => analyticsPresenter.AddEvents(request))
            .WithName("AddEvents");

        app.Run();
    }
}