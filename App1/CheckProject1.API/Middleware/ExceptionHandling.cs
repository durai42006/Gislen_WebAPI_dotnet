using Microsoft.AspNetCore.Mvc;

namespace CheckProject1.API.Middleware
{
    public class ExceptionHandling
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandling> _logger;
        public ExceptionHandling(RequestDelegate next, ILogger<ExceptionHandling> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex) 
            {
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";

                var problem = new ProblemDetails
                {
                    Status = 500,
                    Title ="Internal Server Error",
                    Detail = ex.Message
                };

                await context.Response.WriteAsJsonAsync(problem);
            }
        }
    }
}
