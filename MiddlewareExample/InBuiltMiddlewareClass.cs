using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace MiddlewareExample
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class InBuiltMiddlewareClass
    {
        private readonly RequestDelegate _next;

        public InBuiltMiddlewareClass(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {

            if (httpContext.Request.Query.ContainsKey("first") && httpContext.Request.Query.ContainsKey("last"))
            {
                var fullname = "Full Name : " + httpContext.Request.Query["first"] + " " + httpContext.Request.Query["last"] + "\n";
                await httpContext.Response.WriteAsync(fullname);
                await _next(httpContext);
            }
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class InBuiltMiddlewareClassExtensions
    {
        public static IApplicationBuilder UseInBuiltMiddlewareClass(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<InBuiltMiddlewareClass>();
        }
    }
}
