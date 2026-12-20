# BimContour Exporter: recovered add-in + Fluent BimContour Storage module.

.DEFAULT_GOAL := help
.PHONY: help test build verify clean

help: ## Показать доступные цели
	@grep -E '^[a-zA-Z_-]+:.*?## ' $(MAKEFILE_LIST)

test: ## Протокол BimContour Storage и формат строк (без Revit)
	dotnet test tests/BimContour.Revit.BiExport.Core.Tests/BimContour.Revit.BiExport.Core.Tests.csproj -c Debug

build: ## Собрать основной аддин и Fluent-модуль Storage в единый payload
	powershell.exe -NoProfile -ExecutionPolicy Bypass -File build.ps1 -Configuration Release

verify: build ## Собрать и прогнать runtime smoke-тесты
	powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/smoke_test.ps1
	dotnet test tests/BimContour.Revit.BiExport.Core.Tests/BimContour.Revit.BiExport.Core.Tests.csproj -c Debug

clean: ## Очистить артефакты основного аддина
	dotnet clean src/BimContour.Export.Revit/BimContour.Export.Revit.csproj -c Release -p:Platform=x64
