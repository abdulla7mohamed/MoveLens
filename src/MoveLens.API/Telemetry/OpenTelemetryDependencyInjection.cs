
using MoveLens.Api.Telemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace MoveLens.API.Telemetry;

public static class OpenTelemetryDependencyInjection
{
    public static IServiceCollection AddOpenTelemetryServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        // Initialize custom process metrics.
        ProcessMetrics.Initialize();

        services.AddOpenTelemetry()
            .ConfigureResource(resource =>
                resource.AddService("MoveLens.API"))

            // Distributed Tracing
            .WithTracing(tracing =>
            {
                tracing
                    .AddSource("MoveLens.Application")
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddSqlClientInstrumentation(options =>
                    {
                        options.RecordException = true;
                    })
                    .AddOtlpExporter(options =>
                    {
                        var endpoint = new Uri(
                            configuration["OpenTelemetry:OtlpEndpoint"]
                            ?? "http://localhost:4317");

                        options.Protocol =
                            OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
                    });
            })

            // Application Process Metrics
            .WithMetrics(metrics =>
            {
                metrics
                    .AddMeter(ProcessMetrics.MeterName)
                    .AddOtlpExporter((exporterOptions, readerOptions) =>
                    {
                        exporterOptions.Endpoint =
                            new Uri("http://localhost:4317");

                        exporterOptions.Protocol =
                            OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;

                        readerOptions
                            .PeriodicExportingMetricReaderOptions
                            .ExportIntervalMilliseconds = 2000;
                    });
            });

        return services;
    }
}
