
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace MoveLens.Api.Telemetry;

public static class ProcessMetrics
{
    public const string MeterName = "MoveLens.ProcessMetrics";

    private static readonly object Sync = new();

    private static readonly Process CurrentProcess =
        Process.GetCurrentProcess();

    private static readonly Meter Meter =
        new(MeterName, "1.0.0");

    private static long _lastTimestamp;
    private static TimeSpan _lastCpuTime;
    private static double _lastCpuPercent;

    private static readonly ObservableGauge<double> CpuGauge =
        Meter.CreateObservableGauge(
            "movelens.process.cpu.utilization",
            ObserveCpuUtilization,
            unit: "%",
            description: "CPU utilization of the MoveLens API process.");

    private static readonly ObservableGauge<double> MemoryGauge =
        Meter.CreateObservableGauge(
            "movelens.process.memory.working_set",
            ObserveMemoryUsage,
            unit: "MiB",
            description: "Physical memory working set of the MoveLens API process.");

    static ProcessMetrics()
    {
        _lastTimestamp = Stopwatch.GetTimestamp();
        _lastCpuTime = CurrentProcess.TotalProcessorTime;
    }

    public static void Initialize()
    {
        // Forces initialization of the metrics.
        _ = CpuGauge;
        _ = MemoryGauge;
    }

    private static double ObserveCpuUtilization()
    {
        lock (Sync)
        {
            CurrentProcess.Refresh();

            var currentTimestamp = Stopwatch.GetTimestamp();
            var currentCpuTime = CurrentProcess.TotalProcessorTime;

            var elapsedSeconds =
                (currentTimestamp - _lastTimestamp) /
                (double)Stopwatch.Frequency;

            var cpuSeconds =
                (currentCpuTime - _lastCpuTime).TotalSeconds;

            _lastTimestamp = currentTimestamp;
            _lastCpuTime = currentCpuTime;

            if (elapsedSeconds <= 0)
                return _lastCpuPercent;

            var processorCount = Math.Max(
                Environment.ProcessorCount, 1);

            _lastCpuPercent = Math.Clamp(
                (cpuSeconds / elapsedSeconds / processorCount) * 100,
                0,
                100);

            return _lastCpuPercent;
        }
    }

    private static double ObserveMemoryUsage()
    {
        lock (Sync)
        {
            CurrentProcess.Refresh();

            return CurrentProcess.WorkingSet64 /
                   (1024d * 1024d);
        }
    }
}
