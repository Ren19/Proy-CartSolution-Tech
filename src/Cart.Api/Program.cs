using Cart.Api.Extensions;
using Cart.Application.Interfaces;
using Cart.Application.Services;
using Cart.Common.Web;
using Cart.Domain.Contracts;
using Cart.Infrastructure.Persistence.InMemory;
using Cart.Infrastructure.Providers.Rules;
using Microsoft.OpenApi.Models;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => 
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Cart API", Version = "v1" });
});

ConfigureServices(builder.Services, builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();

static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
{
    var useRedis = configuration.GetValue<bool>("UseRedis", false);
    
    if (useRedis)
    {
        ConfigureRedisServices(services, configuration);
    }
    else
    {
        ConfigureInMemoryServices(services);
    }

    services.AddScoped<ICartService, CartService>();
    services.AddValidationWithReflection(typeof(ICartService).Assembly);
}

static void ConfigureRedisServices(IServiceCollection services, IConfiguration configuration)
{
    var connectionString = configuration.GetValue<string>("Redis:ConnectionString") ?? "localhost:6379,abortConnect=false";
    var multiplexer = ConnectionMultiplexer.Connect(connectionString);
    
    services.AddSingleton<IConnectionMultiplexer>(multiplexer);
    services.AddScoped<ICartRepository, Cart.Infrastructure.Persistence.Redis.RedisCartRepository>();
    services.AddScoped<IRuleProvider, Cart.Infrastructure.Providers.Rules.RedisRuleProvider>();
}

static void ConfigureInMemoryServices(IServiceCollection services)
{
    services.AddScoped<ICartRepository, InMemoryCartRepository>();
    services.AddScoped<IRuleProvider>(_ => 
        new JsonRuleProvider(Path.Combine(AppContext.BaseDirectory, "product.json")));
}