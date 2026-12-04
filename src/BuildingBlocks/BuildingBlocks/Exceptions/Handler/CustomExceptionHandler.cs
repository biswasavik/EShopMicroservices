using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace BuildingBlocks.Exceptions.Handler;

public class CustomExceptionHandler(ILogger<CustomExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError("Error Message: {ErrorMessage}, Time of occurrence: {TimeOfOccurrence}", exception.Message, DateTime.UtcNow);

        (string detail, string title, int statusCode) details = exception switch
        {
            BadRequestException badRequestException => (badRequestException.Details ?? badRequestException.Message, badRequestException.GetType().Name, StatusCodes.Status400BadRequest),
            NotFoundException notFoundException => (notFoundException.Message ?? notFoundException.InnerException?.Message!, notFoundException.GetType().Name, StatusCodes.Status404NotFound),
            InternalServerException internalServerException => (internalServerException.Details ?? internalServerException.Message, internalServerException.GetType().Name, StatusCodes.Status500InternalServerError),
            ValidationException validationException => (validationException.Message ?? validationException.InnerException?.Message!, validationException.GetType().Name, StatusCodes.Status400BadRequest),
            _ => (exception.Message, exception.GetType().Name, StatusCodes.Status500InternalServerError)
        };

        var problemDetails = new ProblemDetails
        {
            Title = details.title,
            Detail = details.detail,
            Status = details.statusCode
        };

        problemDetails.Extensions.Add("traceId", httpContext.TraceIdentifier);

        if(exception is ValidationException validationExceptions)
        {
            problemDetails.Extensions.Add("ValidationErrors", validationExceptions.ValidationResult.ErrorMessage);
        }

        httpContext.Response.StatusCode = details.statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}
