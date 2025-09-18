namespace Cart.Application.Dtos;

public sealed record UpdateItemDto(long ProductId, List<GroupSel> Groups);
