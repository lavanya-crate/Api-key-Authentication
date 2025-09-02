namespace API_Key_auth.ApikeyMiddleware
{
    public class Apikeymiddleware
    {
        private readonly RequestDelegate _next;
        private const string APIKEY_HEADER = "API";
        private readonly IConfiguration _config;

        public Apikeymiddleware(RequestDelegate next, IConfiguration config)
        {
            _next = next;
            _config = config;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Headers.TryGetValue(APIKEY_HEADER, out var extractedApiKey))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("API Key was not provided.");
                return;
            }

            var apiKey = _config.GetValue<string>("Authentication:ApiKey");
            if (!apiKey.Equals(extractedApiKey))
            {
                context.Response.StatusCode = 403;
                await context.Response.WriteAsync("Unauthorized client.");
                return;
            }

            await _next(context);
        }


    }
}
