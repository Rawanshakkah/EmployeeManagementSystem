using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // مرر الطلب للخطوة اللي بعدها (لحد ما يوصل للـ Controller)
                await _next(context);
            }
            catch (Exception ex)
            {
                // سجل تفاصيل الخطأ عندنا
                _logger.LogError(ex, "Unhandled error at {Path}", context.Request.Path);

                // ورجع للمستخدم رسالة عامة بدون تفاصيل
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Something went wrong. Please try again later."
                });
            }
        }
    }
}