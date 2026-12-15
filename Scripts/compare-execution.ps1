# ASCII-only script for Windows PowerShell 5.1 compatibility.
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$projectFile = Join-Path $projectRoot 'SeleniumFramework.csproj'
$resultsRoot = Join-Path $projectRoot 'TestResults\Benchmark'

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'dotnet was not found. Install the .NET 10 SDK and retry.'
}
if (-not (Test-Path -LiteralPath $projectFile)) {
    throw "Project file was not found: $projectFile"
}

Push-Location $projectRoot
$oldBrowser = $env:TEST_BROWSER
$oldHeadless = $env:TEST_HEADLESS
$oldArtifacts = $env:TEST_ARTIFACTS_DIR
$summary = @()

try {
    $env:TEST_BROWSER = 'Chrome'
    $env:TEST_HEADLESS = 'true'

    if (Test-Path -LiteralPath $resultsRoot) {
        Remove-Item -LiteralPath $resultsRoot -Recurse -Force
    }
    New-Item -ItemType Directory -Force -Path $resultsRoot | Out-Null

    Write-Host 'Restoring project...' -ForegroundColor Cyan
    dotnet restore $projectFile
    if ($LASTEXITCODE -ne 0) {
        throw 'dotnet restore failed.'
    }

    Write-Host 'Building Release configuration...' -ForegroundColor Cyan
    dotnet build $projectFile --configuration Release --no-restore
    if ($LASTEXITCODE -ne 0) {
        throw 'dotnet build failed.'
    }

    foreach ($mode in @('Sequential', 'Parallel')) {
        $runFolder = Join-Path $resultsRoot $mode
        $artifactFolder = Join-Path $runFolder 'FrameworkArtifacts'
        New-Item -ItemType Directory -Force -Path $runFolder, $artifactFolder | Out-Null
        $env:TEST_ARTIFACTS_DIR = $artifactFolder

        $settings = Join-Path $projectRoot "RunSettings\$mode.runsettings"
        if (-not (Test-Path -LiteralPath $settings)) {
            throw "Runsettings file was not found: $settings"
        }

        $trxPath = Join-Path $runFolder "$mode.trx"
        Write-Host "`n===== $mode run =====" -ForegroundColor Cyan

        $watch = [System.Diagnostics.Stopwatch]::StartNew()
        dotnet test $projectFile --configuration Release --no-build --settings $settings `
            --logger "trx;LogFileName=$mode.trx" --results-directory $runFolder
        $exitCode = $LASTEXITCODE
        $watch.Stop()

        if (-not (Test-Path -LiteralPath $trxPath)) {
            $found = Get-ChildItem -LiteralPath $runFolder -Filter '*.trx' -File -Recurse -ErrorAction SilentlyContinue |
                Sort-Object LastWriteTime -Descending |
                Select-Object -First 1
            if ($found) {
                $trxPath = $found.FullName
            }
        }

        $total = 0
        $passed = 0
        $failed = 0
        $skipped = 0
        if (Test-Path -LiteralPath $trxPath) {
            [xml]$trx = Get-Content -LiteralPath $trxPath -Raw
            $counters = $trx.SelectSingleNode("//*[local-name()='Counters']")
            if ($counters) {
                $total = [int]$counters.GetAttribute('total')
                $passed = [int]$counters.GetAttribute('passed')
                $failed = [int]$counters.GetAttribute('failed')
                $skipped = [int]$counters.GetAttribute('notExecuted')
            }
        }

        $status = if ($exitCode -eq 0 -and $failed -eq 0 -and $total -gt 0) { 'PASS' } else { 'FAIL' }
        $summary += [pscustomobject]@{
            Mode = $mode
            Status = $status
            Total = $total
            Passed = $passed
            Failed = $failed
            Skipped = $skipped
            DurationSeconds = [math]::Round($watch.Elapsed.TotalSeconds, 2)
            TRX = $trxPath
            FrameworkArtifacts = $artifactFolder
            MeasuredAt = (Get-Date).ToString('yyyy-MM-dd HH:mm:ss')
        }

        if ($status -ne 'PASS') {
            Write-Warning "$mode run did not pass. Review its TRX file and logs."
        }
    }

    $csvPath = Join-Path $resultsRoot 'execution-comparison.csv'
    $htmlPath = Join-Path $resultsRoot 'execution-comparison.html'
    $summary | Export-Csv -NoTypeInformation -Encoding UTF8 -Path $csvPath

    $table = $summary |
        Select-Object Mode, Status, Total, Passed, Failed, Skipped, DurationSeconds |
        ConvertTo-Html -Fragment

    $html = @"
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<title>Sequential vs Parallel Test Benchmark</title>
<style>
body{font-family:Segoe UI,Arial,sans-serif;margin:32px;color:#202124}
h1{font-size:24px}
p{color:#555}
table{border-collapse:collapse}
th,td{padding:9px 13px;border:1px solid #d7dce2;text-align:left}
th{background:#edf2f7}
</style>
</head>
<body>
<h1>Sequential vs Parallel Test Benchmark</h1>
<p>Measured on the local machine. Both modes use the same test suite, Chrome Headless, and project configuration.</p>
$table
<p>Do not assume parallel execution is always faster. CPU, memory, network, browser startup, and website load can affect the result.</p>
</body>
</html>
"@

    Set-Content -LiteralPath $htmlPath -Value $html -Encoding UTF8

    Write-Host "`n===== BENCHMARK SUMMARY =====" -ForegroundColor Green
    $summary | Format-Table Mode, Status, Total, Passed, Failed, Skipped, DurationSeconds -AutoSize
    Write-Host "CSV : $csvPath"
    Write-Host "HTML: $htmlPath"

    if ($summary | Where-Object { $_.Status -ne 'PASS' }) {
        throw 'At least one execution mode did not pass. Do not report this benchmark as complete.'
    }
}
finally {
    if ($null -eq $oldBrowser) {
        Remove-Item Env:TEST_BROWSER -ErrorAction SilentlyContinue
    }
    else {
        $env:TEST_BROWSER = $oldBrowser
    }

    if ($null -eq $oldHeadless) {
        Remove-Item Env:TEST_HEADLESS -ErrorAction SilentlyContinue
    }
    else {
        $env:TEST_HEADLESS = $oldHeadless
    }

    if ($null -eq $oldArtifacts) {
        Remove-Item Env:TEST_ARTIFACTS_DIR -ErrorAction SilentlyContinue
    }
    else {
        $env:TEST_ARTIFACTS_DIR = $oldArtifacts
    }

    Pop-Location
}
