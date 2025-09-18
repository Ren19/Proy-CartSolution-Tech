using Cart.Domain.Contracts;
using Cart.Domain.Entities;
using CartEntity = Cart.Domain.Entities.Cart;

namespace Cart.Infrastructure.Persistence.InMemory;

public sealed class InMemoryCartRepository : ICartRepository
{
    private static CartEntity _cart = new("c1", new List<CartItem>(), "PEN", 0);

    public Task<CartEntity> GetAsync(string cartId, CancellationToken ct = default)
    {
        var itemsCopy = _cart.Items.ToList();
        var cartCopy = _cart with { Items = itemsCopy };
        return Task.FromResult(cartCopy);
    }

    public Task UpsertItemAsync(string cartId, CartItem item, CancellationToken ct = default)
    {
        var currentItems = _cart.Items.ToList();
        currentItems.RemoveAll(i => i.ProductId == item.ProductId);
        currentItems.Add(item);
        
        var newSubtotal = currentItems.Sum(i => i.Subtotal);
        _cart = new CartEntity("c1", currentItems, "PEN", newSubtotal);
        
        return Task.CompletedTask;
    }

    public Task RemoveItemAsync(string cartId, long productId, CancellationToken ct = default)
    {
        var currentItems = _cart.Items.ToList();
        currentItems.RemoveAll(i => i.ProductId == productId);
        
        var newSubtotal = currentItems.Sum(i => i.Subtotal);
        _cart = new CartEntity("c1", currentItems, "PEN", newSubtotal);
        
        return Task.CompletedTask;
    }
}
