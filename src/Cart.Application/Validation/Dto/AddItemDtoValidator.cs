using FluentValidation;
using Cart.Application.Dtos;

namespace Cart.Application.Validation.Dto;

public sealed class AddItemDtoValidator : AbstractValidator<AddItemDto>
{
    public AddItemDtoValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.Groups).NotNull();
    }
}
