namespace ShippingRatePortal.Application.Middleware
{
    public class TokenMiddleware
    {
        private readonly RequestDelegate _next;

        public TokenMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.User.Identity != null && context.User.Identity.IsAuthenticated)
            {
                var code = context.User.Claims
                    .FirstOrDefault(c => c.Type == "vendorId")?.Value;

                if (!string.IsNullOrEmpty(code))
                {
                    context.Items["vendorId"] = code;
                }
                else
                {
                    context.Items["vendorId"] = null;
                }
            }

            await _next(context);
        }
    }
}