using ApplicationCore.Exceptions;
using System.Net;

namespace WebAPI.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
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
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            _logger.LogError(exception, "An exception occurred: {Message}", exception.Message);

            var response = new ErrorResponse
            {
                Status = (int)HttpStatusCode.InternalServerError,
                Title = "Server error",
                Detail = exception.Message
            };

            switch (exception)
            {
                case AppException appException:
                    response.Status = (int)appException.StatusCode;
                    response.Title = appException.GetType().Name.Replace("Exception", " error");
                    break;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = response.Status;
            await context.Response.WriteAsJsonAsync(response);
        }
    }

    public class ErrorResponse
    {
        public int Status { get; set; }
        public string Title { get; set; }
        public string Detail { get; set; }
        public IDictionary<string, string[]> Errors { get; set; }
    }
}
