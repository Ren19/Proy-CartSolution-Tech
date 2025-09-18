namespace Cart.Common.Abstractions;

public sealed record Result<T>(bool Success, T? Data, Error? Error)
{
    public static Result<T> Ok(T data) => new(true, data, null);
    public static Result<T> Fail(string code, string title, string detail, int status) => new(false, default, new Error(code, title, detail, status));
}