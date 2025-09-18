using Cart.Application.Dtos;
using Cart.Application.Interfaces;
using Cart.Common.Abstractions;
using Cart.Common.Constants;
using Cart.Domain.Enums;
using Cart.Domain.Models;

namespace Cart.Application.Validation.Rules;

public sealed class GroupQuantityRule : IValidationRule
{
    public Task<Result<object>> ValidateAsync(ProductRule product, List<GroupSel> groups, CancellationToken ct)
    {
        foreach (var group in groups)
        {
            var groupAttribute = product.GroupAttributes.FirstOrDefault(ga => 
                ga.GroupAttributeId == group.GroupAttributeId);
            
            if (groupAttribute == null) continue;
            
            var totalQuantity = group.Attributes.Sum(a => a.Quantity);
            var expectedQuantity = groupAttribute.QuantityInformation.GroupAttributeQuantity;
            var verifyValue = groupAttribute.QuantityInformation.VerifyValue;
            
            var isValid = verifyValue switch
            {
                VerifyValue.EqualThan => totalQuantity == expectedQuantity,
                VerifyValue.LowerEqualThan => totalQuantity <= expectedQuantity,
                VerifyValue.GreaterEqualThan => totalQuantity >= expectedQuantity,
                _ => false
            };
            
            if (!isValid)
                return Task.FromResult(Result<object>.Fail(
                    ErrorCodes.GroupQuantityMismatch,
                    "Cantidad de grupo incorrecta",
                    $"El grupo {group.GroupAttributeId} requiere {GetQuantityMessage(verifyValue, expectedQuantity)} pero se proporcionó {totalQuantity}",
                    422));
        }
        
        return Task.FromResult(Result<object>.Ok(new object()));
    }
    
    private static string GetQuantityMessage(VerifyValue verifyValue, int expectedQuantity) =>
        verifyValue switch
        {
            VerifyValue.EqualThan => $"exactamente {expectedQuantity}",
            VerifyValue.LowerEqualThan => $"máximo {expectedQuantity}",
            VerifyValue.GreaterEqualThan => $"mínimo {expectedQuantity}",
            _ => $"{expectedQuantity}"
        };
}