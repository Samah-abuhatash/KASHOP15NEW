using KaSHop.BLL;
using KaSHop.BLL.Extensions;
using KaSHop.BLL.Settings;
using KaSHop.pl.Extensions;
using KaSHop.pl.Extensions1;
using KaSHop.pl.Handlers;
using KaSHop.pl.Utils;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using Serilog;

namespace KaSHop.pl
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ==========================================
            // 1. Configure Serilog
            // ==========================================

            builder.Host.UseSerilog((context, configuration) =>
            {
                configuration.ReadFrom.Configuration(
                    context.Configuration);
            });

            // ==========================================
            // 2. Register Services
            // ==========================================

            // Controllers and OpenAPI
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            // Data Access Layer (DAL)
            builder.Services.AddDataAccessLayer(
                builder.Configuration);

            // Business Logic Layer (BLL)
            builder.Services.AddBusinessLogicLayer();

            // Authentication and Authorization
            builder.Services.AddAuthenticationConfig(
                builder.Configuration);

            // Localization
            builder.Services.AddLocalizationConfig();

            // Global Exception Handling
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();

            // ==========================================
            // 3. Build Application
            // ==========================================

            var app = builder.Build();

            // Mapster Configuration
            MapsterConfig.RegisterMappings();

            // ==========================================
            // 4. Configure Middleware Pipeline
            // ==========================================

            // Serilog Request Logging
            app.UseSerilogRequestLogging();

            // Global Exception Handler
            app.UseExceptionHandler();

            // OpenAPI
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            // Custom Middleware
            app.Use(async (context, next) =>
            {
                Console.WriteLine("processing request");

                await next();

                Console.WriteLine("processing response");
            });

            // HTTPS Redirection
            app.UseHttpsRedirection();

            // Request Localization
            app.UseRequestLocalization(
                app.Services
                    .GetRequiredService<IOptions<RequestLocalizationOptions>>()
                    .Value
            );

            // Static Files
            app.UseStaticFiles();

            // Authentication
            app.UseAuthentication();

            // Authorization
            app.UseAuthorization();

            // ==========================================
            // 5. Map Endpoints
            // ==========================================

            app.MapControllers();

            // ==========================================
            // 6. Database Seeding
            // ==========================================

            await app.SeedDataAsync();

            // ==========================================
            // 7. Run Application
            // ==========================================

            app.Run();
        }
    }
}