Param(
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root "YellowPoint.csproj"
$outRoot = Join-Path $root "artifacts\local"

function Publish-Package {
    Param(
        [string]$Name,
        [bool]$SelfContained
    )

    $publishDir = Join-Path $outRoot $Name
    $zipPath = Join-Path $outRoot "yellowpoint-win-x64-$Name.zip"

    Write-Host "Publishing $Name build..."
    dotnet publish $project -c $Configuration -r win-x64 --self-contained $SelfContained.ToString().ToLowerInvariant() -p:PublishSingleFile=false -o $publishDir | Out-Host

    # $ErrorActionPreference does not apply to native commands.
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet publish ($Name) failed with exit code $LASTEXITCODE."
    }

    Compress-Archive -Path (Join-Path $publishDir "*") -DestinationPath $zipPath
    return $zipPath
}

if (Test-Path $outRoot) { Remove-Item $outRoot -Recurse -Force }

$fdZip = Publish-Package -Name "framework-dependent" -SelfContained $false
$scZip = Publish-Package -Name "self-contained" -SelfContained $true

Write-Host ""
Write-Host "Build completed successfully!" -ForegroundColor Green
Write-Host "  Framework-dependent (needs the .NET 10 Desktop Runtime): $fdZip"
Write-Host "  Self-contained (no dependencies):                       $scZip"
