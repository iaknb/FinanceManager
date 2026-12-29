using Finance.Application.Exceptions;
using Finance.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace Finance.Api.ExceptionHandling;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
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
            ExternalServiceUnavailableException => (StatusCodes.Status503ServiceUnavailable, "Usluga zewnetrzna jest niedostepna0"),
            _ => (StatusCodes.Status500InternalServerError, "wewnatrzny blad serwera")
        };

        var detail = statusCode == StatusCodes.Status500InternalServerError ? "Nie udalo sie przetworzyc zadania" : exception.Message;

        await Results.Problem(
            statusCode: statusCode,
            title: title,
            detail: detail).ExecuteAsync(httpContext);

        return true;
    }
}