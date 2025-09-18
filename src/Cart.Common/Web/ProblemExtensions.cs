using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Cart.Common.Abstractions;

namespace Cart.Common.Web;

public static class ProblemExtensions
{
    public static IActionResult ToProblem<T>(this Result<T> r, string? traceId = null)
    {
        var problemDetails = new ProblemDetails
        {
            Title = r.Error?.Title,
            Detail = r.Error?.Detail,
            Status = r.Error?.Status ?? 500
        };
        
        problemDetails.Extensions["success"] = false;
        problemDetails.Extensions["error"] = r.Error;
        problemDetails.Extensions["traceId"] = traceId;
        
        return new ObjectResult(problemDetails) { StatusCode = problemDetails.Status };
    }
}
