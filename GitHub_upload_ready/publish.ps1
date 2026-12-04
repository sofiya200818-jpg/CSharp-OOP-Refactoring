$ErrorActionPreference = 'Stop'

$project = Join-Path $PSScriptRoot 'GUI.App/GUI.App.csproj'
$output = Join-Path $PSScriptRoot 'publish/win-x64'

Write-Host 'Checking .NET SDK...'
dotnet --version

Write-Host 'Restoring and publishing Windows application...'
dotnet publish $project -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true `
  -o $output

if ($LASTEXITCODE -ne 0) {
    throw 'Publish failed. See the errors above.'
}

Write-Host ''
Write-Host "Build completed: $output"
Write-Host 'Run GUI.App.exe from the publish folder.'
Write-Host 'Keep the data folder beside the application between runs.'
