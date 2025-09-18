using Cart.Application.Dtos;
using Cart.Common.Abstractions;
using Cart.Domain.Models;

namespace Cart.Application.Interfaces;

public interface IValidationRule
{
    Task<Result<object>> ValidateAsync(ProductRule product, List<GroupSel> groups, CancellationToken ct);
}
