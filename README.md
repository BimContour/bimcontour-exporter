# BimContour Exporter

Revit-аддин для выгрузки модели в **BimContour Storage**. Версия ядра
`2.1.1090.47353` перенесена в этот репозиторий из принадлежавшей владельцу
продукта Release-сборки, переименована в BimContour и подключена к актуальному
backend-протоколу Storage.

> Это реконструкция исходников из собственной DLL, а не восстановленная старая
> история Git. Расширенная облачная часть сохранена в сборке для будущих
> адаптеров, но публичная лента и основная выгрузка работают с BimContour
> Storage. Прежний экспортёр остаётся доступен в истории репозитория и в виде
> переработанного Fluent-модуля выгрузки.

## Что видит пользователь

На ленте Revit появляется вкладка **BimContour** с кнопкой
**BimContour Exporter → Выгрузить в BimContour Storage**. Кнопка не требует
входа в Tangl Cloud и открывает Fluent-окно выгрузки.

Окно читает только видимые на активном виде Revit элементы и отправляет:

- строки BI: `Id`, `Guid`/`ElementGuid`/`UniqueId`, имя, тип, категорию,
  instance/type-параметры в `Pars.*`, встроенные величины, материалы, габариты;
- единицы в каноническом виде (мм, м², м³, градусы, кг);
- геометрию для BimContour Viewer в контексте активного вида Revit (`Options.View`):
  с сечениями, секционным боксом, отсечением по границам вида и детализацией вида
  (можно отключить); синтетические габаритные боксы для пустой геометрии не создаются;
- параметры-объекты (`StorageType.ElementId`) ветвями дерева: имя, тип, категория
  и дочерние параметры по пути `Pars.<Объект>.Pars.<Дочерний>` (до 4 уровней,
  с защитой от циклов), например `Pars.Тип.Pars.Профиль.Pars.KS_Периметр`;
- ограждения и их зависимые элементы (стойки, поручни, балясины, панели):
  криволинейные рёбра преобразуются в тонкие треугольные меши, поэтому видны
  в triangle-only viewer, а не только в виде габаритных боксов.

Во время чтения модели прогресс-бар обновляется пакетами по 100 элементов:
в строке состояния показывается `Чтение элементов: <обработано> из <всего>`.
HTTP-выгрузка продолжает работать асинхронно, не блокируя UI-поток Revit.

Плагин только читает документ Revit. Протокол обмена с BimContour Storage:

```text
POST   /api/exports
PUT    /api/exports/:id/chunks/:index
PUT    /api/exports/:id/geometry
POST   /api/exports/:id/complete
DELETE /api/exports/:id            # отмена/ошибка
```

### Настройки подключения

Окно **Настройки** сохраняет параметры в
`C:\Users\Public\Documents\BimContour\BiExport\settings.json`:

| Параметр | По умолчанию | Назначение |
|---|---|---|
| `ServerUrl` | `http://127.0.0.1:8788` | адрес BimContour Storage, можно с `/api` |
| `UploadToken` | пусто | необязательный Bearer-токен, совпадающий с `BIMCONTOUR_STORAGE_TOKEN` |
| `BatchSize` | `250` | элементов в одном PUT-пакете (1…5000) |
| `ExportGeometry` | `true` | передавать геометрию для 3D-просмотра |

Токен не записывается в модель и не хранится в репозитории. Адрес по умолчанию
ведёт на локальный `bimcontour-storage`; для развёрнутого сервера укажите его
URL в окне настроек. Протокол и нормализация адреса покрыты тестами
`tests/BimContour.Revit.BiExport.Core.Tests`.

## Что изменилось при миграции

### Переименование

- `BimTangl.Export.Revit` → **`BimContour.Export.Revit`**: сборка, namespace,
  XAML pack-URI, ресурсы, локализации, манифест, заголовки и лента.
- общие типы `Tangl.*`/`TanglUrls` → `BimContourCore.*`/`BimContourCoreUrls`,
  чтобы не конфликтовать с `BimContour.Export.*` после ребрендинга;
- убраны прежние бренд-строки, адреса и идентификаторы встроенных уведомлений;
  логирование теперь только локальное, без отправки телеметрии во внешний сервис.

### Backend

Основная кнопка `BimContourStorageExCommand` загружает рядом лежащий модуль
`BimContour.Revit.BiExport` и вызывает его точку входа. Это существующий
проверенный клиент BimContour Storage: `BiExportClient`, `BiModelReader`,
настройки и отмена сессии. Он собирается в том же каталоге, что и add-in.

Восстановленное ядро сохраняет прежние расширенные сервисы (анализ, импорт
коллизий, PDF, автоэкспорт) для дальнейшей адаптации. Они не выводятся на
ленту в этой версии; значения URL по умолчанию также указывают на локальный
BimContour Storage, а не на старые облачные сервисы.

### Стили

- Fluent-окно использует фирменный акцент **BimContour Blue `#118DFF`**,
  применённый через WPF-UI `ApplicationAccentColorManager` для светлой и тёмной
  темы Revit;
- карточки, отступы, прогресс и журнал переведены на динамические
  Fluent-ресурсы (`ControlFillColorDefaultBrush`, `TextFillColorPrimaryBrush`
  и др.), поэтому окно корректно следует выбранной теме;
- восстановленная палитра переименована в `BimContourColors` и перекрашена:
  `#118DFF` — основной акцент, `#12239E` — вторичный, нейтральные поверхности
  `#F7F9FC`/`#D9E2F3`.

## Сборка

Нужен Windows и .NET SDK 10 (см. `global.json`). Установленный Revit для сборки
не требуется: Revit API 2024.3.60 приходит NuGet-пакетами Nice3point.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

Скрипт собирает:

1. `src\BimContour.Export.Revit` → `BimContour.Export.Revit.dll` (net48, x64,
   WPF/WinForms, C# 14);
2. `src\BimContour.Revit.BiExport` → Fluent-модуль выгрузки и его зависимости;
3. копирует модуль, `Wpf.Ui.dll`, `System.Text.Json.dll` и остальные runtime-dll
   в единый каталог `src\BimContour.Export.Revit\bin\x64\Release\net48`.

Итоговый payload включает `BimContour.Export.Revit.dll`, PDB, `.addin`,
`BimContour.Revit.BiExport.dll`, `Core`, `Wpf.Ui`, `NLog` и зависимости.
`NLog.dll`, `System.Runtime.CompilerServices.Unsafe.dll` и
`System.Runtime.Loader.dll` зафиксированы в `third_party` (см.
[происхождение зависимостей](third_party/PROVENANCE.md)).

### Деплой в Revit 2022 через BimContour.Revit.Host

Для Revit 2022 модуль экспортёра собирается как hot-reload-плагин общего хоста
из соседнего репозитория `contour-plugins` (`..\plugins\stone-plugins`):

```powershell
make deploy
# или явно: make deploy REVIT=22
```

Цель `deploy` (скрипт [tools/deploy_revit_host.ps1](tools/deploy_revit_host.ps1)):

1. увеличивает `.devstamp` и собирает `BimContour.Revit.BiExport.<stamp>` и
   `BimContour.Revit.BiExport.Core.<stamp>` в конфигурации `Debug.R22`;
2. по тому же версионному принципу, что и `make deploy` в `stone-plugins`,
   публикует полный payload хоста в новую папку
   `%APPDATA%\Autodesk\Revit\Addins\2022\BimContour.Revit.Host\<timestamp>`
   с новым штампованным модулем и документацией;
3. атомарно переключает `BimContour.Revit.Host.addin` на новую папку.

Уже запущенный `BimContour.Revit.Host` находит свежую папку на `Idling` и сам
подключает модуль: на вкладке **BimContour** появляется панель **Экспорт** с
кнопкой **BimContour Exporter**. Перезапуск и запуск Revit скрипт не выполняет.
Для сборки нужен checkout `stone-plugins` рядом с этим репозиторием; контракты
`IBimContourPlugin` и `HotCommand` берутся из его проектов `Abstractions` и
`Platform`. `WPF-UI` зафиксирован на `3.1.1` — это та же identity `Wpf.Ui`,
что уже загружена общим хостом (4.3.0 рядом с ней ломает ресурсы `FluentWindow`).

Повторный `make deploy` создаёт следующую версионную папку; повторный клик по
кнопке загружает свежую сборку через `HotCommand` без рестарта Revit.

## Проверка

```powershell
# Протокол Storage: 7 тестов
dotnet test tests/BimContour.Revit.BiExport.Core.Tests/BimContour.Revit.BiExport.Core.Tests.csproj -c Debug

# Сначала build.ps1, затем smoke-тест на .NET Framework 4.8:
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\smoke_test.ps1
```

Smoke-тест загружает собранный `BimContour.Export.Revit.dll` и проверяет
идентичность новой сборки, продуктовые утилиты, встроенный natural sort,
экранирование JSON и сериализацию Newtonsoft, а также наличие и загрузку
Storage-модуля. В интерактивном Revit визуальная проверка ленты/окна остаётся
ручной.

## Структура

```text
src/BimContour.Export.Revit/          восстановленное и переименованное ядро-аддин
src/BimContour.Revit.BiExport/        Fluent-окно и чтение модели для BimContour Storage
src/BimContour.Revit.BiExport.Core/   HTTP-протокол Storage и формат строк (netstandard2.0)
src/BimContour.Revit.BiExport.Contracts/ интерфейс загрузки Fluent-модуля
tests/BimContour.Revit.BiExport.Core.Tests/ TUnit-тесты протокола
third_party/                          проверенные runtime/reference-библиотеки
tools/smoke_test.ps1                  runtime smoke-проверка
build.ps1, Makefile                   сборка и проверки
```

## Ограничения

- исходный код ядра декомпилирован и вручную доведён до собираемого состояния;
  комментарии/тесты/история удалённого репозитория из DLL не восстанавливаются;
- автоматически проверены сборка, протокол Storage и чистые runtime-функции;
  запуск внутри Revit, отрисовка Fluent-окна и выгрузка реальной модели не
  выполнялись в этой среде;
- расширенные облачные функции восстановленного ядра не подключены к
  BimContour Storage: для них нужны отдельные API-адаптеры;
- автоматическая установка в Revit не выполнялась. Для ручной установки
  скопируйте содержимое выходного каталога в
  `%APPDATA%\Autodesk\Revit\Addins\2024\BimContour.Export.Revit\`, а
  `BimContour.Exporter.addin` — в `%APPDATA%\Autodesk\Revit\Addins\2024\`.

## Лицензия

MIT — см. [LICENSE](LICENSE).
