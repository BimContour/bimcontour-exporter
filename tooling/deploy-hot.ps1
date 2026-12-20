param(
    [Parameter(Mandatory = $true)][string]$Revit,
    [Parameter(Mandatory = $true)][string]$Stamp,
    [Parameter(Mandatory = $true)][string]$BuildDir
)

$ErrorActionPreference = 'Stop'
$root = Resolve-Path (Join-Path $PSScriptRoot '..')
$build = Join-Path $root $BuildDir
if (-not (Test-Path (Join-Path $build 'BimContour.Revit.BiExport.Host.dll'))) {
    throw "Host build not found in $build. Run the build first."
}
if (-not (Test-Path (Join-Path $build "BimContour.Revit.BiExport.$Stamp.dll"))) {
    throw "Stamped module BimContour.Revit.BiExport.$Stamp.dll not found in $build. Rebuild with DevStamp=$Stamp."
}

$addins = Join-Path $env:APPDATA "Autodesk\Revit\Addins\$Revit"
if (-not (Test-Path $addins)) {
    throw "Revit $Revit add-ins folder not found: $addins"
}

# The stable Host must already be installed here (make release REVIT=24, then restart Revit once).
if (-not (Test-Path (Join-Path $addins 'BimContour.Revit.BiExport.addin'))) {
    Write-Warning "Manifest BimContour.Revit.BiExport.addin not found in $addins. Install the Release Host first (make release REVIT=$Revit)."
}

$hotRoot = Join-Path $addins 'BimContour.Revit.BiExport.Hot'
$destination = Join-Path $hotRoot $Stamp
New-Item -ItemType Directory -Force -Path $destination | Out-Null
Copy-Item -Path (Join-Path $build '*') -Destination $destination -Recurse -Force

Write-Host "Hot build $Stamp deployed: $destination"
Write-Host "Click BimContour Exporter on the BimContour BI ribbon tab in Revit $Revit - the running Host will load this build without restart."
