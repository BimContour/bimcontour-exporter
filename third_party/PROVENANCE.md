# Vendored third-party dependencies

The recovered add-in combined several dependencies in `BimContour.Export.Revit.dll`. The original
assembly does not establish exact versions for all embedded libraries. The Fluent export module
builds from source with regular NuGet dependencies, including WPF-UI 4.3.0,
CommunityToolkit.Mvvm 8.4.2, and Nice3point.Revit packages.

| File | Source | Purpose | SHA-256 |
|---|---|---|---|
| `runtime/NLog.dll` | NLog 6.1.4.5569 (assembly 6.0.0.0) from the original product, MIT | Add-in logging, copied to output | `7EA16BF6DD09B80F1E142F93AC7BCBF76442ED3FE9F2735ED682B9ACF1F6DF3C` |
| `runtime/System.Runtime.CompilerServices.Unsafe.dll` | NuGet System.Runtime.CompilerServices.Unsafe 6.1.2, `lib/net462`, MIT | Official replacement for an incorrectly decompiled self-recursive polyfill, copied to output | `08CBD7278B66F1E68425A82D4B97181A4130D93E3DD91831407ABA7212CCDACF` |
| `reference/System.Runtime.Loader.dll` | NuGet System.Runtime.Loader 4.3.0, `ref/netstandard1.5`, MIT | Compile-time reference with `Private=False` | `BC4175E82DDE0A1FE01A59EA2F277F010F727960E856C70C806070AB54191F07` |

The Autodesk Revit API comes from Nice3point NuGet packages. Check the applicable third-party
notices before redistributing this software.
