using MiddlewareExample;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<MyCustomMiddleware>();
var app = builder.Build();


// Example 3
// Using Class 
//app.UseMiddleware<MyCustomMiddleware>();



// Example 4
// Using Custom Middle ware Extension 
//app.UseMyCustomMiddlewareExtionService();

// Example 5 
//Custom Conventional Middleware Class
//app.UseInBuiltMiddlewareClass();

// Exmaple 5
// Use When Middle ware Exmaple

app.UseWhen(
    context => context.Request.Query.ContainsKey("username"),
    app =>
    {
        app.Use(async (context, next) =>
        {
            await context.Response.WriteAsync("Hello Calling from UseWhen Middle Wareware \n");
            await next();

        });
    }
);



// Example 1
// Single Middleware Using Run
//app.Run(async (HttpContext context) =>
//{
//    await context.Response.WriteAsync("Middle Ware Example Using Run Query");
//});


// Example 2
// Using Middle ware Chain USE
// Starting Middleware Chain
app.Use(async (HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("Middleware Chain 1 \n");
    await next(context);
});

app.Use(async (HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("Middleware Chain 2 \n");
    await next(context);
});

app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("Middleware Chain 3 \n");
    await next(context);
});

app.Run(async (HttpContext context) =>
{
    await context.Response.WriteAsync("Middleare Chain 4 \n");
   
});
// end Middleware chain







app.Run();
