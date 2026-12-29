using System.Text.Json.Serialization;
using Finance.Api.ExceptionHandling;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new() { Title = "Menedżer finansów osobistych", Version = "v1" }));

var app = builder.Build();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

    app.MapGet("/debug/error", IResult () =>
    throw new Finance.Application.Exceptions.NotFoundException("Nie znaleziono przykladowego zasobu")).WithTags("test");
}

app.MapGet("/health", (TimeProvider clock) => new ApiStatus("ok", clock.GetUtcNow()))
    .WithTags("System")
    .WithSummary("Sprawdza, czy API odpowiada i zwraca czas serwera w UTC.");

app.Run();

internal record ApiStatus(string Status, DateTimeOffset UtcNow);
