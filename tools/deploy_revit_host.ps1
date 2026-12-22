#requires -Version 5.1
<#
.SYNOPSIS
Builds the hot-reloadable exporter module and deploys it through BimContour.Revit.Host.

.DESCRIPTION
The deploy follows the same versioned Debug layout as the contour-plugins (stone-plugins)
repository: a new numerically named folder appears under BimContour.Revit.Host, the full host
payload is preserved there, and the stamped BimContour.Revit.BiExport.<stamp> module is added.
The host manifest is switched to the new folder atomically.

A Revit 2022 process that already runs a versioned BimContour.Revit.Host discovers the new
module on Idling and adds its ribbon button without a restart. This script never launches or
restarts Revit.
#>
[CmdletBinding()]
param(
    [ValidateSet('22', '23', '24', '25', '26', '27')]
    [string]$Revit = '22',

    [string]$Stamp,

    [switch]$SkipBuild
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$project = Join-Path $repoRoot 'src\BimContour.Revit.BiExport\BimContour.Revit.BiExport.csproj'
$hostRepo = [IO.Path]::GetFullPath((Join-Path $repoRoot '..\plugins\stone-plugins'))
$hostPlatformProject = Join-Path $hostRepo 'src\BimContour.Revit.Platform\BimContour.Revit.Platform.csproj'
$buildDir = Join-Path $repoRoot "src\BimContour.Revit.BiExport\bin\Debug.R$Revit"

if (-not (Test-Path -LiteralPath $hostPlatformProject -PathType Leaf)) {
    throw "BimContour.Revit.Host sources were not found at '$hostRepo'. Expected the stone-plugins checkout next to this repository."
}

if (-not $Stamp) {
    $stampFile = Join-Path $repoRoot '.devstamp'
    $current = 0
    if (Test-Path -LiteralPath $stampFile) {
        $raw = ([IO.File]::ReadAllText($stampFile)).Trim()
        if ($raw -match '^\d+$') { $current = [int]$raw }
    }

    $Stamp = [string](($current % 65534) + 1)
    [IO.File]::WriteAllText($stampFile, $Stamp, [Text.ASCIIEncoding]::new())
}

if ($Stamp -notmatch '^[1-9]\d{0,4}$') {
    throw "DevStamp must be a number from 1 to 99999 (got '$Stamp')."
}

if (-not $SkipBuild) {
    Write-Host "Building BimContour.Revit.BiExport.$Stamp for Revit 20$Revit..."
    & dotnet build $project `
        -c "Debug.R$Revit" `
        -p:DevStamp=$Stamp `
        -p:LaunchRevit=false `
        -p:PublishAddin=false `
        -p:DeployAddin=false `
        --nologo
    if ($LASTEXITCODE -ne 0) {
        throw "Exporter module build failed with exit code $LASTEXITCODE."
    }
}

$moduleName = "BimContour.Revit.BiExport.$Stamp"
$coreName = "BimContour.Revit.BiExport.Core.$Stamp"
$mainDll = Join-Path $buildDir "$moduleName.dll"
$coreDll = Join-Path $buildDir "$coreName.dll"
$contractsDll = Join-Path $buildDir 'BimContour.Revit.BiExport.Contracts.dll'
$docsSource = Join-Path $buildDir 'docs-for-user'

if (-not (Test-Path -LiteralPath $mainDll -PathType Leaf)) {
    throw "Built module not found: $mainDll"
}
if (-not (Test-Path -LiteralPath $coreDll -PathType Leaf)) {
    throw "Built Core not found: $coreDll"
}
if (-not (Test-Path -LiteralPath $contractsDll -PathType Leaf)) {
    throw "Built Contracts not found: $contractsDll"
}
if (-not (Test-Path -LiteralPath (Join-Path $docsSource 'guide.html') -PathType Leaf)) {
    throw "Built user guide not found: $docsSource\guide.html"
}

$mainIdentity = [Reflection.AssemblyName]::GetAssemblyName($mainDll)
$coreIdentity = [Reflection.AssemblyName]::GetAssemblyName($coreDll)
if ($mainIdentity.Name -ne $moduleName) {
    throw "Unexpected stamped module identity '$($mainIdentity.Name)'; expected '$moduleName'."
}
if ($coreIdentity.Name -ne $coreName) {
    throw "Unexpected stamped Core identity '$($coreIdentity.Name)'; expected '$coreName'."
}

$RevitYear = "20$Revit"
$addinsRoot = Join-Path $env:APPDATA "Autodesk\Revit\Addins\$RevitYear"
$hostName = 'BimContour.Revit.Host'
$hostDeployRoot = Join-Path $addinsRoot $hostName
$manifestPath = Join-Path $addinsRoot "$hostName.addin"

if (-not (Test-Path -LiteralPath $manifestPath -PathType Leaf)) {
    throw "BimContour.Revit.Host is not installed for Revit $RevitYear (manifest not found: $manifestPath)."
}

$manifestText = [IO.File]::ReadAllText($manifestPath)
$assemblyMatch = [regex]::Match($manifestText, '<Assembly>\s*([^<]+?)\s*</Assembly>')
if (-not $assemblyMatch.Success) {
    throw "The host manifest has no Assembly entry: $manifestPath"
}

$hostAssemblyRelative = $assemblyMatch.Groups[1].Value.Trim().Replace('/', '\')
if (-not $hostAssemblyRelative.StartsWith("$hostName\", [StringComparison]::OrdinalIgnoreCase)) {
    throw "The host manifest does not point into $hostName`: $hostAssemblyRelative"
}

$currentHostDirectory = [IO.Path]::GetFullPath((Join-Path $addinsRoot (Split-Path -Parent $hostAssemblyRelative)))
if (-not $currentHostDirectory.StartsWith($hostDeployRoot + '\', [StringComparison]::OrdinalIgnoreCase)) {
    throw "The current host directory is outside $hostDeployRoot`: $currentHostDirectory"
}
if (-not (Test-Path -LiteralPath (Join-Path $currentHostDirectory "$hostName.dll") -PathType Leaf)) {
    throw "The current host payload is incomplete: $currentHostDirectory"
}
if (-not (Test-Path -LiteralPath $hostDeployRoot -PathType Container)) {
    throw "Host deployment root not found: $hostDeployRoot"
}

# A versioned deploy is a fresh 17-digit timestamp folder. Never reuse a folder: a running Revit
# process holds assemblies loaded from the current folder, and the host discovery requires the
# new folder to sort after its own folder.
$latest = 0L
foreach ($directory in Get-ChildItem -LiteralPath $hostDeployRoot -Directory) {
    if ($directory.Name -match '^\d{17}$') {
        $value = [long]$directory.Name
        if ($value -gt $latest) { $latest = $value }
    }
}

$targetStamp = [DateTime]::Now.ToString('yyyyMMddHHmmssfff', [Globalization.CultureInfo]::InvariantCulture)
if ([long]$targetStamp -le $latest) {
    $targetStamp = [string]($latest + 1)
}

$finalDirectory = Join-Path $hostDeployRoot $targetStamp
if (Test-Path -LiteralPath $finalDirectory) {
    throw "Target deploy folder already exists: $finalDirectory"
}

# Stage under a non-numeric name so the host's newest-folder watcher cannot see a half-written
# deploy. Moving the finished directory to its numeric name is the atomic publish step.
$stageDirectory = Join-Path $hostDeployRoot ".exporter-staging-$targetStamp-$PID"
$temporaryManifest = "$manifestPath.$PID.tmp"
$published = $false

try {
    New-Item -ItemType Directory -Path $stageDirectory | Out-Null

    # Preserve the complete host closure. The next Revit start loads the host and all modules from
    # this folder via the updated manifest.
    Get-ChildItem -LiteralPath $currentHostDirectory -Force | ForEach-Object {
        Copy-Item -LiteralPath $_.FullName -Destination $stageDirectory -Recurse -Force
    }

    # Remove the exporter artifacts of the snapshot; only the freshly built stamped pair is
    # shipped. Old stamped copies would be discovered as a second module after a restart.
    Get-ChildItem -LiteralPath $stageDirectory -File | Where-Object {
        $_.Name -match '^BimContour\.Revit\.BiExport(\..+)?\.(dll|pdb)$'
    } | Remove-Item -Force

    $artifacts = @(
        "$moduleName.dll",
        "$coreName.dll",
        'BimContour.Revit.BiExport.Contracts.dll'
    )
    foreach ($name in @($artifacts)) {
        $source = Join-Path $buildDir $name
        $destination = Join-Path $stageDirectory $name
        Copy-Item -LiteralPath $source -Destination $destination -Force

        if ((Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash -ne
            (Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash) {
            throw "Hash mismatch after copying $name"
        }

        $pdbName = [IO.Path]::ChangeExtension($name, '.pdb')
        $pdbSource = Join-Path $buildDir $pdbName
        if (Test-Path -LiteralPath $pdbSource -PathType Leaf) {
            Copy-Item -LiteralPath $pdbSource -Destination (Join-Path $stageDirectory $pdbName) -Force
        }
    }

    $stageDocs = Join-Path $stageDirectory 'docs-for-user'
    New-Item -ItemType Directory -Force -Path $stageDocs | Out-Null
    Copy-Item -Path (Join-Path $docsSource '*') -Destination $stageDocs -Recurse -Force

    $staleExporterDlls = @(Get-ChildItem -LiteralPath $stageDirectory -File | Where-Object {
        $_.Name -match '^BimContour\.Revit\.BiExport(\.Core)?\.\d+\.dll$' -and
        $_.Name -notin @("$moduleName.dll", "$coreName.dll")
    })
    if ($staleExporterDlls.Count -gt 0) {
        throw "Stale exporter assemblies remain in the staged payload: $($staleExporterDlls.Name -join ', ')"
    }

    Move-Item -LiteralPath $stageDirectory -Destination $finalDirectory
    $published = $true

    $newAssemblyRelative = "$hostName\$targetStamp\$hostName.dll"
    $updatedManifest = $manifestText -replace '<Assembly>[^<]+</Assembly>', "<Assembly>$newAssemblyRelative</Assembly>"
    [IO.File]::WriteAllText($temporaryManifest, $updatedManifest, [Text.UTF8Encoding]::new($false))
    Move-Item -LiteralPath $temporaryManifest -Destination $manifestPath -Force

    [xml]$verifiedManifest = [IO.File]::ReadAllText($manifestPath)
    $verifiedAssembly = @($verifiedManifest.RevitAddIns.AddIn | Where-Object { $_.Type -eq 'Application' })[0].Assembly
    if ($verifiedAssembly -ne $newAssemblyRelative) {
        throw "Manifest verification failed: '$verifiedAssembly' != '$newAssemblyRelative'"
    }
    if (-not (Test-Path -LiteralPath (Join-Path $finalDirectory "$hostName.dll") -PathType Leaf)) {
        throw "Published host payload is incomplete: $finalDirectory"
    }
    if (-not (Test-Path -LiteralPath (Join-Path $finalDirectory "$moduleName.dll") -PathType Leaf)) {
        throw "Published exporter module is missing: $finalDirectory\$moduleName.dll"
    }

    Write-Host "Deployed exporter build $Stamp to: $finalDirectory"
    Write-Host "Updated host manifest: $manifestPath -> $newAssemblyRelative"
    Write-Host "The running Revit $RevitYear host will discover the new module without a restart; this script did not launch Revit."
}
finally {
    if (-not $published -and (Test-Path -LiteralPath $stageDirectory)) {
        Remove-Item -LiteralPath $stageDirectory -Recurse -Force -ErrorAction SilentlyContinue
    }
    if (Test-Path -LiteralPath $temporaryManifest) {
        Remove-Item -LiteralPath $temporaryManifest -Force -ErrorAction SilentlyContinue
    }
}
