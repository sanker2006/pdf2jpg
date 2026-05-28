param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $root "src\PdfToJpgTool.csproj"
$output = Join-Path $root "dist"
$localDotnet = Join-Path $root ".dotnet\dotnet.exe"
$dotnet = if (Test-Path $localDotnet) { $localDotnet } else { "dotnet" }

& $dotnet restore $project
& $dotnet publish $project -c $Configuration -r $Runtime --self-contained true -p:PublishSingleFile=false -o $output

Write-Host "发布完成：$output"
