using PaymentsService.Infrastructure;
using PaymentsService.UseCases;
using PaymentsService.Web;

Console.WriteLine("Starting web host");

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddInfrastructure();
builder.Services.AddUseCases();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapEndpoints();

Console.WriteLine("Web host");

app.Run();