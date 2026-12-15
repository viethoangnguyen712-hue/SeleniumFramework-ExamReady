param(
    [string]$TrxPath = '',
    [string]$OutputPath = ''
)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot

if ([string]::IsNullOrWhiteSpace($TrxPath)) {
    $latest = Get-ChildItem -Path (Join-Path $projectRoot 'TestResults') -Filter '*.trx' -File -Recurse -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if (-not $latest) { throw 'Không tìm thấy file .trx trong TestResults. Hãy chạy dotnet test với logger trx trước.' }
    $TrxPath = $latest.FullName
}
elseif (-not [System.IO.Path]::IsPathRooted($TrxPath)) {
    $TrxPath = Join-Path $projectRoot $TrxPath
}

if (-not (Test-Path -LiteralPath $TrxPath)) { throw "Không tìm thấy TRX: $TrxPath" }
if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    $OutputPath = Join-Path (Split-Path -Parent $TrxPath) 'test-report.html'
}
elseif (-not [System.IO.Path]::IsPathRooted($OutputPath)) {
    $OutputPath = Join-Path $projectRoot $OutputPath
}

[xml]$trx = Get-Content -LiteralPath $TrxPath -Raw
$counters = $trx.SelectSingleNode("//*[local-name()='Counters']")
$total = 0; $passed = 0; $failed = 0; $notExecuted = 0
if ($counters) {
    $total = [int]$counters.GetAttribute('total')
    $passed = [int]$counters.GetAttribute('passed')
    $failed = [int]$counters.GetAttribute('failed')
    $notExecuted = [int]$counters.GetAttribute('notExecuted')
}

$rows = @()
foreach ($result in $trx.SelectNodes("//*[local-name()='UnitTestResult']")) {
    $errorNode = $result.SelectSingleNode("./*[local-name()='Output']/*[local-name()='ErrorInfo']/*[local-name()='Message']")
    $rows += [pscustomobject]@{
        Test = $result.GetAttribute('testName')
        Outcome = $result.GetAttribute('outcome')
        Duration = $result.GetAttribute('duration')
        Error = if ($errorNode) { $errorNode.InnerText } else { '' }
    }
}

$rowsHtml = if ($rows.Count -gt 0) { $rows | ConvertTo-Html -Fragment } else { '<p>TRX không chứa danh sách UnitTestResult.</p>' }
$generated = (Get-Date).ToString('yyyy-MM-dd HH:mm:ss')
$status = if ($failed -eq 0 -and $total -gt 0) { 'PASS' } else { 'CHECK' }
$html = @"
<!doctype html><html lang="vi"><head><meta charset="utf-8"><title>NUnit Test Report</title>
<style>body{font-family:Segoe UI,Arial,sans-serif;margin:30px;color:#202124}h1{font-size:25px}.cards{display:flex;gap:12px;flex-wrap:wrap}.card{border:1px solid #d7dce2;border-radius:8px;padding:12px 18px;min-width:100px}.value{font-size:25px;font-weight:700}table{border-collapse:collapse;width:100%;margin-top:20px}th,td{padding:8px;border:1px solid #d7dce2;text-align:left;vertical-align:top}th{background:#edf2f7}tr:nth-child(even){background:#fafbfc}.pass{color:#16803c}.fail{color:#b42318}</style></head><body>
<h1>NUnit + Selenium Test Report</h1><p>Generated: $generated<br>Source: $([System.Net.WebUtility]::HtmlEncode($TrxPath))</p>
<div class="cards"><div class="card">Total<div class="value">$total</div></div><div class="card">Passed<div class="value pass">$passed</div></div><div class="card">Failed<div class="value fail">$failed</div></div><div class="card">Not executed<div class="value">$notExecuted</div></div><div class="card">Status<div class="value">$status</div></div></div>
$rowsHtml
</body></html>
"@

$parent = Split-Path -Parent $OutputPath
New-Item -ItemType Directory -Force -Path $parent | Out-Null
Set-Content -LiteralPath $OutputPath -Value $html -Encoding UTF8
Write-Host "HTML report saved: $OutputPath" -ForegroundColor Green
