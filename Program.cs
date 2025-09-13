using AnalyticsServer.Model;
using AnalyticsServer.Presentation;
using ClickHouse.EntityFrameworkCore.Extensions;

namespace AnalyticsServer;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddHttpContextAccessor();
        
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
            (IAnalyticsPresenter analyticsPresenter) => analyticsPresenter.AddEvent())
            .WithName("AddEvent");

        app.Run();
    }
}