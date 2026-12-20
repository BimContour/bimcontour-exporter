# BimContour Exporter — build, tests and hot-reload deploy for Revit 2022–2027.
# Makes the hot-reload workflow the same as the BimContour plugin template:
#   make deploy REVIT=24  -> new DevStamp, stamped module build, copy to the running Revit's hot root
#   make release REVIT=24 -> stable Host + module Release build, published and deployed to Revit

REVIT ?= 24
REVIT_YEAR := 20$(REVIT)
SLN = BimContour.Exporter.slnx
HOST = src/BimContour.Revit.BiExport.Host/BimContour.Revit.BiExport.Host.csproj
TESTS = tests/BimContour.Revit.BiExport.Core.Tests/BimContour.Revit.BiExport.Core.Tests.csproj
DEV_STAMP := $(shell powershell -NoProfile -Command "Set-Content .devstamp (((Get-Content .devstamp -Raw -ErrorAction SilentlyContinue) -as [int]) % 65534 + 1); (Get-Content .devstamp -Raw).Trim()")

.DEFAULT_GOAL := help
.PHONY: help test build deploy release clean

help: ## Список целей
	@grep -E '^[a-zA-Z_-]+:.*?## ' $(MAKEFILE_LIST)

test: ## Core-тесты протокола и форматов (без Revit)
	dotnet test $(TESTS) -c Debug

build: ## Debug-сборка Host + stamped-модуля без деплоя
	dotnet build $(HOST) -c Debug.R$(REVIT) -p:DevStamp=$(DEV_STAMP) -p:PublishAddin=false -p:LaunchRevit=false

deploy: build ## Собрать новый DevStamp и выложить в горячую папку Revit (без перезапуска)
	powershell -NoProfile -ExecutionPolicy Bypass -File tooling/deploy-hot.ps1 -Revit $(REVIT_YEAR) -Stamp $(DEV_STAMP) -BuildDir src\BimContour.Revit.BiExport.Host\bin\Debug.R$(REVIT)
	@echo "Готово: нажмите кнопку BimContour Exporter в Revit $(REVIT_YEAR) — загрузится сборка $(DEV_STAMP)."

release: ## Release-сборка Host + модуля с публикацией и установкой в Revit (нужен перезапуск Revit)
	dotnet build $(HOST) -c Release.R$(REVIT) -p:LaunchRevit=false -p:DeployAddin=true

clean: ## Очистить артефакты сборки
	dotnet clean $(SLN) -c Debug.R$(REVIT)
