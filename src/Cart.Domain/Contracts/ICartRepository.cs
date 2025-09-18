using Cart.Domain.Entities;
using CartEntity = Cart.Domain.Entities.Cart;

namespace Cart.Domain.Contracts;

public interface ICartRepository
{
    Task<CartEntity> GetAsync(string cartId, CancellationToken ct = default);
    Task UpsertItemAsync(string cartId, CartItem item, CancellationToken ct = default);
    Task RemoveItemAsync(string cartId, long productId, CancellationToken ct = default);
}
