using Cart.Application.Dtos;
using Cart.Application.Interfaces;
using Cart.Common.Abstractions;
using Cart.Common.Constants;
using Cart.Domain.Models;

namespace Cart.Application.Validation.Rules;

public sealed class GroupExistsRule : IValidationRule
{
    public Task<Result<object>> ValidateAsync(ProductRule product, List<GroupSel> groups, CancellationToken ct)
    {
        foreach (var group in groups)
        {
            var groupExists = product.GroupAttributes.Any(ga => 
                ga.GroupAttributeId == group.GroupAttributeId);
            
            if (!groupExists) 
                return Task.FromResult(Result<object>.Fail(
                    ErrorCodes.GroupNotFound, 
                    "Grupo inexistente", 
                    $"El grupo {group.GroupAttributeId} no existe para este producto", 
                    422));
        }
        
        return Task.FromResult(Result<object>.Ok(new object()));
    }
}