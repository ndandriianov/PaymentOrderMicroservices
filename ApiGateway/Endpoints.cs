using System.Text.Json;
using Common;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway;

public static class Endpoints
{
    public static WebApplication MapPaymentEndpoints(this WebApplication app)
    {
        app.MapPost("/api/create-account", async (int id, HttpContext context, IHttpClientFactory httpClientFactory) =>
        {
            var client = httpClientFactory.CreateClient("PaymentsService");
            var response = await client.PostAsync($"/api/create-account?id={id}", null);
            return await ToResult(response);
        })
        .WithName("CreateAccount")
        .WithTags("Payments")
        .WithOpenApi()
        .Produces(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status500InternalServerError);

        
        app.MapPost("/api/replenish-account", async (int id, uint amount, HttpContext context, IHttpClientFactory httpClientFactory) =>
        {
            var client = httpClientFactory.CreateClient("PaymentsService");
            var response = await client.PostAsync($"/api/replenish-account?id={id}&amount={amount}", null);
            return await ToResult(response);
        })
        .WithName("ReplenishAccount")
        .WithTags("Payments")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status500InternalServerError);

        
        app.MapGet("/api/account-balance/{id:int}", async (int id, IHttpClientFactory httpClientFactory) =>
        {
            var client = httpClientFactory.CreateClient("PaymentsService");
            var response = await client.GetAsync($"/api/account-balance/{id}");
            return await ToResult(response);
        })
        .WithName("GetBalance")
        .WithTags("Payments")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError);

        
        app.MapGet("/api/accounts", async (IHttpClientFactory httpClientFactory) =>
        {
            var client = httpClientFactory.CreateClient("PaymentsService");
            var response = await client.GetAsync("/api/accounts");
            return await ToResult(response);
        })
        .WithName("GetAccounts")
        .WithTags("Payments")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);

        return app;
    }
    
    
    public static WebApplication MapOrdersEndpoints(this WebApplication app)
    {
        app.MapPost("/api/create-order", async (CreateOrderBody body, IHttpClientFactory clientFactory) =>
        {
            var content = new StringContent(JsonSerializer.Serialize(body), System.Text.Encoding.UTF8, "application/json");

            var client = clientFactory.CreateClient("OrdersService");
            var response = await client.PostAsync("api/create-order", content);
            return await ToResult(response);
        })
        .WithName("CreateOrder")
        .WithTags("Orders")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);
        
        
        app.MapGet("/api/orders", async (IHttpClientFactory clientFactory) =>
        {
            var client = clientFactory.CreateClient("OrdersService");
            var response = await client.GetAsync("api/orders");
            return await ToResult(response);
        })
        .WithName("GetOrders")
        .WithTags("Orders")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);
        
        
        app.MapGet("/api/orders/{id:guid}", async ([FromRoute] Guid id, IHttpClientFactory clientFactory) =>
        {
            var client = clientFactory.CreateClient("OrdersService");
            var response = await client.GetAsync($"api/orders/{id}");
            return await ToResult(response);
        })
        .WithName("GetOrder")
        .WithTags("Orders")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError);
        
        
        app.MapGet("/api/orders/statuses", async (IHttpClientFactory clientFactory) =>
        {
            var client = clientFactory.CreateClient("OrdersService");
            var response = await client.GetAsync("api/orders/statuses");
            return await ToResult(response);
        })
        .WithName("GetOrdersStatuses")
        .WithTags("Orders")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);
        
        
        app.MapGet("/api/orders/statuses/{id:guid}", async ([FromRoute] Guid id, IHttpClientFactory clientFactory) =>
        {
            var client = clientFactory.CreateClient("OrdersService");
            var response = await client.GetAsync($"api/orders/statuses{id}");
            return await ToResult(response);
        })
        .WithName("GetOrdersStatus")
        .WithTags("Orders")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError);

        return app;
    }
    

    private async static Task<IResult> ToResult(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/json";
        return Results.Content(content, contentType, System.Text.Encoding.UTF8, (int)response.StatusCode);
    }

}