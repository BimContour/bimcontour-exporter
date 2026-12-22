# BimContour Exporter: recovered add-in + Fluent BimContour Storage module.

REVIT ?= 22

.DEFAULT_GOAL := help
.PHONY: help test build deploy verify clean

help: ## Показать доступные цели
	@grep -E '^[a-zA-Z_-]+:.*?## ' $(MAKEFILE_LIST)

test: ## Протокол BimContour Storage и формат строк (без Revit)
	dotnet test tests/BimContour.Revit.BiExport.Core.Tests/BimContour.Revit.BiExport.Core.Tests.csproj -c Debug

build: ## Собрать основной аддин и Fluent-модуль Storage в единый payload
	powershell.exe -NoProfile -ExecutionPolicy Bypass -File build.ps1 -Configuration Release

deploy: ## Собрать hot-reload-модуль и задеплоить в BimContour.Revit.Host (REVIT=22 по умолчанию; без запуска Revit)
	powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools\deploy_revit_host.ps1 -Revit $(REVIT)

verify: build ## Собрать и прогнать runtime smoke-тесты
	powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/smoke_test.ps1
	dotnet test tests/BimContour.Revit.BiExport.Core.Tests/BimContour.Revit.BiExport.Core.Tests.csproj -c Debug

clean: ## Очистить артефакты основного аддина
	dotnet clean src/BimContour.Export.Revit/BimContour.Export.Revit.csproj -c Release -p:Platform=x64
