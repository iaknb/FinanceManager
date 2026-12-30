using Finance.Application.Exceptions;
using Finance.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace Finance.Api.ExceptionHandling;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            DomainValidationException => (StatusCodes.Status400BadRequest, "Nieprawidlowe dane"),
            NotFoundException => (StatusCodes.Status404NotFound, "Nie znaleziono zasobu"),
            ConflictException => (StatusCodes.Status409Conflict, "Konflikt danych"),
            ExternalServiceUnavailableException => (StatusCodes.Status503ServiceUnavailable, "Usluga zewnetrzna jest niedostepna"),
            _ => (StatusCodes.Status500InternalServerError, "wewnatrzny blad serwera")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                "Unexpected error. ExceptionType: {ExceptionType}, TraceId: {TraceId}", exception.GetType().Name,
                httpContext.TraceIdentifier);
        } else if (exception is ExternalServiceUnavailableException)
        {
            _logger.LogWarning(
                "External service is unvailable. TraceId: {TraceId}",
                httpContext.TraceIdentifier);
        }

        var detail = statusCode == StatusCodes.Status500InternalServerError ? "Nie udalo sie przetworzyc zadania" : exception.Message;

        await Results.Problem(
            statusCode: statusCode,
            title: title,
            detail: detail).ExecuteAsync(httpContext);

        return true;
    }
}