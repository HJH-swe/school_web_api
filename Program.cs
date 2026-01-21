var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 3 endpoints
app.MapGet("/", () => "Hello World!");

app.MapGet("/add", (int a, int b) => AddNumbers(a, b));

app.MapGet("/subtract", (int a, int b) => SubtractNumbers(a, b));

app.Run();


string AddNumbers(int a, int b)
{
    return $"The sum of {a} and {b} is: {a + b}";
}

string SubtractNumbers(int a, int b)
{
    return $"The difference of {a} and {b} is: {a - b}";
}