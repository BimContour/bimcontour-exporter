#requires -Version 5.1
<#
.SYNOPSIS
Runs dependency-free runtime checks against the rebuilt .NET Framework 4.8 assembly.

.DESCRIPTION
Run with Windows PowerShell:
  powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools\smoke_test.ps1

The checks exercise recovered product utilities, the embedded JSON stack, the
recovered Newtonsoft.Json types, and the span/natural-sort implementation.
They do not start Revit and do not call network or licensed product features.
#>
[CmdletBinding()]
param(
    [ValidateSet('Release', 'Debug')]
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$outputDir = Join-Path $repoRoot "src\BimContour.Export.Revit\bin\x64\$Configuration\net48"
$dll = Join-Path $outputDir 'BimContour.Export.Revit.dll'
if (-not (Test-Path -LiteralPath $dll)) {
    throw "Build output not found: $dll. Run .\build.ps1 first."
}

$asm = [Reflection.Assembly]::LoadFrom($dll)
$identity = $asm.GetName()
if ($identity.Name -ne 'BimContour.Export.Revit' -or $identity.Version.ToString() -ne '2.1.1090.47353') {
    throw "Unexpected assembly identity: $($identity.FullName)"
}
Write-Host "Assembly : $($identity.FullName)"
Write-Host "Runtime  : $([Environment]::Version)"

# 1. Public product logic.
$normalizer = $asm.GetType('BimContour.Export.Domain.Utils.DocTitleNormalizer', $true)
$normalized = $normalizer.GetMethod('Normalize').Invoke($null, @('Model_User', 'User', $true, $false))
if ($normalized -ne 'Model') { throw "DocTitleNormalizer returned '$normalized'" }

$evaluator = $asm.GetType('BimContour.Export.Domain.Utils.SheetFilterConditionEvaluator', $true)
$conditionType = $asm.GetType('BimContour.Export.Domain.Enums.SheetFilterCondition', $true)
$contains = [Enum]::Parse($conditionType, 'Contains')
$matched = $evaluator.GetMethod('Matches').Invoke($null, @('Model_alpha', $contains, 'ALPHA'))
if (-not $matched) { throw 'SheetFilterConditionEvaluator.Contains failed' }
Write-Host 'Product utilities: OK'

# 2. Embedded span implementation, used by the natural-sort comparer.
$naturalComparer = $asm.GetType('BimContourCore.Domain.Shared.Utils.NaturalSortStringComparer', $true)
$ordinal = $naturalComparer.GetProperty('OrdinalInstance', [Reflection.BindingFlags]'Public,Static').GetValue($null)
$comparison = $naturalComparer.GetMethod('Compare').Invoke($ordinal, @('Level 2', 'Level 10'))
if (-not ($comparison -lt 0)) { throw "Natural sort failed: $comparison" }
Write-Host 'Embedded span/natural sorting: OK'

# 3. Product DTO with JSON-significant characters and Cyrillic text.
$dtoType = $asm.GetType('BimContour.Export.Domain.Companies.CompanyDto', $true)
$dto = [Activator]::CreateInstance($dtoType)
$dtoType.GetProperty('GlobalSettings').SetValue($dto, $null, $null)
$cyrillic = [string]::Join('', [char[]](0x041F, 0x0440, 0x0438, 0x0432, 0x0435, 0x0442))
$inputText = 'Model "A" \ ' + [char]1 + ' ' + $cyrillic + ' <>&'
$dtoType.GetProperty('Name').SetValue($dto, $inputText, $null)

# 4. Rebuilt embedded System.Text.Json (including its Utf8JsonWriter escaping).
$jsonSerializer = $asm.GetType('System.Text.Json.JsonSerializer', $true)
$serialize = $jsonSerializer.GetMethods([Reflection.BindingFlags]'Public,Static') |
    Where-Object {
        $_.Name -eq 'Serialize' -and $_.GetParameters().Count -eq 3 -and
        $_.GetParameters()[0].ParameterType.FullName -eq 'System.Object' -and
        $_.GetParameters()[1].ParameterType.FullName -eq 'System.Type'
    } | Select-Object -First 1
if (-not $serialize) { throw 'System.Text.Json serializer overload not found' }
$json = $serialize.Invoke($null, [object[]]@([object]$dto, [Type]$dtoType, [object]$null))
foreach ($expected in @('"Name"', '\u0022A\u0022', '\u0001', '\u041F\u0440\u0438\u0432\u0435\u0442', '\u003C\u003E\u0026')) {
    if ($json.IndexOf($expected, [StringComparison]::Ordinal) -lt 0) {
        throw "System.Text.Json output did not contain expected escape $expected"
    }
}
Write-Host 'Embedded System.Text.Json escaping: OK'

# 5. Recovered Newtonsoft.Json types.
$jsonConvert = $asm.GetType('Newtonsoft.Json.JsonConvert', $true)
$serializeObject = $jsonConvert.GetMethods([Reflection.BindingFlags]'Public,Static') |
    Where-Object {
        $_.Name -eq 'SerializeObject' -and $_.GetParameters().Count -eq 1 -and
        $_.GetParameters()[0].ParameterType.FullName -eq 'System.Object'
    } | Select-Object -First 1
if (-not $serializeObject) { throw 'Newtonsoft.Json serializer overload not found' }
$newtonsoftJson = $serializeObject.Invoke($null, [object[]]@([object]$dto))
if ($newtonsoftJson.IndexOf($cyrillic, [StringComparison]::Ordinal) -lt 0) {
    throw 'Newtonsoft.Json did not preserve Cyrillic text'
}
if ($newtonsoftJson.IndexOf('\"A\"', [StringComparison]::Ordinal) -lt 0) {
    throw 'Newtonsoft.Json did not escape quotes'
}
Write-Host 'Recovered Newtonsoft.Json serialization: OK'

# 6. BimContour Storage integration payload. The primary ribbon command loads this
#    module from beside the add-in and invokes BiExportAddin.Start(UIApplication).
foreach ($dependency in @('BimContour.Revit.BiExport.dll', 'BimContour.Revit.BiExport.Core.dll', 'BimContour.Revit.BiExport.Contracts.dll', 'Wpf.Ui.dll', 'NLog.dll')) {
    if (-not (Test-Path -LiteralPath (Join-Path $outputDir $dependency))) {
        throw "Required BimContour Storage runtime file is missing: $dependency"
    }
}
$storageAssembly = [Reflection.Assembly]::LoadFrom((Join-Path $outputDir 'BimContour.Revit.BiExport.dll'))
if ($storageAssembly.GetName().Name -ne 'BimContour.Revit.BiExport') {
    throw "Unexpected Storage module identity: $($storageAssembly.GetName().FullName)"
}
Write-Host "BimContour Storage UI payload: OK ($($storageAssembly.GetName().Version))"

Write-Host 'ALL RUNTIME SMOKE CHECKS PASSED'
