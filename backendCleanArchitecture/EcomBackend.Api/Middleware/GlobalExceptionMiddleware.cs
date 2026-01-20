using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace EcomBackend.Api.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                if (ex is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627))
                {
                    await HandleSqlConflictAsync(context, sqlEx);
                    return;
                }

                // Re-throw for other handlers / developer page to process
                throw;
            }
        }

        private async Task HandleSqlConflictAsync(HttpContext context, SqlException sqlEx)
        {
            // Example message:
            // "Cannot insert duplicate key row in object 'Catalog.ProductTypes' with unique index 'IX_ProductTypes_Code'. The duplicate key value is (sa)."
            var msg = sqlEx.Message ?? string.Empty;

            string field = null;
            string dupValue = null;

            try
            {
                // extract index name between single quotes
                var idxStart = msg.IndexOf("with unique index '");
                if (idxStart >= 0)
                {
                    idxStart += "with unique index '".Length;
                    var idxEnd = msg.IndexOf("'", idxStart);
                    if (idxEnd > idxStart)
                    {
                        var indexName = msg.Substring(idxStart, idxEnd - idxStart);
                        // Heuristic: take last token after '_' as field name
                        var parts = indexName.Split('_');
                        if (parts.Length > 0)
                        {
                            field = parts[parts.Length - 1];
                            // normalize common suffixes like Id
                            field = field.Equals("Id", StringComparison.OrdinalIgnoreCase) ? parts[parts.Length - 2] : field;
                            field = field?.ToLowerInvariant();
                        }
                    }
                }

                // extract duplicate key value inside parentheses
                var valStart = msg.IndexOf("The duplicate key value is (");
                if (valStart >= 0)
                {
                    valStart += "The duplicate key value is (".Length;
                    var valEnd = msg.IndexOf(")", valStart);
                    if (valEnd > valStart)
                    {
                        dupValue = msg.Substring(valStart, valEnd - valStart);
                    }
                }
            }
            catch
            {
                // ignore parsing errors
            }

            string userMessage;
            if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(dupValue))
            {
                userMessage = $"Resource conflict: duplicate value for '{field}' ('{dupValue}').";
            }
            else if (!string.IsNullOrEmpty(field))
            {
                userMessage = $"Resource conflict: duplicate value for '{field}'.";
            }
            else
            {
                userMessage = "Resource conflict: unique constraint violation.";
            }

            context.Response.StatusCode = StatusCodes.Status409Conflict;
            context.Response.ContentType = "application/json";
            var payload = JsonSerializer.Serialize(new { message = userMessage });
            await context.Response.WriteAsync(payload);
        }
    }
}
