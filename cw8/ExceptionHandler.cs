using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using cw8.Exceptions;

namespace cw8;

public class ExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {

        var statusCode = exception switch
        {
            NotFoundException => StatusCodes.Status404NotFound,
            ConflictException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };
        
        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = statusCode,
                Detail = statusCode == 500 ? string.Empty : exception.Message,
                Title = "Mamy problem"
            },
            cancellationToken
        );

        return true;
    }
}