namespace ShippingRatePortal.Application.Middleware
{
    public class OutgoingRequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<OutgoingRequestLoggingMiddleware> _logger;

        public OutgoingRequestLoggingMiddleware(RequestDelegate next, ILogger<OutgoingRequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            // Buffer the request stream
            var requestBodyStream = context.Request.Body;
            var bufferedStream = new MemoryStream();
            await context.Request.Body.CopyToAsync(bufferedStream);
            bufferedStream.Seek(0, SeekOrigin.Begin);
            context.Request.Body = bufferedStream;

            // Log the request
            string requestBody = await new StreamReader(bufferedStream).ReadToEndAsync();
            _logger.LogInformation($"Outgoing request: {context.Request.Method} {context.Request.Path} {context.Request.QueryString} Body: {requestBody}");

            // Continue processing the request
            await _next(context);

            // Restore the request body for downstream components
            bufferedStream.Seek(0, SeekOrigin.Begin);
            await bufferedStream.CopyToAsync(requestBodyStream);
            context.Request.Body = requestBodyStream;
        }
    }

}