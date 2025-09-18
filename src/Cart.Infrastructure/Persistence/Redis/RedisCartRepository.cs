using Cart.Domain.Contracts;
using Cart.Domain.Entities;
using StackExchange.Redis;
using System.Text.Json;

namespace Cart.Infrastructure.Persistence.Redis;

public sealed class RedisCartRepository : ICartRepository
{
    readonly IDatabase _db;
    public RedisCartRepository(IConnectionMultiplexer mux) => _db = mux.GetDatabase();

    public async Task<Cart.Domain.Entities.Cart> GetAsync(string cartId, CancellationToken ct = default)
    {
        var key = $"cart:{cartId}:items";
        var entries = await _db.HashGetAllAsync(key);
        var items = new List<CartItem>();
        foreach (var e in entries)
            items.Add(JsonSerializer.Deserialize<CartItem>(e.Value!)!);
        var subtotal = items.Sum(i => i.Subtotal);
        return new Cart.Domain.Entities.Cart(cartId, items, "PEN", subtotal);
    }

    public async Task UpsertItemAsync(string cartId, CartItem item, CancellationToken ct = default)
    {
        var key = $"cart:{cartId}:items";
        await _db.HashSetAsync(key, item.ProductId.ToString(), JsonSerializer.Serialize(item));
        await _db.KeyExpireAsync(key, TimeSpan.FromHours(1));
    }

    public async Task RemoveItemAsync(string cartId, long productId, CancellationToken ct = default)
    {
        var key = $"cart:{cartId}:items";
        await _db.HashDeleteAsync(key, productId.ToString());
    }
}
