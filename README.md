# BimContour Exporter

A Revit add-in for exporting models to **BimContour Storage**. The project reconstructs source
from the product owner's Release assembly `2.1.1090.47353` and integrates the current Storage
protocol. The former exporter remains available in Git history and as the adapted Fluent export module.
The recovered assembly retains advanced services for future adapters.

## Export a model

Open the **BimContour** ribbon and choose **BimContour Exporter → Export to BimContour Storage**
(`Выгрузить в BimContour Storage`). The Fluent dialog works without a Tangl account.

The exporter reads visible elements from the active Revit view. It sends element identifiers,
names, types, categories, instance and type parameters under `Pars.*`, built-in quantities,
materials, and bounding information. Lengths use millimeters, areas use square meters,
volumes use cubic meters, angles use degrees, and mass uses kilograms.

Optional viewer geometry uses `Options.View` to respect section views, section boxes, crop bounds,
and detail levels. Elements with empty geometry do not get synthetic bounding boxes. Curved edges
in railings and their dependents are converted into thin triangle meshes for the viewer.

Parameters that reference elements (`StorageType.ElementId`) include their names, types,
categories, and nested attributes as `Pars.<Object>.Pars.<Child>`. Traversal stops after four
levels and guards against cycles. A Revit field path can be `Pars.Тип.Pars.Профиль.Pars.KS_Периметр`.

The dialog reports reading progress every 100 elements and uploads asynchronously. The exporter
reads the Revit document without modifying it.

```text
POST   /api/exports
PUT    /api/exports/:id/chunks/:index
PUT    /api/exports/:id/geometry
POST   /api/exports/:id/complete
DELETE /api/exports/:id            # Cancel after a failure or explicit cancellation
```

### Connection settings

The Settings dialog stores configuration in
`C:\Users\Public\Documents\BimContour\BiExport\settings.json`.

| Setting | Default | Purpose |
|---|---|---|
| `ServerUrl` | `http://127.0.0.1:8788` | BimContour Storage URL, with optional `/api` suffix |
| `UploadToken` | Empty | Optional bearer token matching `BIMCONTOUR_STORAGE_TOKEN` |
| `BatchSize` | `250` | Elements per row upload, from 1 to 5,000 |
| `ExportGeometry` | `true` | Include geometry for the 3D viewer |

Set `ServerUrl` to your deployed Storage URL if it differs from the local default. Keep the token
out of model files and source control. The tests in `tests/BimContour.Revit.BiExport.Core.Tests`
cover the protocol and URL normalization.

## Implementation and migration

- The assembly, namespaces, XAML pack URIs, resources, manifest, and UI use `BimContour.Export.Revit`.
- Shared types use `BimContourCore.*` and `BimContourCoreUrls`. Previous brand strings, legacy URLs,
  and embedded notification identifiers were removed. Logging stays local.
- The ribbon command `BimContourStorageExCommand` loads `BimContour.Revit.BiExport` from the same
  directory. The module supplies `BiExportClient`, `BiModelReader`, settings, and export cancellation.
- Recovered analysis, clash import, PDF, and auto-export services are retained for future adaptation
  and are unavailable on the public ribbon. The default service URLs target local Storage.
- The Fluent window uses BimContour Blue (`#118DFF`) through WPF-UI's
  `ApplicationAccentColorManager` and uses dynamic theme resources for text and surfaces.
  `BimContourColors` includes secondary `#12239E` and neutral `#F7F9FC` and `#D9E2F3`.

## Build

Use Windows and the .NET SDK version in `global.json`. The Nice3point NuGet packages provide Revit
API 2024.3.60, so a Revit installation is optional for building.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

The script builds the Windows x64 .NET Framework 4.8 add-in and the Fluent export module, then
copies the add-in, manifest, PDB files, and runtime dependencies into
`src\BimContour.Export.Revit\bin\x64\Release\net48`.
See [third-party provenance](third_party/PROVENANCE.md) for vendored libraries.

### Deploy to Revit 2022 with the shared host

Use `make deploy REVIT=22` to build the hot-reload module with a nearby shared host checkout.
See [the deploy script](tools/deploy_revit_host.ps1) for the expected checkout path.

The script stamps the `BimContour.Revit.BiExport` and `BimContour.Revit.BiExport.Core` assemblies
with the Debug build version and publishes the full host payload to a new folder under
`%APPDATA%\Autodesk\Revit\Addins\2022\BimContour.Revit.Host\`. It updates the host manifest
atomically. In an open Revit session with the host running, the next idle cycle picks up the
new module. Open **BimContour → Export → BimContour Exporter** from the ribbon. A later deployment
creates a fresh folder and the next click reloads the module through `HotCommand`.

This configuration uses the shared host's `IBimContourPlugin` and `HotCommand` contracts and keeps
WPF-UI at `3.1.1` to match the host's `Wpf.Ui` assembly.

### Manual Revit 2024 installation

Copy the build output into
`%APPDATA%\Autodesk\Revit\Addins\2024\BimContour.Export.Revit\`. Place
`BimContour.Exporter.addin` in `%APPDATA%\Autodesk\Revit\Addins\2024\`.

## Verification

```powershell
dotnet test tests/BimContour.Revit.BiExport.Core.Tests/BimContour.Revit.BiExport.Core.Tests.csproj -c Debug

# Run after build.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\smoke_test.ps1
```

The smoke test checks the compiled assembly identity, product utilities, natural sorting,
JSON escaping and serialization, and loading the Storage module. Verify the ribbon, Fluent
dialog, and export with a synthetic model in Revit when changing those paths.

## Repository layout

| Path | Purpose |
|---|---|
| `src/BimContour.Export.Revit/` | Reconstructed and renamed add-in |
| `src/BimContour.Revit.BiExport/` | Fluent export dialog and model reader |
| `src/BimContour.Revit.BiExport.Core/` | Storage HTTP protocol and row shape |
| `src/BimContour.Revit.BiExport.Contracts/` | Module loading contract |
| `tests/BimContour.Revit.BiExport.Core.Tests/` | TUnit protocol tests |
| `third_party/` | Pinned runtime and reference libraries |
| `tools/smoke_test.ps1` | Runtime smoke test |

The reconstructed component's old comments, tests, and Git history could not be recovered from
the DLL. Advanced cloud functionality requires separate Storage adapters.

## Community and license

[Contributing](CONTRIBUTING.md) · [Code of Conduct](CODE_OF_CONDUCT.md) · [Security Policy](SECURITY.md)

The code uses the [MIT license](LICENSE).
