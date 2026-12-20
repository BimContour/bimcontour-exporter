using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Models.Destinations;
using BimContour.Export.Revit.Models.ExportPdf;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.Utils;
using BimContour.Export.Revit.Utils.ExportPdf;
using BimContour.Export.Revit.ViewModels.Destinations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using NLog;
using Newtonsoft.Json;

namespace BimContour.Export.Revit.ViewModels.SendData;

public class SendDataOptionsViewModel : ObservableObject
{
	public class MetaModel
	{
		public Guid Id { get; set; }

		public string Name { get; set; }

		public List<ModelVersion> Versions { get; set; } = new List<ModelVersion>();
	}

	public class ModelVersion
	{
		public Guid Id { get; set; }

		public int VersionIndex { get; set; }

		public DateTime Date { get; set; }
	}

	private readonly Document _doc;

	private readonly UIDocument _uiDoc;

	private readonly string _modelsServerUrl;

	private bool _batchSheetTreeUpdate;

	private readonly RelayCommand _okCommand;

	private readonly RelayCommand _cancelCommand;

	private static readonly ILogger Logger = LogManager.LogFactory.GetCurrentClassLogger();

	private bool _hasModelVersionsInStorage;

	[ObservableProperty]
	private ExportView3d _selectedExportView3d;

	[ObservableProperty]
	private bool _export2D = true;

	[ObservableProperty]
	private bool _export3D = true;

	[ObservableProperty]
	private string _searchFilter = string.Empty;

	[ObservableProperty]
	private BimContour.Export.Revit.Models.ExportPdf.ModelVersion _selectedModelVersionForAttachPDF;

	[ObservableProperty]
	private bool? _allSheetsSelectionState;

	[ObservableProperty]
	private bool _isOkEnabled;

	[ObservableProperty]
	private string _attach2DHint = string.Empty;

	[ObservableProperty]
	private bool _linkSheetsWith3dModel = true;

	[ObservableProperty]
	private bool _isSheetListExpanded = true;

	public bool IsModelVersionSelectorVisible
	{
		get
		{
			if (Export2D && !Export3D)
			{
				return LinkSheetsWith3dModel;
			}
			return false;
		}
	}

	public bool IsLinkSheetsWith3dModelEnabled
	{
		get
		{
			if (Export2D)
			{
				return _hasModelVersionsInStorage;
			}
			return false;
		}
	}

	public bool IsAttach2DInfoVisible
	{
		get
		{
			if (Export2D && !Export3D && !_hasModelVersionsInStorage)
			{
				return !string.IsNullOrEmpty(Attach2DHint);
			}
			return false;
		}
	}

	public bool IsSheetListStretching
	{
		get
		{
			if (Export2D)
			{
				return IsSheetListExpanded;
			}
			return false;
		}
	}

	public ICommand OkCommand => _okCommand;

	public ICommand CancelCommand => _cancelCommand;

	public DestinationSelectionViewModel DestinationSelection { get; }

	public ObservableCollection<ExportView3d> ExportViews3d { get; }

	public ObservableCollection<SheetTreeNode> SheetTreeRoots { get; }

	public ObservableCollection<BimContour.Export.Revit.Models.ExportPdf.ModelVersion> ModelVersionsForAttachPDF { get; }

	public bool IncludeLinkDocuments => RevitExportSettingsReader.ExportLinkedSheets;

	public SendDataExportDialogResult DialogResult { get; private set; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ExportView3d SelectedExportView3d
	{
		get
		{
			return _selectedExportView3d;
		}
		set
		{
			if (!EqualityComparer<ExportView3d>.Default.Equals(_selectedExportView3d, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedExportView3d);
				_selectedExportView3d = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedExportView3d);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool Export2D
	{
		get
		{
			return _export2D;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_export2D, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Export2D);
				_export2D = value;
				OnExport2DChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Export2D);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool Export3D
	{
		get
		{
			return _export3D;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_export3D, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Export3D);
				_export3D = value;
				OnExport3DChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Export3D);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SearchFilter
	{
		get
		{
			return _searchFilter;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_searchFilter, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SearchFilter);
				_searchFilter = value;
				OnSearchFilterChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SearchFilter);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public BimContour.Export.Revit.Models.ExportPdf.ModelVersion SelectedModelVersionForAttachPDF
	{
		get
		{
			return _selectedModelVersionForAttachPDF;
		}
		set
		{
			if (!EqualityComparer<BimContour.Export.Revit.Models.ExportPdf.ModelVersion>.Default.Equals(_selectedModelVersionForAttachPDF, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedModelVersionForAttachPDF);
				_selectedModelVersionForAttachPDF = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedModelVersionForAttachPDF);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool? AllSheetsSelectionState
	{
		get
		{
			return _allSheetsSelectionState;
		}
		set
		{
			if (!EqualityComparer<bool?>.Default.Equals(_allSheetsSelectionState, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AllSheetsSelectionState);
				_allSheetsSelectionState = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AllSheetsSelectionState);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsOkEnabled
	{
		get
		{
			return _isOkEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isOkEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsOkEnabled);
				_isOkEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsOkEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Attach2DHint
	{
		get
		{
			return _attach2DHint;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_attach2DHint, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Attach2DHint);
				_attach2DHint = value;
				OnAttach2DHintChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Attach2DHint);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool LinkSheetsWith3dModel
	{
		get
		{
			return _linkSheetsWith3dModel;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_linkSheetsWith3dModel, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LinkSheetsWith3dModel);
				_linkSheetsWith3dModel = value;
				OnLinkSheetsWith3dModelChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LinkSheetsWith3dModel);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsSheetListExpanded
	{
		get
		{
			return _isSheetListExpanded;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isSheetListExpanded, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSheetListExpanded);
				_isSheetListExpanded = value;
				OnIsSheetListExpandedChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSheetListExpanded);
			}
		}
	}

	public event Action<bool?> RequestClose;

	public SendDataOptionsViewModel(Document doc, UIDocument uiDoc, string modelsServerUrl)
	{
		_doc = doc;
		_uiDoc = uiDoc;
		_modelsServerUrl = modelsServerUrl;
		ExportViews3d = new ObservableCollection<ExportView3d>();
		SheetTreeRoots = new ObservableCollection<SheetTreeNode>();
		ModelVersionsForAttachPDF = new ObservableCollection<BimContour.Export.Revit.Models.ExportPdf.ModelVersion>();
		DestinationSelection = new DestinationSelectionViewModel(DestinationSelectionViewModel.ResolveModelName(doc));
		List<View3D> views3d = (from View3D v in new FilteredElementCollector(_doc).OfClass(typeof(View3D))
			where !v.IsTemplate
			select v).OrderBy((View3D v) => v.Name, StringComparer.OrdinalIgnoreCase).ToList();
		FillExportViews3d(views3d);
		SelectStartExportView(views3d);
		RebuildSheetTree();
		TryLoadModelVersions();
		RefreshState();
		_okCommand = new RelayCommand(() =>
		{
			BuildDialogResult();
			RequestClose?.Invoke(true);
		}, () => IsOkEnabled);
		_cancelCommand = new RelayCommand(() =>
		{
			DialogResult = null;
			RequestClose?.Invoke(false);
		});
	}

	private void RefreshLinkUiState()
	{
		OnPropertyChanged("IsAttach2DInfoVisible");
		OnPropertyChanged("IsModelVersionSelectorVisible");
		OnPropertyChanged("IsLinkSheetsWith3dModelEnabled");
		RefreshState();
	}

	public void OnAnySheetCheckChanged()
	{
		if (!_batchSheetTreeUpdate)
		{
			UpdateAllSheetsSelectionState();
			RefreshState();
		}
	}

	public void ToggleSelectAllSheets()
	{
		var (num, num2) = CountSheets();
		if (num != 0)
		{
			SetAllSheets(num2 < num);
			UpdateAllSheetsSelectionState();
			RefreshState();
		}
	}

	private void FillExportViews3d(List<View3D> views3d)
	{
		ExportViews3d.Clear();
		ExportViews3d.Add(new ExportView3d
		{
			Display = "Дефолтный 3D вид",
			View = null
		});
		foreach (View3D item in views3d)
		{
			ExportViews3d.Add(new ExportView3d
			{
				Display = item.Name,
				View = item
			});
		}
	}

	private void SelectStartExportView(List<View3D> views3d)
	{
		View3D activeView3d = _uiDoc.ActiveView as View3D;
		if (activeView3d != null && views3d.Any((View3D x) => x.Id == activeView3d.Id))
		{
			SelectedExportView3d = ExportViews3d.FirstOrDefault((ExportView3d x) => x.View != null && x.View.Id == activeView3d.Id);
		}
		else if (views3d.Count > 0)
		{
			SelectedExportView3d = ExportViews3d.FirstOrDefault((ExportView3d x) => x.View != null);
		}
		else
		{
			SelectedExportView3d = ExportViews3d[0];
		}
	}

	private void RefreshState()
	{
		bool flag = Export2D || Export3D;
		if (Export2D)
		{
			flag &= HasAnySelectedSheet();
		}
		IsOkEnabled = flag;
		_okCommand?.NotifyCanExecuteChanged();
	}

	private void BuildDialogResult()
	{
		SendDataExportDialogResult sendDataExportDialogResult = new SendDataExportDialogResult
		{
			Export2D = Export2D,
			Export3D = Export3D,
			UseDefaultGenerated3D = (SelectedExportView3d?.View == null),
			ExportView3D = SelectedExportView3d?.View,
			LinkSheetsWith3dModel = LinkSheetsWith3dModel,
			Destinations = (DestinationSelection?.BuildSelection() ?? new ExportDestinationsSelection())
		};
		foreach (ViewSheet item in CollectSelectedSheets())
		{
			sendDataExportDialogResult.SelectedSheets.Add(item);
		}
		if (LinkSheetsWith3dModel && Export2D && !Export3D)
		{
			sendDataExportDialogResult.Attach2DToModelVersionId = SelectedModelVersionForAttachPDF?.VersionId;
			sendDataExportDialogResult.Attach2DToModelId = SelectedModelVersionForAttachPDF?.ModelId;
		}
		DialogResult = sendDataExportDialogResult;
	}

	private void TryLoadModelVersions()
	{
		ModelVersionsForAttachPDF.Clear();
		SelectedModelVersionForAttachPDF = null;
		Attach2DHint = string.Empty;
		if (!TryFetchMetaModelsList(_modelsServerUrl, out var models))
		{
			_hasModelVersionsInStorage = false;
			LinkSheetsWith3dModel = false;
			Attach2DHint = "Не удалось получить версии модели, возможны временные неполадки сервера. Если проблема сохранится, требуется обратиться в техподдержку.";
			RefreshLinkUiState();
			return;
		}
		List<(Guid, Guid, int, string, DateTime)> list = CollectMatchingVersions(_doc, models);
		if (list.Count == 0)
		{
			_hasModelVersionsInStorage = false;
			LinkSheetsWith3dModel = false;
			Attach2DHint = "Модель c таким именем ещё не загружена на платформу. Листы будут импортированы без связи с моделью. ";
			RefreshLinkUiState();
			return;
		}
		_hasModelVersionsInStorage = true;
		foreach (var item in list)
		{
			ModelVersionsForAttachPDF.Add(new BimContour.Export.Revit.Models.ExportPdf.ModelVersion
			{
				ModelId = item.Item1,
				VersionId = item.Item2,
				Display = $"{item.Item3} ({item.Item5:yyyy-MM-dd HH:mm})"
			});
		}
		SelectedModelVersionForAttachPDF = ModelVersionsForAttachPDF.FirstOrDefault();
		Attach2DHint = "Выберите версию модели, к которой будут привязаны PDF.";
		RefreshLinkUiState();
	}

	public static async Task<List<MetaModel>> FetchMetaModelsListAsync(string modelsServerBaseUrl, Guid companyId)
	{
		using HttpClient client = new HttpClient
		{
			Timeout = TimeSpan.FromMinutes(2.0)
		};
		AuthManager.Instance.SetAuthorization(client);
		return JsonConvert.DeserializeObject<List<MetaModel>>(await client.GetStringAsync($"{modelsServerBaseUrl}/api/app/metaModelsList/{companyId}").ConfigureAwait(continueOnCapturedContext: false)) ?? new List<MetaModel>();
	}

	public static bool TryFetchMetaModelsList(string modelsServerBaseUrl, out List<MetaModel> models)
	{
		models = new List<MetaModel>();
		try
		{
			models = FetchMetaModelsListAsync(modelsServerBaseUrl, AuthManager.Instance.GetCompanyId()).GetAwaiter().GetResult();
			return true;
		}
		catch (Exception exception)
		{
			Logger.Warn(exception, "[STORAGE] metaModelsList failed");
			return false;
		}
	}

	public static List<(Guid ModelId, Guid VersionId, int VersionIndex, string ModelName, DateTime Date)> CollectMatchingVersions(Document doc, IReadOnlyList<MetaModel> modelsFromServer)
	{
		List<(Guid, Guid, int, string, DateTime)> list = new List<(Guid, Guid, int, string, DateTime)>();
		foreach (MetaModel item in modelsFromServer)
		{
			if (!string.Equals(DocTitle.Get(doc), item.Name, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			foreach (ModelVersion version in item.Versions)
			{
				list.Add((item.Id, version.Id, version.VersionIndex, item.Name, version.Date));
			}
		}
		return list.OrderByDescending(((Guid ModelId, Guid VersionId, int VersionIndex, string ModelName, DateTime Date) x) => x.VersionIndex).ToList();
	}

	public void RebuildSheetTree()
	{
		_batchSheetTreeUpdate = true;
		SheetTreeRoots.Clear();
		SheetTreeNode item = SheetTreeBuilder.BuildDocumentSheetsRoot(this, _doc, DocTitle.Get(_doc), SearchFilter ?? string.Empty);
		SheetTreeRoots.Add(item);
		if (IncludeLinkDocuments)
		{
			foreach (LinkedSheetDocument item2 in LinkedSheetDocuments.GetUniqueLoaded(_doc))
			{
				SheetTreeNode sheetTreeNode = SheetTreeBuilder.BuildDocumentSheetsRoot(this, item2.Document, "Связь: " + item2.DisplayTitle, SearchFilter ?? string.Empty);
				if (sheetTreeNode.Children.Count > 0)
				{
					SheetTreeRoots.Add(sheetTreeNode);
				}
			}
		}
		SetAllSheets(select: true);
		_batchSheetTreeUpdate = false;
		UpdateAllSheetsSelectionState();
	}

	private void SetAllSheets(bool select)
	{
		_batchSheetTreeUpdate = true;
		foreach (SheetTreeNode sheetTreeRoot in SheetTreeRoots)
		{
			sheetTreeRoot.ApplySelectToSubtree(select);
		}
		_batchSheetTreeUpdate = false;
		UpdateAllSheetsSelectionState();
	}

	private void UpdateAllSheetsSelectionState()
	{
		var (num, num2) = CountSheets();
		if (num == 0)
		{
			AllSheetsSelectionState = false;
		}
		else if (num2 == 0)
		{
			AllSheetsSelectionState = false;
		}
		else if (num2 == num)
		{
			AllSheetsSelectionState = true;
		}
		else
		{
			AllSheetsSelectionState = null;
		}
	}

	private (int total, int selected) CountSheets()
	{
		int total = 0;
		int sel = 0;
		foreach (SheetTreeNode sheetTreeRoot in SheetTreeRoots)
		{
			CountRecursive(sheetTreeRoot, ref total, ref sel);
		}
		return (total: total, selected: sel);
	}

	private static void CountRecursive(SheetTreeNode node, ref int total, ref int sel)
	{
		if (node.Sheet != null)
		{
			total++;
			if (node.IsSelected == true)
			{
				sel++;
			}
		}
		foreach (SheetTreeNode child in node.Children)
		{
			CountRecursive(child, ref total, ref sel);
		}
	}

	private List<ViewSheet> CollectSelectedSheets()
	{
		List<ViewSheet> list = new List<ViewSheet>();
		foreach (SheetTreeNode sheetTreeRoot in SheetTreeRoots)
		{
			CollectRecursive(sheetTreeRoot, list);
		}
		return list;
	}

	private static void CollectRecursive(SheetTreeNode node, List<ViewSheet> list)
	{
		if (node.Sheet != null && node.IsSelected == true)
		{
			list.Add(node.Sheet);
		}
		foreach (SheetTreeNode child in node.Children)
		{
			CollectRecursive(child, list);
		}
	}

	private bool HasAnySelectedSheet()
	{
		foreach (SheetTreeNode sheetTreeRoot in SheetTreeRoots)
		{
			if (HasAnySelectedRecursive(sheetTreeRoot))
			{
				return true;
			}
		}
		return false;
	}

	private static bool HasAnySelectedRecursive(SheetTreeNode node)
	{
		if (node.Sheet != null && node.IsSelected == true)
		{
			return true;
		}
		foreach (SheetTreeNode child in node.Children)
		{
			if (HasAnySelectedRecursive(child))
			{
				return true;
			}
		}
		return false;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnExport2DChanged(bool value)
	{
		if (value)
		{
			IsSheetListExpanded = true;
		}
		OnPropertyChanged("IsSheetListStretching");
		RefreshLinkUiState();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnExport3DChanged(bool value)
	{
		RefreshLinkUiState();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSearchFilterChanged(string value)
	{
		RebuildSheetTree();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnAttach2DHintChanged(string value)
	{
		OnPropertyChanged("IsAttach2DInfoVisible");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLinkSheetsWith3dModelChanged(bool value)
	{
		RefreshLinkUiState();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsSheetListExpandedChanged(bool value)
	{
		OnPropertyChanged("IsSheetListStretching");
	}
}
