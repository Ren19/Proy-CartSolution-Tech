namespace Cart.Common.Abstractions;

public sealed record Error(string Code, string Title, string Detail, int Status);
