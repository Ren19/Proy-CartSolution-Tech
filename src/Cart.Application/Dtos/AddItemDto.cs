namespace Cart.Application.Dtos;

public sealed record AddItemDto(long ProductId, int Quantity, List<GroupSel> Groups);
