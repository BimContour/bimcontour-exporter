using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using BimContour.Domain.Shared.Settings;
using BimContour.Export.Revit.Enums;
using BimContour.Export.Revit.Models.ExportPdf;
using BimContour.Export.Revit.Services;

namespace BimContour.Export.Revit.Utils;

internal sealed class RevitExportSettings
{
	public Guid? CompanyId { get; private set; }

	public bool OverrideGlobalSettings { get; private set; }

	public string SettingsSource { get; private set; }

	public bool IsWorker { get; private set; }

	public bool DeleteDetached { get; private set; }

	public bool DeleteUserName { get; private set; }

	public bool LoadPersonalCompany { get; private set; }

	public bool AutoStartEnabled { get; private set; }

	public bool? EnableProxy { get; private set; }

	public bool UseSystemCredentials { get; private set; }

	public ProxyAuthProvider? ProxyAuthProvider { get; private set; }

	public bool ExportRevitLinks { get; private set; }

	public bool ExportLinkedSheets { get; private set; }

	public bool ExportAllSheetsOnBatchExport { get; private set; }

	public bool ExportRooms { get; private set; }

	public bool ExportMepSpaces { get; private set; }

	public bool ExportCameras { get; private set; }

	public bool ExportOnlyVisibleGeometry { get; private set; }

	public bool ExportEdges { get; private set; }

	public bool ExportMepHighDetail { get; private set; }

	public bool SimplifyComplexGeometry { get; private set; }

	public bool ExportSolidRebar { get; private set; }

	public bool ExportCurveRebar { get; private set; }

	public double MinSolidVolumeToExport { get; private set; }

	public bool UseExportParamRules { get; private set; }

	public IReadOnlyList<string> ExportParamRules { get; private set; } = Array.Empty<string>();

	public bool ExportEmptyParameters { get; private set; }

	public bool SystemParametersExportFirst { get; private set; }

	public bool ExportIFCMaterialsAreaAndVolume { get; private set; }

	public bool ExportElementsRoomBelonging { get; private set; }

	public bool ExportEnclosingStructureRoomBelonging { get; private set; }

	public bool ExportFamilyInstanceRoomBelonging { get; private set; }

	public bool SaveLocal { get; private set; }

	public bool AllowRetryModelSend { get; private set; }

	public string BatchExportViewName { get; private set; }

	public static RevitExportSettings Create()
	{
		ExportBlock export = SettingsStorage.Instance.Export;
		Guid? companyId = ResolveCompanyId();
		if (export.OverrideGlobalSettings)
		{
			return FromLocal(export, overrideGlobalSettings: true, companyId);
		}
		BimContour.Domain.Shared.Settings.Revit revit = AuthManager.Instance?.SelectedCompany?.GlobalSettings?.Export?.Revit;
		if (revit != null)
		{
			return FromCompany(export, revit, companyId);
		}
		return FromLocal(export, overrideGlobalSettings: false, companyId);
	}

	public string ToLogString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"Компания (Auth.SelectedCompanyId)={CompanyId}");
		stringBuilder.Append("; Источник настроек (computed)=" + FormatSettingsSource(SettingsSource));
		stringBuilder.Append($"; Перезаписать глобальные настройки компании (Export.OverrideGlobalSettings)={OverrideGlobalSettings}");
		stringBuilder.Append($"; Режим воркера (Export.IsWorker)={IsWorker}");
		stringBuilder.Append($"; Удалять из названия модели \"_отсоединено\" (Export.DeleteDetached)={DeleteDetached}");
		stringBuilder.Append($"; Удалять из названия модели имя пользователя (Export.DeleteUserName)={DeleteUserName}");
		stringBuilder.Append($"; Загружать персональные компании (Export.LoadPersonalCompany)={LoadPersonalCompany}");
		stringBuilder.Append($"; Разрешить автозапуск Revit (Export.AutoStartEnabled)={AutoStartEnabled}");
		stringBuilder.Append("; Использовать прокси сервер (Proxy.EnableProxy)=" + FormatNullableBool(EnableProxy));
		stringBuilder.Append($"; Использовать системные учетные данные для авторизации прокси (Proxy.UseSystemCredentials)={UseSystemCredentials}");
		stringBuilder.Append("; Провайдер авторизации прокси (Proxy.AuthProvider)=" + (ProxyAuthProvider?.ToString() ?? "не задан"));
		stringBuilder.Append("; Название 3D вида для пакетного экспорта (Export.BatchExportViewName)=" + BatchExportViewName);
		stringBuilder.Append(string.Format("; Экспортировать элементы из связанных файлов ({0})={1}", ExportSettingPath("ExportRevitLinks"), ExportRevitLinks));
		stringBuilder.Append(string.Format("; Экспортировать листы из связанных файлов ({0})={1}", ExportSettingPath("ExportLinkedSheets"), ExportLinkedSheets));
		stringBuilder.Append($"; Экспортировать листы при пакетном экспорте (Export.ExportAllSheetsOnBatchExport)={ExportAllSheetsOnBatchExport}");
		stringBuilder.Append(string.Format("; Экспортировать помещения ({0})={1}", ExportSettingPath("ExportRooms"), ExportRooms));
		stringBuilder.Append(string.Format("; Экспортировать пространства ({0})={1}", ExportSettingPath("ExportMepSpaces"), ExportMepSpaces));
		stringBuilder.Append(string.Format("; Экспортировать камеры (3d виды) ({0})={1}", ExportSettingPath("ExportCameras"), ExportCameras));
		stringBuilder.Append(string.Format("; Экспортировать только видимую геометрию ({0})={1}", ExportSettingPath("ExportOnlyVisibleGeometry"), ExportOnlyVisibleGeometry));
		stringBuilder.Append(string.Format("; Экспортировать рёбра ({0})={1}", ExportSettingPath("ExportEdges"), ExportEdges));
		stringBuilder.Append(string.Format("; Экспортировать инженерные системы с высокой детализацией ({0})={1}", ExportSettingPath("ExportMepHighDetail"), ExportMepHighDetail));
		stringBuilder.Append(string.Format("; Превращать геометрию излишне-детализированных элементов в кубики ({0})={1}", ExportSettingPath("SimplifyComplexGeometry"), SimplifyComplexGeometry));
		stringBuilder.Append(string.Format("; Экспортировать твердотельную геометрию арматуры ({0})={1}", ExportSettingPath("ExportSolidRebar"), ExportSolidRebar));
		stringBuilder.Append(string.Format("; Экспортировать упрощенную геометрию арматуры ({0})={1}", ExportSettingPath("ExportCurveRebar"), ExportCurveRebar));
		stringBuilder.Append("; Минимальный объем солида для экспорта (куб.метр) (" + ExportSettingPath("MinSolidVolumeToExport") + ")=" + MinSolidVolumeToExport.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append($"; Использовать правила для экспорта параметров ({UseExportParamRulesPath()})={UseExportParamRules}");
		stringBuilder.Append("; Правила для экспорта параметров (" + ExportParamRulesPath() + ")=" + FormatExportParamRules());
		stringBuilder.Append(string.Format("; Экспортировать пустые параметры ({0})={1}", ExportSettingPath("ExportEmptyParameters"), ExportEmptyParameters));
		stringBuilder.Append(string.Format("; При дублировании экспортируются системные параметры ({0})={1}", ExportSettingPath("SystemParametersExportFirst"), SystemParametersExportFirst));
		stringBuilder.Append(string.Format("; Экспортировать площадь и объем материалов IFC элементов ({0})={1}", ExportSettingPath("ExportIFCMaterialsAreaAndVolume"), ExportIFCMaterialsAreaAndVolume));
		stringBuilder.Append(string.Format("; Экспортировать принадлежность элементов к помещениям ({0})={1}", ExportSettingPath("ExportElementsRoomBelonging"), ExportElementsRoomBelonging));
		stringBuilder.Append(string.Format("; Экспортировать принадлежность огр. структур к помещениям ({0})={1}", ExportSettingPath("ExportEnclosingStructureRoomBelonging"), ExportEnclosingStructureRoomBelonging));
		stringBuilder.Append(string.Format("; Экспортировать принадлежность семейств к помещениям ({0})={1}", ExportSettingPath("ExportFamilyInstanceRoomBelonging"), ExportFamilyInstanceRoomBelonging));
		stringBuilder.Append($"; Сохранять модель локально (Export.SaveLocal)={SaveLocal}");
		stringBuilder.Append($"; Повторять отправку при ошибке (Export.AllowRetryModelSend)={AllowRetryModelSend}");
		return stringBuilder.ToString();
	}

	private string ExportSettingPath(string propertyName)
	{
		if (!(SettingsSource == "company"))
		{
			return "Export." + propertyName;
		}
		return "GlobalSettings.Export.Revit." + propertyName;
	}

	private string UseExportParamRulesPath()
	{
		if (!(SettingsSource == "company"))
		{
			return "Export.UseExportParamRules";
		}
		return "GlobalSettings.Export.Revit.UseExportParamsRules";
	}

	private string ExportParamRulesPath()
	{
		return "GlobalSettings.Export.Revit.ExportParamsRules";
	}

	private static string FormatSettingsSource(string settingsSource)
	{
		return settingsSource switch
		{
			"local" => "локальные", 
			"company" => "компания", 
			"local_fallback" => "локальные (fallback)", 
			_ => settingsSource, 
		};
	}

	private static string FormatNullableBool(bool? value)
	{
		if (!value.HasValue)
		{
			return "не задано";
		}
		if (!value.Value)
		{
			return "False";
		}
		return "True";
	}

	private string FormatExportParamRules()
	{
		if (!UseExportParamRules)
		{
			return "не используются";
		}
		if (ExportParamRules == null || ExportParamRules.Count == 0)
		{
			return "[]";
		}
		return "[" + string.Join("; ", ExportParamRules) + "]";
	}

	public static string FormatSendDialogOptions(SendDataExportDialogResult opts)
	{
		if (opts == null)
		{
			return string.Empty;
		}
		string text = (opts.UseDefaultGenerated3D ? "default" : (opts.ExportView3D?.Name ?? "none"));
		return $"export_2d={opts.Export2D}; " + $"export_3d={opts.Export3D}; " + "view_3d=" + text + "; " + $"sheets_count={opts.SelectedSheets.Count}; " + $"link_sheets_with_3d={opts.LinkSheetsWith3dModel}";
	}

	public static string FormatMetaModelSettings(MetaModelSettings settings)
	{
		if (settings == null)
		{
			return string.Empty;
		}
		return "description=" + settings.Description + "; " + $"external_model_id={settings.ExternalModelId}; " + $"external_version_id={settings.ExternalVersionId}";
	}

	private static Guid? ResolveCompanyId()
	{
		Guid? result = AuthManager.Instance?.SelectedCompany?.Id;
		if (result.HasValue && result.Value != Guid.Empty)
		{
			return result;
		}
		Guid selectedCompanyId = SettingsStorage.Instance.Auth.SelectedCompanyId;
		if (!(selectedCompanyId != Guid.Empty))
		{
			return null;
		}
		return selectedCompanyId;
	}

	private static RevitExportSettings FromLocal(ExportBlock local, bool overrideGlobalSettings, Guid? companyId)
	{
		RevitExportSettings revitExportSettings = new RevitExportSettings
		{
			CompanyId = companyId,
			OverrideGlobalSettings = overrideGlobalSettings,
			SettingsSource = (overrideGlobalSettings ? "local" : "local_fallback"),
			ExportRevitLinks = local.ExportRevitLinks,
			ExportLinkedSheets = local.ExportLinkedSheets,
			ExportAllSheetsOnBatchExport = local.ExportAllSheetsOnBatchExport,
			ExportRooms = local.ExportRooms,
			ExportMepSpaces = local.ExportMepSpaces,
			ExportCameras = local.ExportCameras,
			ExportOnlyVisibleGeometry = local.ExportOnlyVisibleGeometry,
			ExportEdges = local.ExportEdges,
			ExportMepHighDetail = local.ExportMepHighDetail,
			SimplifyComplexGeometry = local.SimplifyComplexGeometry,
			ExportSolidRebar = local.ExportSolidRebar,
			ExportCurveRebar = local.ExportCurveRebar,
			MinSolidVolumeToExport = local.MinSolidVolumeToExport,
			UseExportParamRules = local.UseExportParamRules,
			ExportEmptyParameters = local.ExportEmptyParameters,
			SystemParametersExportFirst = local.SystemParametersExportFirst,
			ExportIFCMaterialsAreaAndVolume = local.ExportIFCMaterialsAreaAndVolume,
			ExportElementsRoomBelonging = local.ExportElementsRoomBelonging,
			ExportEnclosingStructureRoomBelonging = local.ExportEnclosingStructureRoomBelonging,
			ExportFamilyInstanceRoomBelonging = local.ExportFamilyInstanceRoomBelonging,
			SaveLocal = local.SaveLocal,
			AllowRetryModelSend = local.AllowRetryModelSend,
			BatchExportViewName = (local.BatchExportViewName ?? string.Empty)
		};
		ApplyLocalTabSettings(revitExportSettings, local);
		ApplyProxySettings(revitExportSettings);
		ApplyEffectiveExportParamRules(revitExportSettings);
		return revitExportSettings;
	}

	private static RevitExportSettings FromCompany(ExportBlock local, BimContour.Domain.Shared.Settings.Revit company, Guid? companyId)
	{
		RevitExportSettings revitExportSettings = new RevitExportSettings
		{
			CompanyId = companyId,
			OverrideGlobalSettings = false,
			SettingsSource = "company",
			ExportRevitLinks = company.ExportRevitLinks,
			ExportLinkedSheets = company.ExportLinkedSheets,
			ExportAllSheetsOnBatchExport = local.ExportAllSheetsOnBatchExport,
			ExportRooms = company.ExportRooms,
			ExportMepSpaces = company.ExportMepSpaces,
			ExportCameras = company.ExportCameras,
			ExportOnlyVisibleGeometry = company.ExportOnlyVisibleGeometry,
			ExportEdges = company.ExportEdges,
			ExportMepHighDetail = company.ExportMepHighDetail,
			SimplifyComplexGeometry = company.SimplifyComplexGeometry,
			ExportSolidRebar = company.ExportSolidRebar,
			ExportCurveRebar = company.ExportCurveRebar,
			MinSolidVolumeToExport = company.MinSolidVolumeToExport,
			UseExportParamRules = company.UseExportParamsRules,
			ExportEmptyParameters = company.ExportEmptyParameters,
			SystemParametersExportFirst = company.SystemParametersExportFirst,
			ExportIFCMaterialsAreaAndVolume = company.ExportIFCMaterialsAreaAndVolume,
			ExportElementsRoomBelonging = company.ExportElementsRoomBelonging,
			ExportEnclosingStructureRoomBelonging = company.ExportEnclosingStructureRoomBelonging,
			ExportFamilyInstanceRoomBelonging = company.ExportFamilyInstanceRoomBelonging,
			SaveLocal = local.SaveLocal,
			AllowRetryModelSend = local.AllowRetryModelSend,
			BatchExportViewName = (local.BatchExportViewName ?? string.Empty)
		};
		ApplyLocalTabSettings(revitExportSettings, local);
		ApplyProxySettings(revitExportSettings);
		ApplyEffectiveExportParamRules(revitExportSettings, company.ExportParamsRules);
		return revitExportSettings;
	}

	private static void ApplyEffectiveExportParamRules(RevitExportSettings settings, IReadOnlyList<string> companyRules = null)
	{
		if (!settings.UseExportParamRules)
		{
			settings.ExportParamRules = Array.Empty<string>();
			return;
		}
		settings.ExportParamRules = (companyRules ?? AuthManager.Instance?.SelectedCompany?.GlobalSettings?.Export?.Revit?.ExportParamsRules)?.Where((string x) => !string.IsNullOrWhiteSpace(x)).ToArray() ?? Array.Empty<string>();
	}

	private static void ApplyLocalTabSettings(RevitExportSettings settings, ExportBlock local)
	{
		settings.IsWorker = local.IsWorker;
		settings.DeleteDetached = local.DeleteDetached;
		settings.DeleteUserName = local.DeleteUserName;
		settings.LoadPersonalCompany = local.LoadPersonalCompany;
		settings.AutoStartEnabled = local.AutoStartEnabled;
		settings.ExportAllSheetsOnBatchExport = local.ExportAllSheetsOnBatchExport;
	}

	private static void ApplyProxySettings(RevitExportSettings settings)
	{
		ProxyBlock proxy = SettingsStorage.Instance.Proxy;
		settings.EnableProxy = proxy.EnableProxy;
		settings.UseSystemCredentials = proxy.UseSystemCredentials;
		settings.ProxyAuthProvider = proxy.AuthProvider;
	}
}
