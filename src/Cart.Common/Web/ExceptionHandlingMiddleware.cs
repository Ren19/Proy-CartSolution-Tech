using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Cart.Common.Abstractions;

namespace Cart.Common.Web;

public sealed class ExceptionHandlingMiddleware
{
    readonly RequestDelegate _next;
    public ExceptionHandlingMiddleware(RequestDelegate next) => _next = next;
    public async Task Invoke(HttpContext ctx)
    {
        try { await _next(ctx); }
        catch (Exception ex)
        {
            var traceId = ctx.TraceIdentifier;
            ctx.Response.ContentType = "application/json";
            ctx.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            var payload = new
            {
                success = false,
                error = new Error("UNHANDLED", "Unhandled Error", ex.Message, 500),
                traceId
            };
            await ctx.Response.WriteAsync(JsonSerializer.Serialize(payload));
        }
    }
}
