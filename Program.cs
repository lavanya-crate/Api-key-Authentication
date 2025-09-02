
using Microsoft.OpenApi.Models;

namespace Api_Key_Auth
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                // API Key
                c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
                {
                    Description = "Enter your API Key (X-API-KEY: {key})",
                    In = ParameterLocation.Header,
                    Name = "X-API-KEY",
                    Type = SecuritySchemeType.ApiKey
                });

                // Client ID
                c.AddSecurityDefinition("ClientId", new OpenApiSecurityScheme
                {
                    Description = "Enter your Client ID (X-CLIENT-ID: {id})",
                    In = ParameterLocation.Header,
                    Name = "X-CLIENT-ID",
                    Type = SecuritySchemeType.ApiKey
                });

                // Request ID
                c.AddSecurityDefinition("RequestId", new OpenApiSecurityScheme
                {
                    Description = "Optional request ID for trace logging (X-REQUEST-ID: {uuid})",
                    In = ParameterLocation.Header,
                    Name = "X-REQUEST-ID",
                    Type = SecuritySchemeType.ApiKey
                });

                // Make them required for Swagger testing
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "ApiKey" } }, new string[] {} },
        { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "ClientId" } }, new string[] {} }
    });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Inline Middleware for API Key and Custom Headers
            app.Use(async (context, next) =>
            {
                var config = context.RequestServices.GetRequiredService<IConfiguration>();
                var validApiKey = config.GetValue<string>("Authentication:ApiKey");

                // Validate API Key
                if (!context.Request.Headers.TryGetValue("X-API-KEY", out var apiKey) || apiKey != validApiKey)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Unauthorized: Invalid API Key.");
                    return;
                }

                // Validate Client ID
                if (!context.Request.Headers.TryGetValue("X-CLIENT-ID", out var clientId) || string.IsNullOrEmpty(clientId))
                {
                    context.Response.StatusCode = 400;
                    await context.Response.WriteAsync("Bad Request: Missing X-CLIENT-ID.");
                    return;
                }

                // Optional Request ID
                if (!context.Request.Headers.TryGetValue("X-REQUEST-ID", out var requestId))
                {
                    requestId = Guid.NewGuid().ToString();
                    context.Response.Headers["X-REQUEST-ID"] = requestId;
                }

                Console.WriteLine($"Headers -> APIKEY={apiKey}, CLIENTID={clientId}, REQUESTID={requestId}");

                await next();
            });


            app.MapControllers();

            app.Run();
        }
    }
}
