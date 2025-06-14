using Microsoft.AspNetCore.Mvc;
using OrdersService.UseCases;

namespace OrdersService.Web;

public static class Endpoints
{
    public static WebApplication MapEndpoints(this WebApplication app)
    {
        app.MapPost("/api/create-order", async ([FromQuery] int userId, [FromQuery] uint amount,
            [FromQuery] string? description, IOrdersService ordersService, CancellationToken cancellationToken) =>
        {
            await ordersService.CreateOrderAsync(userId, amount, description, cancellationToken);

            return Results.Ok();
        })
        .WithName("CreateOrder")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);


        app.MapPost("/api/orders", async (IOrdersService ordersService, CancellationToken cancellationToken)
        => Results.Ok((object?)await ordersService.GetOrdersAsync(cancellationToken))
        )
        .WithName("GetOrders")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);

        return app;
    }
}