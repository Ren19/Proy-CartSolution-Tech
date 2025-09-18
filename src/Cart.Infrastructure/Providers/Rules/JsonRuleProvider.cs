using System.Text.Json;
using Cart.Domain.Contracts;
using Cart.Domain.Models;

namespace Cart.Infrastructure.Providers.Rules;

public sealed class JsonRuleProvider : IRuleProvider
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions;

    public JsonRuleProvider(string filePath)
    {
        _filePath = filePath;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<ProductRule> GetRulesAsync(long productId, CancellationToken ct = default)
    {
        if (!File.Exists(_filePath))
            throw new FileNotFoundException($"Product rules file not found: {_filePath}");

        var jsonContent = await File.ReadAllTextAsync(_filePath, ct);
        
        var productRule = JsonSerializer.Deserialize<ProductRule>(jsonContent, _jsonOptions);
        
        if (productRule == null)
            throw new InvalidOperationException("Failed to deserialize product rules");

        if (productRule.ProductId != productId)
            throw new InvalidOperationException($"Product ID mismatch. Requested: {productId}, Found: {productRule.ProductId}");

        return productRule;
    }
}