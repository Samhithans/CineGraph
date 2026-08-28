using Neo4j.Driver;
using System.Net;
using System.Text.Json;

namespace CineGraph.Middleware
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
                await _next(context);
            }
            catch (ServiceUnavailableException ex)
            {
                // Neo4j specific: Database is down, unreachable, or credentials are bad
                _logger.LogError(ex, "Neo4j database connection failure.");
                await HandleExceptionAsync(context, HttpStatusCode.ServiceUnavailable, "The database is currently unreachable. Please try again later.");
            }
            catch (Neo4jException ex)
            {
                // Catch-all for other Neo4j driver exceptions (e.g., transient routing errors, query timeouts)
                _logger.LogError(ex, "Neo4j driver operation failed.");
                await HandleExceptionAsync(context, HttpStatusCode.ServiceUnavailable, "A database operation failed.");
            }
            catch (Exception ex)
            {
                // General catch-all for API bugs
                _logger.LogError(ex, "An unhandled exception occurred.");
                await HandleExceptionAsync(context, HttpStatusCode.InternalServerError, "An unexpected internal server error occurred.");
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, HttpStatusCode statusCode, string message)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var errorResponse = new
            {
                status = (int)statusCode,
                error = statusCode.ToString(),
                message = message
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
        }
    }
}