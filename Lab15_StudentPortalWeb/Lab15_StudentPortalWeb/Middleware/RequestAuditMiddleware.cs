namespace Lab15_StudentPortalWeb.Middleware
{
    public class RequestAuditMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestAuditMiddleware> _logger;

        public RequestAuditMiddleware(RequestDelegate next, ILogger<RequestAuditMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            _logger.LogInformation($"[START] {context.Request.Path}");

            if (context.Request.Path.Value != null &&
                context.Request.Path.Value.Contains("/audit-35"))
            {
                _logger.LogWarning($"[AUDIT] Youssef Khaled saw {context.Request.Path}");
            }

            await _next(context);

            _logger.LogInformation($"[END] {context.Request.Path}");
        }
    }
}
