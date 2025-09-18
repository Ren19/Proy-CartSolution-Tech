using Cart.Application.Dtos;
using Cart.Application.Interfaces;
using Cart.Common.Abstractions;
using Cart.Common.Constants;
using Cart.Domain.Models;

namespace Cart.Application.Validation.Rules;

public sealed class AttributeMaxQuantityRule : IValidationRule
{
    public Task<Result<object>> ValidateAsync(ProductRule product, List<GroupSel> groups, CancellationToken ct)
    {
        foreach (var group in groups)
        {
            var groupAttribute = product.GroupAttributes.FirstOrDefault(ga => 
                ga.GroupAttributeId == group.GroupAttributeId);
            
            if (groupAttribute == null) continue;
            
            foreach (var attribute in group.Attributes)
            {
                var attributeRule = groupAttribute.Attributes.FirstOrDefault(a => 
                    a.AttributeId == attribute.AttributeId);
                
                if (attributeRule == null) continue;
                
                if (attribute.Quantity > attributeRule.MaxQuantity)
                    return Task.FromResult(Result<object>.Fail(
                        ErrorCodes.AttributeMaxExceeded,
                        "Cantidad supera el máximo",
                        $"El atributo {attributeRule.Name} permite máximo {attributeRule.MaxQuantity} unidades, se solicitó {attribute.Quantity}",
                        422));
            }
        }
        
        return Task.FromResult(Result<object>.Ok(new object()));
    }
}