namespace MiddlewareExample
{
    public class MyCustomMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            await context.Response.WriteAsync("Calling From MyCustomMiddleware Class - Start \n");
            await next(context);
            await context.Response.WriteAsync("Calling From MyCustomMiddleware Class - End \n");
        }
    }

    public static class CustomMiddlewareExtension
    {
        public static IApplicationBuilder UseMyCustomMiddlewareExtionService(this IApplicationBuilder app)
        {
            return app.UseMiddleware<MyCustomMiddleware>();

        }

    }

}