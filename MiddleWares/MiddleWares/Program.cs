var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//app.MapGet("/", () => "Hello World!");
//app.Run(async (context) =>
//{
//    await context.Response.WriteAsync("Middlewares in ASP.NET");
//});
app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("ASP.NET Lectures");
    await next(context);
});

app.Run(async (context) =>
{
    await context.Response.WriteAsync("\nMiddlewares in ASP.NET");
});
app.Run();
