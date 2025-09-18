using Cart.Domain.Models;

namespace Cart.Domain.Contracts;

public interface IRuleProvider
{
    Task<ProductRule> GetRulesAsync(long productId, CancellationToken ct = default);
}
