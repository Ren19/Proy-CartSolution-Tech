using Cart.Application.Dtos;
using Cart.Application.Interfaces;
using Cart.Common.Abstractions;
using Cart.Common.Constants;
using Cart.Domain.Contracts;
using Cart.Domain.Entities;
using Cart.Domain.Models;
using CartEntity = Cart.Domain.Entities.Cart;

namespace Cart.Application.Services;

public sealed class CartService : ICartService
{
    private readonly ICartRepository _repo;
    private readonly IRuleProvider _rules;
    private readonly IEnumerable<IValidationRule> _validators;

    public CartService(ICartRepository repo, IRuleProvider rules, IEnumerable<IValidationRule> validators)
    {
        _repo = repo;
        _rules = rules;
        _validators = validators;
    }

    public async Task<Result<CartEntity>> AddItemAsync(AddItemDto dto, CancellationToken ct = default)
    {
        var productRule = await _rules.GetRulesAsync(dto.ProductId, ct);
        
        var validationResult = await ValidateProductRulesAsync(productRule, dto.Groups, ct);
        if (!validationResult.Success) 
            return Result<CartEntity>.Fail(validationResult.Error!.Code, validationResult.Error!.Title, validationResult.Error!.Detail, validationResult.Error!.Status);

        var priceImpact = CalculatePriceImpact(productRule, dto.Groups);
        var cart = await _repo.GetAsync("c1", ct);
        
        var existingItem = cart.Items.FirstOrDefault(x => x.ProductId == dto.ProductId);
        if (existingItem is null)
        {
            var newItem = new CartItem(dto.ProductId, dto.Quantity, productRule.Price + priceImpact, (productRule.Price + priceImpact) * dto.Quantity, MapToGroupSelections(dto.Groups));
            await _repo.UpsertItemAsync("c1", newItem, ct);
        }
        else
        {
            var updatedQuantity = existingItem.Quantity + dto.Quantity;
            var updatedItem = existingItem with { Quantity = updatedQuantity, Subtotal = existingItem.UnitPrice * updatedQuantity };
            await _repo.UpsertItemAsync("c1", updatedItem, ct);
        }

        var updatedCart = await _repo.GetAsync("c1", ct);
        return Result<CartEntity>.Ok(updatedCart);
    }

    public async Task<Result<CartEntity>> UpdateItemAsync(UpdateItemDto dto, CancellationToken ct = default)
    {
        var productRule = await _rules.GetRulesAsync(dto.ProductId, ct);
        
        var validationResult = await ValidateProductRulesAsync(productRule, dto.Groups, ct);
        if (!validationResult.Success) 
            return Result<CartEntity>.Fail(validationResult.Error!.Code, validationResult.Error!.Title, validationResult.Error!.Detail, validationResult.Error!.Status);

        var priceImpact = CalculatePriceImpact(productRule, dto.Groups);
        var cart = await _repo.GetAsync("c1", ct);
        
        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        if (existingItem is null) 
            return Result<CartEntity>.Fail(ErrorCodes.ItemNotFound, "Ítem no encontrado", "El producto no está en el carrito", 404);

        var updatedItem = existingItem with { UnitPrice = productRule.Price + priceImpact, Subtotal = (productRule.Price + priceImpact) * existingItem.Quantity, Groups = MapToGroupSelections(dto.Groups) };
        
        await _repo.UpsertItemAsync("c1", updatedItem, ct);
        var updatedCart = await _repo.GetAsync("c1", ct);
        return Result<CartEntity>.Ok(updatedCart);
    }

    public async Task<Result<CartEntity>> ChangeQuantityAsync(ChangeQtyDto dto, CancellationToken ct = default)
    {
        var cart = await _repo.GetAsync("c1", ct);
        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        
        if (existingItem is null) 
            return Result<CartEntity>.Fail(ErrorCodes.ItemNotFound, "Ítem no encontrado", "El producto no está en el carrito", 404);

        var newQuantity = Math.Max(0, dto.Quantity);
        if (newQuantity == 0)
        {
            await _repo.RemoveItemAsync("c1", dto.ProductId, ct);
        }
        else
        {
            var updatedItem = existingItem with { Quantity = newQuantity, Subtotal = existingItem.UnitPrice * newQuantity };
            await _repo.UpsertItemAsync("c1", updatedItem, ct);
        }

        var updatedCart = await _repo.GetAsync("c1", ct);
        return Result<CartEntity>.Ok(updatedCart);
    }

    public async Task<Result<CartEntity>> RemoveItemAsync(long productId, CancellationToken ct = default)
    {
        await _repo.RemoveItemAsync("c1", productId, ct);
        var updatedCart = await _repo.GetAsync("c1", ct);
        return Result<CartEntity>.Ok(updatedCart);
    }

    public async Task<Result<CartEntity>> GetCartAsync(string? cartId = null, CancellationToken ct = default)
    {
        var cart = await _repo.GetAsync(cartId ?? "c1", ct);
        return Result<CartEntity>.Ok(cart);
    }

    private async Task<Result<object>> ValidateProductRulesAsync(ProductRule productRule, List<GroupSel> groups, CancellationToken ct)
    {
        foreach (var validator in _validators)
        {
            var result = await validator.ValidateAsync(productRule, groups, ct);
            if (!result.Success) return result;
        }
        return Result<object>.Ok(new object());
    }

    private static decimal CalculatePriceImpact(ProductRule productRule, List<GroupSel> groups)
    {
        var totalImpact = 0m;
        
        foreach (var group in groups)
        {
            var groupAttribute = productRule.GroupAttributes.FirstOrDefault(ga => 
                ga.GroupAttributeId == group.GroupAttributeId);
            
            if (groupAttribute == null) continue;
            
            foreach (var attribute in group.Attributes)
            {
                var attributeRule = groupAttribute.Attributes.FirstOrDefault(a => 
                    a.AttributeId == attribute.AttributeId);
                
                if (attributeRule != null)
                {
                    totalImpact += attributeRule.PriceImpactAmount * attribute.Quantity;
                }
            }
        }
        
        return totalImpact;
    }

    private static List<GroupSelection> MapToGroupSelections(List<GroupSel> groups) =>
        groups.Select(group => new GroupSelection(
            group.GroupAttributeId, 
            group.Attributes.Select(attr => new AttributeSelection(attr.AttributeId, attr.Quantity)).ToList()
        )).ToList();
}