# Build the browser SDK and standalone demo from the current C# contracts.
# Examples: .\Build-Js.ps1   |   .\Build-Js.ps1 -Test -Offline
[CmdletBinding()]
param(
    [switch]$Test,
    [switch]$Offline
)

$ErrorActionPreference = 'Stop'

function Invoke-SdkTool {
    param([string]$Tool, [string[]]$Arguments)
    & $Tool @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "$Tool $($Arguments -join ' ') failed with exit code $LASTEXITCODE."
    }
}

Push-Location -LiteralPath $PSScriptRoot
try {
    # Prefer npm.cmd on Windows so npm.ps1 execution policy is irrelevant.
    $npm = if ($env:OS -eq 'Windows_NT') { 'npm.cmd' } else { 'npm' }
    foreach ($tool in @('dotnet', 'node', $npm)) {
        Get-Command $tool -CommandType Application -ErrorAction Stop | Out-Null
    }

    $restore = @()
    $install = @('--prefix', 'js', 'ci', '--ignore-scripts', '--no-fund')
    if ($Offline) {
        # Use the global package cache without querying any remote feed.
        $source = New-Item -ItemType Directory -Path 'js/obj/offline-source' -Force
        $restore = @('--source', $source.FullName, '-p:NuGetAudit=false')
        $install += @('--offline', '--no-audit')
    }

    foreach ($project in @('Opcenter.Sdk.csproj', 'tools/Contracts/Contracts.csproj')) {
        Invoke-SdkTool 'dotnet' (@('restore', $project) + $restore)
        Invoke-SdkTool 'dotnet' @('build', $project, '-c', 'Release', '-f', 'net6.0', '--no-restore')
    }
    Invoke-SdkTool $npm $install
    Invoke-SdkTool $npm @('--prefix', 'js', 'run', 'build')
    if ($Test) {
        Invoke-SdkTool $npm @('--prefix', 'js', 'test')
    }

    foreach ($name in @('opcenter.sdk.js', 'opcenter.sdk.min.js', 'opcenter.sdk.d.ts', 'OpcenterSdkDemo.html')) {
        $file = Get-Item -LiteralPath (Join-Path 'js/dist' $name)
        if ($file.Length -eq 0) { throw "Empty output: $name" }
        Write-Host $file.FullName
    }
}
finally {
    Pop-Location
}
