using System.Globalization;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;

namespace Fooda.Host.Lambda.Extensions;

/// <summary>
/// Serilog, configured in code (ADR-0018). In AWS: one compact JSON object per line on stdout, which
/// CloudWatch Logs stores and Logs Insights can query. Locally: human-readable console output.
/// </summary>
internal static class LoggingExtensions
{
    extension(WebApplicationBuilder builder)
    {
        public void AddFoodaSerilog()
        {
            var environment = builder.Environment;
            builder.Services.AddSerilog(logger =>
            {
                logger
                    .MinimumLevel.Information()
                    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
                    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
                    .Enrich.FromLogContext()
                    .Enrich.WithProperty("environment", environment.EnvironmentName);

                if (environment.IsDevelopment())
                {
                    logger.WriteTo.Console(formatProvider: CultureInfo.InvariantCulture);
                }
                else
                {
                    logger.WriteTo.Console(new RenderedCompactJsonFormatter());
                }
            });
        }
    }
}