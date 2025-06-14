using PaymentsService.UseCases;

namespace PaymentsService.Web;

public static class Endpoints
{
    public static WebApplication MapEndpoints(this WebApplication app)
    {
        app.MapPost("/api/create-account", async (int id, IAccountsService accountsService) =>
        {
            try
            {
                await accountsService.CreateAccountAsync(id);
                return Results.Created();
            }
            catch (ArgumentException e)
            {
                return Results.Conflict(e.Message);
            }
            catch (Exception e)
            {
                return Results.Problem(e.Message);
            }
        })
        .WithName("CreateAccount")
        .WithOpenApi()
        .Produces(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status500InternalServerError);


        app.MapPost("/api/replenish-account", async (int id, uint amount, IAccountsService accountsService) =>
        {
            try
            {
                var success = await accountsService.ReplenishAccountAsync(id, amount);

                return success
                ? Results.Ok(new
                {
                    message = "Balance updated successfully."
                })
                : Results.Conflict("Account was modified concurrently. Please retry.");
            }
            catch (ArgumentOutOfRangeException e)
            {
                return Results.BadRequest(e.Message);
            }
            catch (ArgumentException e)
            {
                return Results.NotFound(e.Message);
            }
            catch (Exception e)
            {
                return Results.Problem(e.Message);
            }
        })
        .WithName("ReplenishAccount")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status500InternalServerError);


        app.MapGet("/api/account-balance/{id:int}", async (int id, IAccountsService accountsService) =>
        {
            try
            {
                var result = await accountsService.GetBalanceAsync(id);
                return Results.Ok(result);
            }
            catch (KeyNotFoundException e)
            {
                return Results.NotFound(e.Message);
            }
            catch (Exception e)
            {
                return Results.Problem(e.Message);
            }
        })
        .WithName("GetBalance")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError);


        app.MapGet("/api/accounts",
            async (IAccountsService accountsService) => Results.Ok(await accountsService.GetAccountsAsync()))
        .WithName("GetAccounts")
        .WithOpenApi()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);


        return app;
    }
}