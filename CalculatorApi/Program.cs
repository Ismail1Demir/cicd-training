using CalculatorApi;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => new Calculator().Add(2, 3));

app.Run();