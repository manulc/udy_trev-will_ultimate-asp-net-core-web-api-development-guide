using System.Net;
using System.Text.Json;
using HotelListing.Api.Core.Exceptions;
using HotelListing.Api.Core.Models.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace HotelListing.Api.Core.Middlewares;

// Nota: Esta forma de crear un manejador global de excepciones a través de un middleware es la forma que se usaba antes de
// la versión 8 de .NET. (La versión 8 de .NET introdujo la interfaz "IExceptionHandler" para ello).
public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Something went wrong while processing {httpContext.Request.Path}.");

            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext httpContext, Exception ex)
    {
        HttpStatusCode httpStatusCode;
        string errorType;

        switch (ex)
        {
            case NotFoundException:
                httpStatusCode = HttpStatusCode.NotFound;
                errorType = "Not Found";
                break;
            default:
                httpStatusCode = HttpStatusCode.InternalServerError;
                errorType = "Failure";
                break;
        }

        ErrorDetailsDto errorDetails = new()
        {
            ErrorType = errorType,
            ErrorMessage = ex.Message
        };

        string jsonErrorDetails = JsonSerializer.Serialize(errorDetails);

        httpContext.Response.ContentType = "application/json";
        httpContext.Response.StatusCode = (int)httpStatusCode;

        return httpContext.Response.WriteAsync(jsonErrorDetails);
    }
}