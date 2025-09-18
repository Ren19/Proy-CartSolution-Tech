using Cart.Application.Dtos;
using Cart.Application.Interfaces;
using Cart.Common.Abstractions;
using Cart.Common.Constants;
using Cart.Domain.Models;

namespace Cart.Application.Validation.Rules;

public sealed class AttributesBelongRule : IValidationRule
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
                var attributeExists = groupAttribute.Attributes.Any(a => 
                    a.AttributeId == attribute.AttributeId);
                
                if (!attributeExists) 
                    return Task.FromResult(Result<object>.Fail(
                        ErrorCodes.AttributeNotFound, 
                        "Atributo inexistente", 
                        $"El atributo {attribute.AttributeId} no pertenece al grupo {group.GroupAttributeId}", 
                        422));
            }
        }
        
        return Task.FromResult(Result<object>.Ok(new object()));
    }
}