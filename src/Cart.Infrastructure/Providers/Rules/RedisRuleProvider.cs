using System.Text.Json;
using Cart.Domain.Contracts;
using Cart.Domain.Models;
using StackExchange.Redis;

namespace Cart.Infrastructure.Providers.Rules;

public sealed class RedisRuleProvider : IRuleProvider
{
    private readonly IDatabase _database;
    private readonly JsonSerializerOptions _jsonOptions;

    public RedisRuleProvider(IConnectionMultiplexer connectionMultiplexer)
    {
        _database = connectionMultiplexer.GetDatabase();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<ProductRule> GetRulesAsync(long productId, CancellationToken ct = default)
    {
        var key = $"rules:{productId}";
        var jsonValue = await _database.StringGetAsync(key);
        
        if (jsonValue.IsNullOrEmpty)
            throw new InvalidOperationException($"Product rules not found for product ID: {productId}");

        var productRule = JsonSerializer.Deserialize<ProductRule>(jsonValue.ToString(), _jsonOptions);
        
        if (productRule == null)
            throw new InvalidOperationException($"Failed to deserialize product rules for product ID: {productId}");

        return productRule;
    }
}