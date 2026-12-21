param(
    [string]$GamePath = "C:\Program Files (x86)\Steam\steamapps\common\Cities_Skylines",
    [switch]$Install
)

$ErrorActionPreference = 'Stop'
$src     = Join-Path $PSScriptRoot "src\TransportStatisticsPlus.cs"
$outDll  = Join-Path $PSScriptRoot "TransportStatisticsPlus.dll"
$managed = Join-Path $GamePath "Cities_Data\Managed"
$csc     = "C:\Windows\Microsoft.NET\Framework64\v3.5\csc.exe"

if (-not (Test-Path $csc))     { throw "csc.exe (.NET 3.5) not found at $csc" }
if (-not (Test-Path $managed)) { throw "Managed folder not found at $managed. Pass -GamePath." }

& $csc /target:library /out:"$outDll" `
    /r:"$managed\Assembly-CSharp.dll" `
    /r:"$managed\ColossalManaged.dll" `
    /r:"$managed\ICities.dll" `
    /r:"$managed\UnityEngine.dll" `
    /r:"$managed\UnityEngine.UI.dll" `
    "$src"

if ($LASTEXITCODE -ne 0) { throw "Compile failed (exit code $LASTEXITCODE)." }
Write-Host "Built $outDll" -ForegroundColor Green

if ($Install) {
    $modDir = Join-Path $env:LOCALAPPDATA "Colossal Order\Cities_Skylines\Addons\Mods\TransportStatisticsPlus"
    New-Item -ItemType Directory -Force -Path $modDir | Out-Null
    Copy-Item $outDll (Join-Path $modDir "TransportStatisticsPlus.dll") -Force
    Write-Host "Installed to $modDir" -ForegroundColor Green
}
