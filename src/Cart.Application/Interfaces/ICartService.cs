using Cart.Application.Dtos;
using Cart.Common.Abstractions;
using Cart.Domain.Entities;
using CartEntity = Cart.Domain.Entities.Cart;

namespace Cart.Application.Interfaces;

public interface ICartService
{
    Task<Result<CartEntity>> AddItemAsync(AddItemDto dto, CancellationToken ct = default);
    Task<Result<CartEntity>> UpdateItemAsync(UpdateItemDto dto, CancellationToken ct = default);
    Task<Result<CartEntity>> ChangeQuantityAsync(ChangeQtyDto dto, CancellationToken ct = default);
    Task<Result<CartEntity>> RemoveItemAsync(long productId, CancellationToken ct = default);
    Task<Result<CartEntity>> GetCartAsync(string? cartId = null, CancellationToken ct = default);
}
