using Finance.Domain.Exceptions;
using Finance.Tests.Doubles;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Text.Json;
using Finance.Api.ExceptionHandling;
using Microsoft.Extensions.Logging;

namespace Finance.Tests.Api;

using Finance.Application.Exceptions;
using Microsoft.AspNetCore.Http;

public class ExceptionHandlingTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ExceptionHandlingTests(
        WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private WebApplicationFactory<Program> CreateFactory(
    Exception exception,
    TestLoggerProvider? loggerProvider = null)
    {
        return _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider>(new ThrowingTimeProvider(exception));
                if (loggerProvider is not null)
                {
                    services.AddSingleton<ILoggerProvider>(loggerProvider);
                }
            });
        });
    }

    [Fact]
    public async Task DomainValidationExceptionReturnsBadRequest()
    {
        const string message = "Nieprawidłowy dzień płatności.";
        using var factory = CreateFactory(new DomainValidationException(message));
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(400,json.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(message,json.RootElement.GetProperty("detail").GetString());
    }

    [Theory]
    [InlineData(nameof(NotFoundException), 404,"Nie znaleziono żądanego zasobu.")]
    [InlineData(nameof(ConflictException), 409,"Operacja jest niezgodna z aktualnym stanem danych.")]
    [InlineData(nameof(ExternalServiceUnavailableException), 503,"Usługa zewnętrzna jest niedostępna. Spróbuj ponownie później.")]
    [InlineData(nameof(InvalidOperationException), 500,"Nie udało się przetworzyć żądania.")]
    [InlineData(nameof(BadHttpRequestException), 400,"Nie można przetworzyć przesłanego żądania HTTP.")]
    [InlineData(nameof(BadHttpRequestException), 413,"Nie można przetworzyć przesłanego żądania HTTP.")]
    [InlineData(nameof(BadHttpRequestException), 415,"Nie można przetworzyć przesłanego żądania HTTP.")]
    public async Task ExceptionReturnsExpectedProblemDetails(
    string exceptionType,
    int expectedStatus,
    string expectedDetail)
    {
        const string technicalMessage = "Private technical information";
        Exception exception = exceptionType switch
        {
            nameof(NotFoundException) => new NotFoundException(technicalMessage),
            nameof(ConflictException) => new ConflictException(technicalMessage),
            nameof(ExternalServiceUnavailableException) => new ExternalServiceUnavailableException(technicalMessage),
            nameof(InvalidOperationException) => new InvalidOperationException(technicalMessage),
            nameof(BadHttpRequestException) => new BadHttpRequestException(technicalMessage, expectedStatus),
            _ => throw new ArgumentOutOfRangeException(nameof(exceptionType))
        };

        using var factory = CreateFactory(exception);
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/health");
        string body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);

        Assert.Equal(expectedStatus, (int)response.StatusCode);
        Assert.Equal(expectedStatus,json.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(expectedDetail,json.RootElement.GetProperty("detail").GetString());
        Assert.DoesNotContain(technicalMessage, body);
    }

    [Theory]
    [InlineData("/health", 500)]
    [InlineData("/missing-endpoint", 404)]
    public async Task ErrorResponseContainsRequestMetadata(
    string path,
    int expectedStatus)
    {
        using var factory = CreateFactory(new InvalidOperationException("Technical error"));
        using var client = factory.CreateClient();
        using var response = await client.GetAsync(path);

        Assert.Equal(expectedStatus, (int)response.StatusCode);
        Assert.Equal("application/problem+json",response.Content.Headers.ContentType?.MediaType);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(path,json.RootElement.GetProperty("instance").GetString());

        string? traceId = json.RootElement.GetProperty("traceId").GetString();

        Assert.False(string.IsNullOrWhiteSpace(traceId));
    }

    [Theory]
    [InlineData(500, LogLevel.Error)]
    [InlineData(503, LogLevel.Warning)]
    public async Task ServerExceptionsLogExactlyOnceWithTraceId(
    int expectedStatus,
    LogLevel expectedLevel)
    {
        const string technicalMessage = "Private technical information";

        Exception exception = expectedStatus == 500
            ? new InvalidOperationException(technicalMessage)
            : new ExternalServiceUnavailableException(technicalMessage);

        using var loggerProvider = new TestLoggerProvider();
        using var factory = CreateFactory(exception, loggerProvider);
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/health");
        Assert.Equal(expectedStatus, (int)response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        string? traceId = json.RootElement.GetProperty("traceId").GetString();
        Assert.False(string.IsNullOrWhiteSpace(traceId));
        var log = Assert.Single(loggerProvider.Entries, entry => entry.Category == typeof(GlobalExceptionHandler).FullName);
        Assert.Equal(expectedLevel, log.Level);
        var traceProperty = Assert.Single(log.Properties, property => property.Key == "TraceId");
        Assert.Equal(traceId, Assert.IsType<string>(traceProperty.Value));
        Assert.DoesNotContain(technicalMessage, log.Message);
        Assert.Null(log.Exception);
        Assert.DoesNotContain(loggerProvider.Entries, entry => ReferenceEquals(entry.Exception, exception));
    }
}

