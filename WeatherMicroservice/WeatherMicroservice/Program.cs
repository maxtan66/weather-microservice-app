using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using WeatherMicroservice.Clients;
using WeatherMicroservice.Data;
using WeatherMicroservice.Repositories;
using WeatherMicroservice.Services;


var builder = WebApplication.CreateBuilder(args);

var apiKey = builder.Configuration["ApiKey"] 
             ?? Environment.GetEnvironmentVariable("API_KEY");

var dbPath = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dbPath);

var connectionString =
    builder.Configuration.GetConnectionString("WeatherDb")
    ?? $"Data Source={Path.Combine(dbPath, "weather.db")}";

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(connectionString));

builder.Services.AddMemoryCache();

builder.Services.AddScoped<IWeatherRepository, WeatherRepository>();
builder.Services.AddScoped<IWeatherAlertSubscriptionRepository, WeatherAlertSubscriptionRepository>();
builder.Services.AddScoped<IWeatherService, WeatherService>();
builder.Services.AddScoped<IOpenWeatherClient, OpenWeatherClient>();
builder.Services.AddHttpClient<OpenWeatherClient>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Weather API", Version = "v1" });

    c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Description = "API Key needed to access endpoints. Add in the request header as 'X-API-KEY: {key}'",
        Name = "X-API-KEY",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "ApiKey" }
            },
            new List<string>()
        }
    }); 
});

var app = builder.Build();

app.UseMiddleware<WeatherMicroservice.Middleware.GlobalExceptionMiddleware>();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? "";
    
    if (path.StartsWith("/swagger") || path == "/")
    {
        await next();
        return;
    }

    if (!context.Request.Headers.TryGetValue("X-API-KEY", out var extractedApiKey))
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsync("API Key missing");
        return;
    }

    if (!string.Equals(extractedApiKey, apiKey))
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsync("Unauthorized client");
        return;
    }

    await next();
});


app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Weather API v1");
    c.RoutePrefix = "swagger"; 
});

app.UseHttpsRedirection();
app.MapControllers();

app.Run(); 
