using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
    options.SwaggerDoc("v1", new() { Title = "Menedżer finansów osobistych", Version = "v1" }));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

app.MapGet("/health", (TimeProvider clock) => new ApiStatus("ok", clock.GetUtcNow()))
    .WithTags("System")
    .WithSummary("Sprawdza, czy API odpowiada i zwraca czas serwera w UTC.");

app.Run();

internal record ApiStatus(string Status, DateTimeOffset UtcNow);
