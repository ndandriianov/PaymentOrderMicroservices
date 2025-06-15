using Common;
using Microsoft.AspNetCore.Mvc;
using OrdersService.UseCases;

namespace OrdersService.Web;

public static class Endpoints
{
    public static WebApplication MapEndpoints(this WebApplication app)
    {
        app.MapPost("/api/create-order", async ([FromBody] CreateOrderBody body, IOrdersService ordersService, CancellationToken cancellationToken) =>
        {
            var id = await ordersService.CreateOrderAsync(body.UserId, body.Amount, body.Description, cancellationToken);

            return Results.Ok(id);
        })
        .WithName("CreateOrder")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);


        app.MapGet("/api/orders", async (IOrdersService ordersService, CancellationToken cancellationToken)
        => Results.Ok((object?)await ordersService.GetOrdersAsync(cancellationToken))
        )
        .WithName("GetOrders")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);
        
        
        app.MapGet("/api/orders/{id:guid}", async ([FromRoute] Guid id, IOrdersService ordersService, CancellationToken cancellationToken) =>
        {
            var order = await ordersService.GetOrderAsync(id, cancellationToken);
            
            return order is null ? Results.NotFound() : Results.Ok(order);
        })
        .WithName("GetOrder")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError);
        
        
        app.MapGet("/api/orders/statuses", async (IOrdersService ordersService, CancellationToken cancellationToken) =>
        {
            var orders = await ordersService.GetOrdersAsync(cancellationToken);
            return Results.Ok(orders.Select(o => new
            {
                o.Id, Status = o.Status.ToString()
            }));
        })
        .WithName("GetOrdersStatuses")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);
        
        
        app.MapGet("/api/orders/statuses/{id:guid}", async ([FromRoute] Guid id, IOrdersService ordersService, CancellationToken cancellationToken) =>
        {
            var order = await ordersService.GetOrderAsync(id, cancellationToken);
            
            if (order is null) return Results.NotFound();
            
            var status = order.Status.ToString();
            return Results.Ok(status);
        })
        .WithName("GetOrdersStatus")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError);

        return app;
    }
}