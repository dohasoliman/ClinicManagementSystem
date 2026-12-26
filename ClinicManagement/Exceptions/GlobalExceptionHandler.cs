using Microsoft.AspNetCore.Diagnostics;
using System.Diagnostics;

namespace ClinicManagement.Exceptions
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if(exception is not AppException)
            {
                var traceId = Activity.Current.Id ?? httpContext.TraceIdentifier;

                logger.LogError(exception, "Unhandled exception for {Method} {Path} (traceId {TraceId})",
                    httpContext.Request.Method, httpContext.Request.Path, traceId);
            }

            var result = exception is AppException appException ?
                        Results.Problem(statusCode: appException.StatusCode, detail: appException.Message, instance: httpContext.Request.Path)
                        : Results.Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "unexpected error", instance: httpContext.Request.Path);
            await result.ExecuteAsync(httpContext);
            return true;
        }
    }
}
