param(
    [ValidateSet('Chrome','Edge','Firefox')][string]$Browser = 'Chrome',
    [switch]$Headless,
    [string]$Filter = ''
)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
Push-Location $projectRoot
try {
    $env:TEST_BROWSER = $Browser
    if ($Headless) { $env:TEST_HEADLESS = 'true' } else { $env:TEST_HEADLESS = 'false' }
    dotnet restore .\SeleniumFramework.csproj
    if ($LASTEXITCODE -ne 0) { throw 'dotnet restore failed.' }
    dotnet build .\SeleniumFramework.csproj --no-restore
    if ($LASTEXITCODE -ne 0) { throw 'dotnet build failed.' }
    $dotnetArgs = @('test', '.\SeleniumFramework.csproj', '--no-build', '--logger', 'trx;LogFileName=selenium-tests.trx', '--results-directory', '.\TestResults')
    if ($Filter) { $dotnetArgs += @('--filter', $Filter) }
    & dotnet @dotnetArgs
    if ($LASTEXITCODE -ne 0) { throw 'dotnet test failed.' }
}
finally {
    Remove-Item Env:TEST_BROWSER -ErrorAction SilentlyContinue
    Remove-Item Env:TEST_HEADLESS -ErrorAction SilentlyContinue
    Pop-Location
}
