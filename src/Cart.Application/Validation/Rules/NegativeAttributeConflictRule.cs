using Cart.Application.Dtos;
using Cart.Application.Interfaces;
using Cart.Common.Abstractions;
using Cart.Common.Constants;
using Cart.Domain.Models;

namespace Cart.Application.Validation.Rules;

public sealed class NegativeAttributeConflictRule : IValidationRule
{
    public Task<Result<object>> ValidateAsync(ProductRule product, List<GroupSel> groups, CancellationToken ct)
    {
        foreach (var group in groups)
        {
            var groupAttribute = product.GroupAttributes.FirstOrDefault(ga => 
                ga.GroupAttributeId == group.GroupAttributeId);
            
            if (groupAttribute == null) continue;
            
            var selectedAttributeIds = new HashSet<long>(group.Attributes.Select(a => a.AttributeId));
            
            foreach (var attribute in group.Attributes)
            {
                var attributeRule = groupAttribute.Attributes.FirstOrDefault(a => 
                    a.AttributeId == attribute.AttributeId);
                
                if (attributeRule?.NegativeAttributeId.HasValue == true)
                {
                    var negativeAttributeId = attributeRule.NegativeAttributeId.Value;
                    
                    if (selectedAttributeIds.Contains(negativeAttributeId))
                    {
                        var negativeAttribute = groupAttribute.Attributes.FirstOrDefault(a => 
                            a.AttributeId == negativeAttributeId);
                        
                        return Task.FromResult(Result<object>.Fail(
                            ErrorCodes.AttributeConflict,
                            "Atributos incompatibles",
                            $"Los atributos '{attributeRule.Name}' y '{negativeAttribute?.Name}' no pueden seleccionarse juntos",
                            422));
                    }
                }
            }
        }
        
        return Task.FromResult(Result<object>.Ok(new object()));
    }
}