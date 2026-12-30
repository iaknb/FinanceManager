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
            BadHttpRequestException badRequest => (badRequest.StatusCode, "blad zadania HTTP"),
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

        var detail = exception switch
        {
            DomainValidationException validationException =>
                validationException.Message,

            NotFoundException =>
                "Nie znaleziono żądanego zasobu.",

            ConflictException =>
                "Operacja jest niezgodna z aktualnym stanem danych.",

            ExternalServiceUnavailableException =>
                "Usługa zewnętrzna jest niedostępna. Spróbuj ponownie później.",

            BadHttpRequestException =>
                "Nie można przetworzyć przesłanego żądania HTTP.",

            _ => "Nie udało się przetworzyć żądania."
        };

        await Results.Problem(
            statusCode: statusCode,
            title: title,
            detail: detail).ExecuteAsync(httpContext);

        return true;
    }
}