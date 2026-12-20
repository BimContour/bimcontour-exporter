# BimContour Exporter

Открытый плагин Autodesk Revit 2022–2027 для выгрузки данных модели в
[BimContour Storage](https://github.com/BimContour/bimcontour-storage). Данные становятся вторым
источником [BimContour BI](https://github.com/BimContour/bimcontour-bi) рядом с Tangl Cloud и
используются [BimContour Viewer](https://github.com/BimContour/bimcontour-viewer).

Плагин — самостоятельный add-in с собственной вкладкой ленты **BimContour BI**, а не модуль
`BimContour.Revit.Host`. Архитектура и соглашения взяты из шаблона
[bimcontour-plugins](https://github.com/BimContour/bimcontour-plugins): разделение
`*.Core` (netstandard2.0, без Revit) и Revit-слоя, Nice3point.Revit.Toolkit/Extensions,
CommunityToolkit.Mvvm, **WPF-UI FluentWindow и Fluent-тема окна**, плавающий заголовок
`PluginTitleBar` с кнопкой «Инструкция», настройки в `C:\Users\Public\Documents\BimContour\BiExport`.
Как и в шаблоне, есть **горячая перезагрузка Debug-сборок через стеновый Host без перезапуска Revit**.

## Что выгружается

| Данные | Формат |
|---|---|
| Элементы категорий модели (`CategoryType.Model`), **видимые на активном виде** | `Id` Revit, `Guid` = `ElementGuid` = `UniqueId`, `ElNum` = порядковый номер, `Name`, `Type`, `Category` |
| Параметры экземпляра | `Pars.Объем`, `Pars['KS_Номер корпуса']`, … |
| Параметры типа | `Pars.Тип.Pars.Толщина`, `Pars.Тип.Pars['Описание по классификатору']`, … |
| Встроенные величины | `Pars.Площадь` (м²), `Pars.Объем` (м³), `Pars.Длина` (мм), `Pars.Ширина`/`Pars.Тип.Pars.Толщина` (мм), `Boundings.Top`/`Bottom` (мм) |
| Материалы | `Materials.0.Volume`, `Materials.1.Volume`, … (м³, по убыванию) |
| Геометрия для BimContour Viewer | триангулированный меш реальной геометрии элемента (`positions`, метры). Синтетические габаритные боксы для линий, эскизов и служебных категорий не выгружаются |

Единицы числовых параметров приводятся к каноническим: длины → мм, площади → м², объёмы → м³,
углы → градусы, масса → кг, масса на длину → кг/м. Безразмерные числа сохраняют значение Revit.
Все значения параметров передаются строками в инвариантном формате — так же, как в Tangl Cloud,
поэтому условия и формулы позиций BimContour BI работают без изменений.

**Область выгрузки — активный вид Revit.** В строки и геометрию попадают только элементы
категорий модели, которые видимы на активном графическом виде в момент выгрузки (3D-вид, план,
разрез/фасад). Скрытые инструментом «Скрыть в виде», отключённые категории, элементы, скрытые
фильтрами вида или рабочего набора, а также временно скрытые/неизолированные элементы не
выгружаются. Имя активного вида показывается в окне плагина и записывается в метаданные версии.
Если на виде нет видимых элементов модели, выгрузка не создаётся и плагин сообщает об этом.
Открытые листы и спецификации не являются графическими видами — переключитесь на план, 3D-вид,
разрез или фасад.

Плагин **только читает** документ Revit и не изменяет элементы, параметры или сам файл модели.

## Сборка и установка

Нужен .NET SDK 10 (задан в `global.json`). Для сборки Revit API-ссылок Visual Studio не требуется.

```powershell
dotnet test tests/BimContour.Revit.BiExport.Core.Tests/BimContour.Revit.BiExport.Core.Tests.csproj -c Debug

# Release-установка Host + модуля в Revit (нужен один перезапуск Revit)
make release REVIT=24          # REVIT = 22…27; ставит в %APPDATA%\Autodesk\Revit\Addins\2024

# Разработка с hot reload (после того как Release-Host уже установлен и Revit перезапущен)
make deploy REVIT=24           # новый DevStamp → сборка → копирование в горячую папку Revit
# в Revit просто нажмите кнопку BimContour Exporter ещё раз — загрузится новая сборка
```

Без `make`: `dotnet build src/BimContour.Revit.BiExport.Host/BimContour.Revit.BiExport.Host.csproj -c Release.R24 -p:LaunchRevit=false -p:DeployAddin=true`
(публикует `.addin` и payload в `bin/Release.R24/publish`, затем копирует в `%APPDATA%\Autodesk\Revit\Addins\2024`).
Вручную можно скопировать `src/BimContour.Revit.BiExport.Host/bin/Release.R24/publish/*` в
`%APPDATA%\Autodesk\Revit\Addins\<год>\`. После запуска Revit на ленте появится вкладка
**BimContour BI → Экспорт → BimContour Exporter** с заголовком Fluent-окна и кнопкой «Инструкция».

### Горячая перезагрузка (как в bimcontour-plugins)

- **`BimContour.Revit.BiExport.Host`** — стабильный установленный add-in: манифест, вкладка ленты,
  кнопка `HotCommand`, загрузчик `HotModuleHost`. Он не меняется при обычной разработке модуля.
- **`BimContour.Revit.BiExport`** и его **`.Core`** в Debug с `DevStamp` получают уникальные имена
  сборок `BimContour.Revit.BiExport.<DevStamp>.dll` / `BimContour.Revit.BiExport.Core.<DevStamp>.dll`
  (см. `Directory.Build.props`). Контракт `IBiExportAddin` лежит в стабильной
  `BimContour.Revit.BiExport.Contracts`, поэтому новая сборка совместима с уже работающим Host.
- `make deploy` увеличивает `.devstamp`, собирает Host+модуль с новым `DevStamp` и копирует вывод в
  `%APPDATA%\Autodesk\Revit\Addins\<год>\BimContour.Revit.BiExport.Hot\<DevStamp>\`.
- При каждом нажатии кнопки `HotCommand` сканирует горячую папку, находит максимальный штамп,
  загружает модуль из байтов (`Assembly.Load(byte[])`, файлы не блокируются) и вызывает
  `IBiExportAddin.Start`. Предыдущий модуль останавливается, его окно закрывается; старые сборки
  остаются в памяти, как и в шаблоне (домен .NET Framework не выгружается). Исходники Views
  используют относительные pack-URI, поэтому штампованные имена сборок работают.
- Release-сборка (`make release`) кладёт стабильный модуль `BimContour.Revit.BiExport.dll` рядом с
  Host; он используется, если в горячей папке нет более нового Debug-штампа.

## Как пользоваться

1. Запустите BimContour Storage (`npm start` в его репозитории, по умолчанию
   `http://127.0.0.1:8788`).
2. Откройте модель в Revit и нажмите кнопку **BimContour Exporter**.
3. Откройте нужный вид Revit (3D, план, разрез/фасад) — выгрузятся только видимые на нём элементы.
   На вкладке «Выгрузка» нажмите **«Выгрузить в BimContour Storage»**. Плагин прочитает видимые элементы на
   главном потоке Revit (через `ExternalEvent`), затем асинхронно отправит строки порциями,
   геометрию (если включена) и опубликует версию.
4. В BimContour BI переключите источник на **BimContour**, синхронизируйте появившуюся модель и
   добавьте её в отчёт. В «Общем» откроется BimContour Viewer с геометрией модели.

### Настройки

| Параметр | По умолчанию | Назначение |
|---|---|---|
| `ServerUrl` | `http://127.0.0.1:8788` | Адрес BimContour Storage (можно с `/api`) |
| `UploadToken` | пусто | Необязательный токен, совпадающий с `BIMCONTOUR_STORAGE_TOKEN` |
| `BatchSize` | `250` | Элементов в одной порции (1…5000) |
| `ExportGeometry` | `true` | Передавать геометрию для 3D-просмотра |

Настройки и геометрия окна лежат в `C:\Users\Public\Documents\BimContour\BiExport\settings.json`.
Токен не пишется в модель и не коммитится в репозиторий. Если выгрузка прервана или не удалась,
плагин отменяет незавершённую сессию на сервере. Тяжёлая геометрия элемента
(> 150 000 треугольников) не попадает в 3D (его строка BI при этом сохраняется); при отключённой
геометрии 3D в BI сообщит, что она не выгружена. В выгрузку строк попадают только физические
категории модели с материальными количествами, видимые на активном виде: эскизы, линии, оси,
базовые точки, камеры, помещения и границы зон отбрасываются.

Диагностический журнал запуска, создания вкладки ленты и хода выгрузки:
`C:\Users\Public\Documents\BimContour\BiExport\logs\exporter.log`. Если вкладка **BimContour BI**
не появилась после перезапуска Revit, причину пишет именно этот файл (например, конфликт версии
загруженной DLL, если Revit не был полностью закрыт перед обновлением).

## Структура

```text
src/
  BimContour.Revit.BiExport.Contracts/  стабильный IBiExportAddin между Host и модулем
  BimContour.Revit.BiExport.Core/       протокол без Revit: BiExportClient, DTO, имена полей и формат чисел
  BimContour.Revit.BiExport.Host/       стабильный add-in: манифест, Fluent-лента, HotCommand, HotModuleHost
  BimContour.Revit.BiExport/
    BiExportAddin.cs, ExporterManager.cs, Host.cs, AppSettings.cs
    Services/BiModelReader.cs          чтение элементов, параметров, единиц, материалов и геометрии Revit
    Services/RevitTaskExecutor.cs     ExternalEvent для чтения документа из модель-лесс окна
    Services/SettingsStore.cs         JSON-настройки в C:\Users\Public\Documents\BimContour\BiExport
    Appearance/Theme.cs               Fluent-тема WPF-UI в цвет текущей темы Revit
    Controls/PluginTitleBar.xaml      заголовок окна как в шаблоне BimContour.Revit.Ui
    ViewModels/, Views/               FluentWindow: вкладки «Выгрузка» и «Настройки», команда «Инструкция»
    docs-for-user/guide.html          встроенная справка
    icons.json, Resources/Icons/      иконка ленты (MDI, генерируется icon-service)
tests/BimContour.Revit.BiExport.Core.Tests/   TUnit: поля, формат чисел, URL, HTTP-протокол и ошибки
Makefile, tooling/deploy-hot.ps1      сборка, Release-установка и hot-reload деплой
src/BimContour.Revit.BiExport.Host/BimContour.Revit.BiExport.addin   манифест Revit
```

Протокол хранилища и формат строк описаны в [BimContour Storage API](https://github.com/BimContour/bimcontour-storage/blob/main/docs/API.md).
Кратко: `POST /api/exports` → `PUT /api/exports/:id/chunks/:index` (строки) →
`PUT /api/exports/:id/geometry` (геометрия) → `POST /api/exports/:id/complete`; при ошибке/отмене —
`DELETE /api/exports/:id`.

## Проверки и ограничения

- `BiExportClient` и форматирование полей покрыты unit-тестами, которые не требуют Revit и запускаются в CI.
- Revit-слой собирается против API Revit 2022–2027 без предупреждений; чтение реальной модели в
  Revit — ручная smoke-проверка на машине с установленным Revit (в CI её нет).
- Визуальная проверка Fluent-окна и hot reload в живом Revit также ручная: в CI проверяются
  компиляция Host/модуля, штампованная Debug-сборка и Core-тесты.
- В публичном репозитории нет реальных моделей, токенов и корпоративных идентификаторов; примеры
  и тесты используют синтетические значения.

## Лицензия

MIT — см. [LICENSE](LICENSE).
