
$ErrorActionPreference = 'Stop'

# ============================================================
# 1. CONFIGURATION
# ============================================================

$ApiPort = 44319

$TestFile = 'test.js'

$SummaryFile = Join-Path $PSScriptRoot 'k6-summary.json'

$ReportFile = Join-Path $PSScriptRoot 'load-test-report.txt'

$Stages = @(
    [pscustomobject]@{
        Key = '10'
        Label = '10 Virtual Users'
        VUs = 10
        StartSec = 20
        EndSec = 80
        StableSeconds = 60
    },
    [pscustomobject]@{
        Key = '50'
        Label = '50 Virtual Users'
        VUs = 50
        StartSec = 100
        EndSec = 160
        StableSeconds = 60
    }
)

# ============================================================
# 2. VALIDATE ENVIRONMENT
# ============================================================

if (-not (Test-Path (Join-Path $PSScriptRoot $TestFile))) {
    throw "Cannot find $TestFile."
}

$listener = Get-NetTCPConnection `
    -LocalPort $ApiPort `
    -State Listen `
    -ErrorAction SilentlyContinue |
    Select-Object -First 1

if ($null -eq $listener) {
    throw "MoveLens API is not listening on port $ApiPort."
}

$ApiProcessId = [int]$listener.OwningProcess

$null = Get-Process -Id $ApiProcessId -ErrorAction Stop

$ProcessorCount = [Environment]::ProcessorCount

$k6Command = Get-Command k6 -ErrorAction Stop
$k6Path = $k6Command.Source

if ([string]::IsNullOrWhiteSpace($k6Path)) {
    $k6Path = $k6Command.Path
}

if (Test-Path $SummaryFile) {
    Remove-Item $SummaryFile -Force
}

# ============================================================
# 3. PREPARE RESOURCE SAMPLING
# ============================================================

$samples = [System.Collections.Generic.List[object]]::new()

$previousProcess = Get-Process -Id $ApiProcessId

$previousCpuSeconds =
    $previousProcess.TotalProcessorTime.TotalSeconds

$previousTimestamp =
    [System.Diagnostics.Stopwatch]::GetTimestamp()

Write-Host ''
Write-Host '======================================================'
Write-Host '             MOVELENS LOAD TEST'
Write-Host '======================================================'
Write-Host "API Process ID      : $ApiProcessId"
Write-Host "API Port            : $ApiPort"
Write-Host "Logical Processors  : $ProcessorCount"
Write-Host 'CPU/RAM Sampling    : Every 1 second'
Write-Host ''

# ============================================================
# 4. START K6
# ============================================================

$k6Process = Start-Process `
    -FilePath $k6Path `
    -ArgumentList @('run', $TestFile) `
    -WorkingDirectory $PSScriptRoot `
    -NoNewWindow `
    -PassThru

$runClock = [System.Diagnostics.Stopwatch]::StartNew()

Write-Host 'Monitoring MoveLens API resources...'
Write-Host ''

# ============================================================
# 5. MONITOR API CPU AND RAM
# ============================================================

while ($true) {

    $k6Process.Refresh()

    if ($k6Process.HasExited) {
        break
    }

    Start-Sleep -Seconds 1

    $currentProcess = Get-Process `
        -Id $ApiProcessId `
        -ErrorAction SilentlyContinue

    if ($null -eq $currentProcess) {
        continue
    }

    $currentTimestamp =
        [System.Diagnostics.Stopwatch]::GetTimestamp()

    $elapsedCpuSeconds = (
        $currentTimestamp - $previousTimestamp
    ) / [System.Diagnostics.Stopwatch]::Frequency

    if ($elapsedCpuSeconds -le 0) {
        continue
    }

    $currentCpuSeconds =
        $currentProcess.TotalProcessorTime.TotalSeconds

    $cpuDeltaSeconds =
        $currentCpuSeconds - $previousCpuSeconds

    $cpuPercent = (
        $cpuDeltaSeconds /
        $elapsedCpuSeconds /
        $ProcessorCount
    ) * 100

    $cpuPercent = [Math]::Max(
        0,
        [Math]::Min(100, $cpuPercent)
    )

    $memoryMiB =
        $currentProcess.WorkingSet64 / 1MB

    $elapsedTestSeconds =
        $runClock.Elapsed.TotalSeconds

    $stage = $Stages |
        Where-Object {
            $elapsedTestSeconds -ge $_.StartSec -and
            $elapsedTestSeconds -lt $_.EndSec
        } |
        Select-Object -First 1

    if ($null -ne $stage) {

        $samples.Add(
            [pscustomobject]@{
                StageKey = $stage.Key
                CpuPercent = $cpuPercent
                MemoryMiB = $memoryMiB
            }
        )
    }

    $previousCpuSeconds = $currentCpuSeconds
    $previousTimestamp = $currentTimestamp
}

$k6Process.WaitForExit()
$runClock.Stop()

if ($k6Process.ExitCode -ne 0) {
    throw "k6 failed with exit code $($k6Process.ExitCode)."
}

# ============================================================
# 6. READ K6 SUMMARY
# ============================================================

if (-not (Test-Path $SummaryFile)) {
    throw "Missing k6-summary.json."
}

$summary = Get-Content $SummaryFile -Raw |
    ConvertFrom-Json

# ============================================================
# 7. HELPER FUNCTIONS
# ============================================================

function Get-MetricValues {
    param([string]$Name)

    $property = $summary.metrics.PSObject.Properties[$Name]

    if ($null -eq $property) {
        return $null
    }

    return $property.Value.values
}

function Get-Stat {
    param(
        $Values,
        [string]$Name
    )

    if ($null -eq $Values) {
        return $null
    }

    $property = $Values.PSObject.Properties[$Name]

    if ($null -eq $property) {
        return $null
    }

    return [double]$property.Value
}

function Format-Duration {
    param($Milliseconds)

    if ($null -eq $Milliseconds) {
        return 'N/A'
    }

    $seconds = $Milliseconds / 1000.0

    return ('{0:N3} seconds ({1:N2} ms)' -f $seconds, $Milliseconds)
}

function Format-Number {
    param($Value, [string]$Suffix = '')

    if ($null -eq $Value) {
        return 'N/A'
    }

    return ('{0:N2}{1}' -f $Value, $Suffix)
}

# ============================================================
# 8. BUILD READABLE REPORT
# ============================================================

$report = [System.Collections.Generic.List[string]]::new()

$report.Add('')
$report.Add('======================================================')
$report.Add('             MOVELENS LOAD TEST REPORT')
$report.Add('======================================================')
$report.Add("API Process ID      : $ApiProcessId")
$report.Add("Logical Processors  : $ProcessorCount")
$report.Add("Test Duration       : $([Math]::Round($runClock.Elapsed.TotalSeconds, 2)) seconds")
$report.Add('')

foreach ($stage in $Stages) {

    $key = $stage.Key

    $stageSamples = @(
        $samples | Where-Object {
            $_.StageKey -eq $key
        }
    )

    $cpuAverage = $null
    $cpuPeak = $null
    $ramAverage = $null
    $ramPeak = $null

    if ($stageSamples.Count -gt 0) {

        $cpuStats = $stageSamples |
            Measure-Object -Property CpuPercent -Average -Maximum

        $ramStats = $stageSamples |
            Measure-Object -Property MemoryMiB -Average -Maximum

        $cpuAverage = $cpuStats.Average
        $cpuPeak = $cpuStats.Maximum

        $ramAverage = $ramStats.Average
        $ramPeak = $ramStats.Maximum
    }

    $requestsValues = Get-MetricValues "requests_${key}_vus"
    $failuresValues = Get-MetricValues "failures_${key}_vus"

    $startedValues = Get-MetricValues "journeys_started_${key}_vus"
    $completedValues = Get-MetricValues "journeys_completed_${key}_vus"

    $requestCount = Get-Stat $requestsValues 'count'
    $failureCount = Get-Stat $failuresValues 'count'

    $journeysStarted = Get-Stat $startedValues 'count'
    $journeysCompleted = Get-Stat $completedValues 'count'

    if ($null -eq $requestCount) { $requestCount = 0 }
    if ($null -eq $failureCount) { $failureCount = 0 }
    if ($null -eq $journeysStarted) { $journeysStarted = 0 }
    if ($null -eq $journeysCompleted) { $journeysCompleted = 0 }

    $rps = $requestCount / $stage.StableSeconds

    $failurePercent = if ($requestCount -gt 0) {
        ($failureCount / $requestCount) * 100
    }
    else {
        0
    }

    $report.Add('')
    $report.Add('======================================================')
    $report.Add("LOAD LEVEL: $($stage.Label)")
    $report.Add("Stable Measurement: $($stage.StableSeconds) seconds")
    $report.Add('======================================================')

    $report.Add('')
    $report.Add('RESOURCE USAGE')
    $report.Add('------------------------------------------------------')

    if ($stageSamples.Count -gt 0) {
        $report.Add("CPU Average       : $(Format-Number $cpuAverage '%')")
        $report.Add("CPU Peak          : $(Format-Number $cpuPeak '%')")
        $report.Add("RAM Average       : $(Format-Number $ramAverage ' MiB')")
        $report.Add("RAM Peak          : $(Format-Number $ramPeak ' MiB')")
        $report.Add("Resource Samples  : $($stageSamples.Count)")
    }
    else {
        $report.Add('No CPU/RAM samples recorded for this stage.')
    }

    $report.Add('')
    $report.Add('LOAD RESULTS')
    $report.Add('------------------------------------------------------')
    $report.Add("Virtual Users       : $($stage.VUs)")
    $report.Add("Journeys Started    : $journeysStarted")
    $report.Add("Journeys Completed  : $journeysCompleted")
    $report.Add("Total HTTP Requests : $requestCount")
    $report.Add("Requests Per Second : $(Format-Number $rps)")
    $report.Add("Failed Requests     : $failureCount")
    $report.Add("HTTP Failure Rate   : $(Format-Number $failurePercent '%')")

    $report.Add('')
    $report.Add('ENDPOINT RESPONSE TIMES')
    $report.Add('------------------------------------------------------')

    $endpoints = @(
        @{
            Name = 'LOGIN - POST /api/auth/login'
            Metric = "login_${key}_vus_ms"
        },
        @{
            Name = 'HOME - GET /api/home'
            Metric = "home_${key}_vus_ms"
        },
        @{
            Name = 'ENTERTAINMENT - GET /api/entertainment/places/by-mood'
            Metric = "entertainment_${key}_vus_ms"
        }
    )

    foreach ($endpoint in $endpoints) {

        $values = Get-MetricValues $endpoint.Metric

        $count = Get-Stat $values 'count'
        $average = Get-Stat $values 'avg'
        $minimum = Get-Stat $values 'min'
        $median = Get-Stat $values 'med'
        $p90 = Get-Stat $values 'p(90)'
        $p95 = Get-Stat $values 'p(95)'
        $p99 = Get-Stat $values 'p(99)'
        $maximum = Get-Stat $values 'max'

        $report.Add('')
        $report.Add($endpoint.Name)
        $report.Add("  Requests : $count")
        $report.Add("  Average  : $(Format-Duration $average)")
        $report.Add("  Minimum  : $(Format-Duration $minimum)")
        $report.Add("  Median   : $(Format-Duration $median)")
        $report.Add("  P90      : $(Format-Duration $p90)")
        $report.Add("  P95      : $(Format-Duration $p95)")
        $report.Add("  P99      : $(Format-Duration $p99)")
        $report.Add("  Maximum  : $(Format-Duration $maximum)")
    }

    $report.Add('')
}

$report.Add('======================================================')
$report.Add('END OF MOVELENS LOAD TEST REPORT')
$report.Add('======================================================')

# ============================================================
# 9. DISPLAY AND SAVE REPORT
# ============================================================

foreach ($line in $report) {
    Write-Host $line
}

$report |
    Set-Content -Path $ReportFile -Encoding utf8

Write-Host ''
Write-Host "Report saved to: $ReportFile"
Write-Host "Raw k6 summary saved to: $SummaryFile"
