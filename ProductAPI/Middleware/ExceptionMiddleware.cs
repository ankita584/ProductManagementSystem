using System.Text.Json;
using ProductAPI.Domain.Exceptions;

namespace ProductAPI.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(
            RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (NotFoundException ex)
            {
                context.Response.StatusCode = 404;

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(
                    new
                    {
                        Success = false,
                        Message = ex.Message
                    }));
            }
            catch (Exception)
            {
                context.Response.StatusCode = 500;

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(
                    new
                    {
                        Success = false,
                        Message =
                        "Internal Server Error"
                    }));
            }
        }
    }
}
