# Зафиксированные сторонние зависимости

Большинство сторонних библиотек восстанавливаемого ядра декомпилированы внутри
`BimContour.Export.Revit.dll`: это следует из формата исходной объединённой
сборки. Точные версии всех встроенных библиотек из неё определить однозначно
нельзя. Основной Fluent-модуль выгрузки, напротив, собирается из исходников с
обычными NuGet-зависимостями (WPF-UI 4.3.0, CommunityToolkit.Mvvm 8.4.2,
Nice3point.Revit.* и др.).

Три бинарных файла лежат в репозитории намеренно:

| Файл | Источник | Назначение | SHA-256 |
|---|---|---|---|
| `runtime/NLog.dll` | NLog 6.1.4.5569, assembly 6.0.0.0, из состава исходного продукта; MIT | журналирование аддина; копируется в output | `7EA16BF6DD09B80F1E142F93AC7BCBF76442ED3FE9F2735ED682B9ACF1F6DF3C` |
| `runtime/System.Runtime.CompilerServices.Unsafe.dll` | NuGet System.Runtime.CompilerServices.Unsafe 6.1.2, `lib/net462`, MIT | официальная замена некорректно декомпилированного self-recursive polyfill; копируется в output | `08CBD7278B66F1E68425A82D4B97181A4130D93E3DD91831407ABA7212CCDACF` |
| `reference/System.Runtime.Loader.dll` | NuGet System.Runtime.Loader 4.3.0, `ref/netstandard1.5`, MIT | compile-time reference, `Private=False` | `BC4175E82DDE0A1FE01A59EA2F277F010F727960E856C70C806070AB54191F07` |

Autodesk Revit API подключается как NuGet-пакеты Nice3point и не хранится в
репозитории. Перед публикацией за пределами организации проверьте применимые
лицензионные уведомления сторонних компонентов.
