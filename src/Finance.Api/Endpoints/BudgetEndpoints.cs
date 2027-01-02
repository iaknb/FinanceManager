using Finance.Application.Budgets;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Endpoints;

public static class BudgetEndpoints
{
    public static IEndpointRouteBuilder MapBudgetEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/budgets")
            .WithTags("Budgets");

        group.MapPost("/", async (
            CreateBudgetRequest request,
            [FromServices] BudgetService service,
            CancellationToken ct) =>
        {
            var budget = await service.CreateAsync(request, ct);

            return TypedResults.Created(
                $"/budgets/{budget.Id}",
                budget);
        });

        group.MapGet("/", async (
            [FromQuery] DateOnly month,
            [FromServices] BudgetService service,
            CancellationToken ct) =>
        {
            var budgets = await service.ReadMonthlyAsync(month, ct);
            return TypedResults.Ok(budgets);
        });
        group.MapGet("/{id}", async (
        [FromRoute] Guid id,
        [FromServices] BudgetService service,
        CancellationToken ct) =>
        {
            var budget = await service.GetAsync(id, ct);

            return TypedResults.Ok(budget);
        });

        group.MapPut("/{id}", async (
        [FromRoute] Guid id,
        UpdateBudgetRequest request,
        [FromServices] BudgetService service,
        CancellationToken ct) =>
        {
            var budget = await service.UpdateAsync(id, request, ct);

            return TypedResults.Ok(budget);
        });

        group.MapDelete("/{id}", async (
            [FromRoute] Guid id,
            [FromServices] BudgetService service,
            CancellationToken ct) =>
        {
            await service.DeleteAsync(id, ct);

            return TypedResults.NoContent();
        });

        return app;
    }
}