[CmdletBinding()]
param(
    [ValidateSet('Release', 'Debug')]
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'src\BimContour.Export.Revit\BimContour.Export.Revit.csproj'
$arguments = @('build', $project, '-c', $Configuration, '-p:Platform=x64')

& dotnet @arguments
if ($LASTEXITCODE -ne 0) {
    throw "BimContour Exporter build failed with exit code $LASTEXITCODE"
}

# The primary Export button opens the Fluent BimContour Storage window. Its protocol,
# model reader and WPF-UI dependencies are kept as a separately testable net48 module
# and loaded on demand from the add-in output directory.
$storageProject = Join-Path $PSScriptRoot 'src\BimContour.Revit.BiExport\BimContour.Revit.BiExport.csproj'
& dotnet build $storageProject -c Release.R24 -p:LaunchRevit=false -p:PublishAddin=false -p:DeployAddin=false
if ($LASTEXITCODE -ne 0) {
    throw "BimContour Storage module build failed with exit code $LASTEXITCODE"
}

$output = Join-Path $PSScriptRoot "src\BimContour.Export.Revit\bin\x64\$Configuration\net48"
$storageOutput = Join-Path $PSScriptRoot 'src\BimContour.Revit.BiExport\bin\Release.R24'
Get-ChildItem -LiteralPath $storageOutput -File -Filter '*.dll' | ForEach-Object {
    Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $output $_.Name) -Force
}
$guide = Join-Path $storageOutput 'docs-for-user'
if (Test-Path -LiteralPath $guide) {
    Copy-Item -LiteralPath $guide -Destination (Join-Path $output 'docs-for-user') -Recurse -Force
}

Write-Host "Build output: $output"
Write-Host 'Deploy the whole output directory as one Revit add-in payload.'
