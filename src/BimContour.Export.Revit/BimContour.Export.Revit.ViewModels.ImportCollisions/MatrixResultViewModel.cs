using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using BimContour.Export.Domain.Selector;
using BimContour.Export.Revit.Dtos.Analysis;
using BimContour.Export.Revit.Dtos.Analysis.MatrixColissionDto;
using BimContour.Export.Revit.Enums;
using BimContour.Export.Revit.ExternalEvents;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models;
using BimContour.Export.Revit.Models.AnalysisTree;
using BimContour.Export.Revit.Models.AnalysisTree.MatrixCollision;
using BimContour.Export.Revit.Models.AnalysisTree.Models;
using BimContour.Export.Revit.Models.CheckInfo;
using BimContour.Export.Revit.Models.Filtres;
using BimContour.Export.Revit.Models.Tree;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.Utils;
using BimContour.Export.Revit.Utils.CheckInfo;
using BimContour.Export.Revit.Utils.Mvvm;
using BimContour.Export.Revit.ViewModels.CheckInfo;
using BimContour.Export.Revit.Views;
using Newtonsoft.Json;
using Revit.Async;

namespace BimContour.Export.Revit.ViewModels.ImportCollisions;

public class MatrixResultViewModel : ViewModelBase
{
	private Color _greenColor = new Color(0, byte.MaxValue, 0);

	private Color _redColor = new Color(byte.MaxValue, 0, 0);

	private Color _yellowColor = new Color(byte.MaxValue, byte.MaxValue, 0);

	public static Guid _bimcontourAppGuid = new Guid("8FC4A28D-7CDA-4B7D-9D6B-80BA4C9970AA");

	public static Guid _schemaGuid = new Guid("A2E3DDFD-8E03-4888-B4FB-7816BF2521B9");

	private readonly string _directoryPath;

	private bool _saveStatusEnable;

	private List<CheckedConflict> _checkedConflict;

	private List<RevitLinkInstance> _linkInstances;

	private ISelector _selector;

	private bool _isAdmin;

	private BtcAnalysisResultDto _analysis;

	private string _analysisModelName = string.Empty;

	private string _projectNameAndVersion = string.Empty;

	private double _boxDimension = 1000.0;

	private bool _isProcessing;

	private XYZ pointConflict;

	private StatusModel _selectedStatus;

	private FindingModel _selectedFinding;

	private Document _document;

	private string _projectName;

	public ICommand SelectAnalisysCommand => new RelayCommand((object o) =>
	{
		if (!AuthManager.Instance.FetchProjects())
		{
			MessageBox.Show(LocalizationManager.Instance.Localize("GetProjectsNotPossible") as string);
		}
		else
		{
			string docTitle = DocTitle.Get(Document);
			SelectAnalysisResult selectAnalysisResult = new SelectAnalysisResult();
			SelectAnalysisResultViewModel selectAnalysisResultViewModel = (SelectAnalysisResultViewModel)(selectAnalysisResult.DataContext = new SelectAnalysisResultViewModel(selectAnalysisResult, docTitle, Document));
			selectAnalysisResult.ShowDialog();
			if ((selectAnalysisResultViewModel.SelectedAnalysis != null || selectAnalysisResultViewModel.SelectedModel != null) && selectAnalysisResult.DialogResult.HasValue && selectAnalysisResult.DialogResult.Value)
			{
				if (selectAnalysisResultViewModel.SelectedAnalysis.Trees.CollisionMatrixResults == null || selectAnalysisResultViewModel.SelectedAnalysis.Trees.CollisionMatrixResults.Count == 0)
				{
					MessageBox.Show(LocalizationManager.Instance.Localize("AnalysisContainsErrorOrMissingMatrixResults") as string);
				}
				else
				{
					ModelMappings = selectAnalysisResultViewModel.ModelMappings.ToList();
					Analysis = selectAnalysisResultViewModel.SelectedAnalysis;
					ProjectName = selectAnalysisResultViewModel.SelectedProject.Name;
					AnalysisModelName = selectAnalysisResultViewModel.SelectedModel?.Name;
					if (Analysis.ChildAnalyzes == null || Analysis.ChildAnalyzes.Count == 0)
					{
						ProjectNameAndVersion = $"{ProjectName} V{Analysis.MetaModelVersionIndex}.{Analysis.Version}";
					}
					else
					{
						ProjectNameAndVersion = ProjectName + " V" + Analysis.Version;
					}
				}
			}
		}
	});

	public ICommand SetInstancesStatusAsFalseCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			foreach (TreeNode selectedItem in treeList.SelectedItems)
			{
				GetConflictsByTreeItem(selectedItem.Tag).ToList().ForEach((CollisionConflictTreeItem x) =>
				{
					x.IsChecked = false;
				});
			}
		}
	});

	public ICommand SetInstancesStatusAsTrueCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			foreach (TreeNode selectedItem in treeList.SelectedItems)
			{
				GetConflictsByTreeItem(selectedItem.Tag).ToList().ForEach((CollisionConflictTreeItem x) =>
				{
					x.IsChecked = true;
				});
			}
		}
	});

	public ICommand SaveStatusInstanceTreeItemsCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList)
		{
			_saveStatusEnable = false;
			List<CollisionConflictTreeItem> list = new List<CollisionConflictTreeItem>();
			foreach (TreeItem child in Tree.Tree.Children)
			{
				list.AddRange(GetConflictsByTreeItem(child));
			}
			List<CheckedConflict> list2 = new List<CheckedConflict>();
			list2.AddRange(list.Select((CollisionConflictTreeItem conflict) => new CheckedConflict
			{
				ConflictName = conflict.Name,
				RootName = conflict.RootName,
				GroupName = conflict.GroupName,
				IsChecked = conflict.IsChecked
			}));
			if (!Directory.Exists(_directoryPath))
			{
				Directory.CreateDirectory(_directoryPath);
			}
			string path = Path.Combine(_directoryPath, $"{Analysis.Id}.json");
			if (!File.Exists(path))
			{
				using (File.Create(path))
				{
				}
			}
			using (StreamWriter textWriter = File.CreateText(path))
			{
				new JsonSerializer().Serialize(textWriter, list2);
			}
			OnFilterChanged();
		}
	}, (object _) => _saveStatusEnable);

	public ICommand LeftDoubleClickCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			if ((treeList.SelectedItem as TreeNode).Tag is CollisionConflictTreeItem collisionConflictTreeItem)
			{
				if (Document.ActiveView is View3D)
				{
					List<(ElementId, Document, RevitLinkInstance, XYZ)> list = new List<(ElementId, Document, RevitLinkInstance, XYZ)>();
					foreach (CollisionElementTreeItem child in collisionConflictTreeItem.Children)
					{
						if (!child.RefreshPresence())
						{
							MessageBox.Show(LocalizationManager.Instance.Localize("ConflictTrimmingIsNotPossible") as string);
							return;
						}
						list.Add((child.ElementId, child.Document, child.LinkInstance, collisionConflictTreeItem.Point));
					}
					list.AddRange(GetDirectShapeForElements(collisionConflictTreeItem.Children));
					if (list.Count >= 2)
					{
						TrimElements((list, _selector), collisionConflictTreeItem.Point);
					}
				}
			}
			else if ((treeList.SelectedItem as TreeNode).Tag is CollisionElementTreeItem collisionElementTreeItem2)
			{
				if (!collisionElementTreeItem2.RefreshPresence())
				{
					MessageBox.Show(LocalizationManager.Instance.Localize("ElementSelectionIsNotPossible") as string);
				}
				else
				{
					SelectElements((new List<(ElementId, Document, RevitLinkInstance)> { (collisionElementTreeItem2.ElementId, collisionElementTreeItem2.Document, collisionElementTreeItem2.LinkInstance) }, _selector));
				}
			}
		}
	});

	public ICommand SelectForSelectedTreeItems => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			List<CollisionElementTreeItem> list = new List<CollisionElementTreeItem>();
			foreach (TreeNode selectedItem in treeList.SelectedItems)
			{
				foreach (CollisionElementTreeItem item2 in (from x in GetElementsByTreeItem(selectedItem.Tag)
					where x.RefreshPresence()
					select x).ToList())
				{
					list.Add(item2);
				}
			}
			if (list.Count != 0)
			{
				List<(ElementId, Document, RevitLinkInstance)> item = list.Select((CollisionElementTreeItem el) => (ElementId: el.ElementId, Document: el.Document, LinkInstance: el.LinkInstance)).ToList();
				SelectElements((item, _selector));
			}
		}
	});

	public ICommand ShowCheckInfoCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList && treeList.SelectedItems.Count != 0)
		{
			List<TreeNode> selectedNodes = treeList.SelectedItems.Cast<TreeNode>().ToList();
			List<string> list = UserAttributes?.Select((UserAttributeModel a) => a.Name).ToList() ?? new List<string>();
			TreeModel treeModel = CheckInfoTreeBuilder.BuildFromCollisionSelection(selectedNodes, list);
			if (treeModel.Tree.Children.Count != 0)
			{
				CheckInfoWindow.ShowModeless(new CheckInfoViewModel(CheckInfoMode.Collision, treeModel, list, Document, _selector, (ICollection<(ElementId, Document, RevitLinkInstance)> infos, ISelector selector) =>
				{
					SelectElements((infos, selector));
				}, (ICollection<(ElementId, Document, RevitLinkInstance, XYZ)> infos, ISelector selector, XYZ point) =>
				{
					TrimElements((infos, selector), point);
				}));
			}
		}
	});

	public ICommand TrimConflictCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			if (!(Document.ActiveView is View3D))
			{
				MessageBox.Show(LocalizationManager.Instance.Localize("Only3DView") as string);
			}
			else if (treeList.SelectedItems.Count != 1)
			{
				MessageBox.Show(LocalizationManager.Instance.Localize("SingleConflictRequired") as string);
			}
			else if (treeList.SelectedItems[0] is TreeNode treeNode && !(treeNode.Tag is CollisionConflictTreeItem))
			{
				MessageBox.Show(LocalizationManager.Instance.Localize("ConflictOnlySelection") as string);
			}
			else
			{
				CollisionConflictTreeItem collisionConflictTreeItem = (treeList.SelectedItems[0] as TreeNode).Tag as CollisionConflictTreeItem;
				if (!collisionConflictTreeItem.Children.All((TreeItem el) => (el as CollisionElementTreeItem).RefreshPresence()))
				{
					MessageBox.Show(LocalizationManager.Instance.Localize("AllConflictElementsNeeded") as string);
				}
				else
				{
					List<(ElementId, Document, RevitLinkInstance, XYZ)> list = new List<(ElementId, Document, RevitLinkInstance, XYZ)>();
					foreach (CollisionElementTreeItem child in collisionConflictTreeItem.Children)
					{
						list.Add((child.ElementId, child.Document, child.LinkInstance, collisionConflictTreeItem.Point));
					}
					TrimElements((list, _selector), collisionConflictTreeItem.Point);
				}
			}
		}
	});

	public ICommand TrimConflictByPointCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			if (!(Document.ActiveView is View3D))
			{
				MessageBox.Show(LocalizationManager.Instance.Localize("Only3DView") as string);
			}
			else if (treeList.SelectedItems.Count != 1)
			{
				MessageBox.Show(LocalizationManager.Instance.Localize("SingleConflictRequired") as string);
			}
			else if (treeList.SelectedItems[0] is TreeNode treeNode && !(treeNode.Tag is CollisionConflictTreeItem))
			{
				MessageBox.Show(LocalizationManager.Instance.Localize("ConflictOnlySelection") as string);
			}
			else
			{
				CollisionConflictTreeItem collisionConflictTreeItem = (treeList.SelectedItems[0] as TreeNode).Tag as CollisionConflictTreeItem;
				if (!collisionConflictTreeItem.Children.All((TreeItem el) => (el as CollisionElementTreeItem).RefreshPresence()))
				{
					MessageBox.Show(LocalizationManager.Instance.Localize("AllConflictElementsNeeded") as string);
				}
				else
				{
					TrimViewByConflictPoint(BoxDimension, collisionConflictTreeItem.Point);
				}
			}
		}
	});

	public ICommand DeleteAllDirectShapesCommand => new RelayCommand((object o) =>
	{
		List<Element> collisionDirectShapes = GetCollisionDirectShapes();
		DeleteDirectShapes(collisionDirectShapes.Select((Element ds) => ds.Id).ToList());
	});

	public ICommand DeleteDirectShapesForSelectedCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			List<Element> collisionDirectShapes = GetCollisionDirectShapes();
			HashSet<ElementId> hashSet = new HashSet<ElementId>();
			foreach (TreeNode selectedItem in treeList.SelectedItems)
			{
				foreach (CollisionElementTreeItem item in (from el in GetElementsByTreeItem(selectedItem.Tag)
					where el.RefreshPresence() && el.IsVisible
					select el).ToList())
				{
					foreach (Element item2 in collisionDirectShapes)
					{
						if (item.IsMatchWithDirectShape(item2))
						{
							hashSet.Add(item2.Id);
						}
					}
				}
			}
			DeleteDirectShapes(hashSet.ToList());
		}
	});

	public ICommand CreateDirectShapesForSelectedCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			List<Element> collisionDirectShapes = GetCollisionDirectShapes();
			if (!(Document.ActiveView is View3D))
			{
				MessageBox.Show(LocalizationManager.Instance.Localize("Only3DView") as string);
			}
			else
			{
				Dictionary<CollisionElementTreeItem, HashSet<int>> dictionary = new Dictionary<CollisionElementTreeItem, HashSet<int>>();
				foreach (TreeNode selectedItem in treeList.SelectedItems)
				{
					foreach (CollisionConflictTreeItem item in GetConflictsByTreeItem(selectedItem.Tag))
					{
						CollisionElementTreeItem firstElementTreeItem = item.Children[0] as CollisionElementTreeItem;
						if (firstElementTreeItem.RefreshPresence() && !collisionDirectShapes.Any((Element ds) => firstElementTreeItem.IsMatchWithDirectShape(ds)) && firstElementTreeItem.Element != null)
						{
							if (dictionary.ContainsKey(firstElementTreeItem))
							{
								dictionary[firstElementTreeItem].Add(1);
							}
							else
							{
								dictionary[firstElementTreeItem] = new HashSet<int> { 1 };
							}
						}
						CollisionElementTreeItem secondElementTreeItem = item.Children[1] as CollisionElementTreeItem;
						if (secondElementTreeItem.RefreshPresence() && !collisionDirectShapes.Any((Element ds) => secondElementTreeItem.IsMatchWithDirectShape(ds)) && secondElementTreeItem.Element != null)
						{
							if (dictionary.ContainsKey(secondElementTreeItem))
							{
								dictionary[secondElementTreeItem].Add(2);
							}
							else
							{
								dictionary[secondElementTreeItem] = new HashSet<int> { 2 };
							}
						}
					}
				}
				List<(CollisionElementTreeItem, Color)> elementsWithColor = GetElementsWithColor(dictionary);
				if (dictionary.Count == 0)
				{
					MessageBox.Show(LocalizationManager.Instance.Localize("NoValidConflicts") as string);
				}
				else
				{
					CreateDirectShapes(elementsWithColor);
				}
			}
		}
	});

	public ICommand ApplyFilterToCurrentViewCommand => new RelayCommand((object o) =>
	{
		ApplyFilterToCurrentView();
	});

	public ICommand RemoveFilterToCurrentViewCommand => new RelayCommand((object o) =>
	{
		RemoveFilterToCurrentView();
	});

	public bool IsAdmin
	{
		get
		{
			return _isAdmin;
		}
		set
		{
			_isAdmin = value;
			OnPropertyChanged("IsAdmin");
		}
	}

	public List<ModelMapping> ModelMappings { get; set; } = new List<ModelMapping>();

	public TreeModel Tree { get; set; }

	public List<StatusModel> Statuses { get; set; } = new List<StatusModel>();

	public ObservableCollection<LevelModel> LevelModels { get; set; } = new ObservableCollection<LevelModel>();

	public ObservableCollection<UserAttributeModel> UserAttributes { get; set; } = new ObservableCollection<UserAttributeModel>();

	public ObservableCollection<SetModel> FirstSets { get; set; } = new ObservableCollection<SetModel>();

	public ObservableCollection<SetModel> SecondSets { get; set; } = new ObservableCollection<SetModel>();

	public ObservableCollection<CommentModel> Comments { get; set; } = new ObservableCollection<CommentModel>();

	public ObservableCollection<CollisionTypeModel> CollisionTypes { get; set; } = new ObservableCollection<CollisionTypeModel>();

	public ObservableCollection<IntersectionTypeModel> IntersectionTypes { get; set; } = new ObservableCollection<IntersectionTypeModel>();

	public List<FindingModel> Findings { get; set; } = new List<FindingModel>();

	public BtcAnalysisResultDto Analysis
	{
		get
		{
			return _analysis;
		}
		set
		{
			_analysis = value;
			LoadCommonLib();
			SetTreeItems(_analysis);
			OnPropertyChanged("Analysis");
		}
	}

	public string AnalysisModelName
	{
		get
		{
			return _analysisModelName;
		}
		set
		{
			_analysisModelName = value;
			OnPropertyChanged("AnalysisModelName");
		}
	}

	public string ProjectNameAndVersion
	{
		get
		{
			return _projectNameAndVersion;
		}
		set
		{
			_projectNameAndVersion = value;
			OnPropertyChanged("ProjectNameAndVersion");
		}
	}

	public double BoxDimension
	{
		get
		{
			return _boxDimension;
		}
		set
		{
			_boxDimension = value;
			OnPropertyChanged("BoxDimension");
		}
	}

	public bool IsProcessing
	{
		get
		{
			return _isProcessing;
		}
		set
		{
			_isProcessing = value;
			OnPropertyChanged("IsProcessing");
		}
	}

	public XYZ PointConflict
	{
		get
		{
			return pointConflict;
		}
		set
		{
			pointConflict = value;
			OnPropertyChanged("PointConflict");
		}
	}

	public StatusModel SelectedStatus
	{
		get
		{
			return _selectedStatus;
		}
		set
		{
			_selectedStatus = value;
			OnPropertyChanged("SelectedStatus");
			OnFilterChanged();
		}
	}

	public FindingModel SelectedFinding
	{
		get
		{
			return _selectedFinding;
		}
		set
		{
			_selectedFinding = value;
			OnPropertyChanged("SelectedFinding");
			OnFilterChanged();
		}
	}

	public Document Document
	{
		get
		{
			return _document;
		}
		set
		{
			_document = value;
		}
	}

	public string ProjectName
	{
		get
		{
			return _projectName;
		}
		set
		{
			_projectName = value;
			OnPropertyChanged("ProjectName");
		}
	}

	private List<(ElementId, Document, RevitLinkInstance, XYZ)> GetDirectShapeForElements(ObservableCollection<TreeItem> collisionElements)
	{
		List<Element> collisionDirectShapes = GetCollisionDirectShapes();
		List<(ElementId, Document, RevitLinkInstance, XYZ)> list = new List<(ElementId, Document, RevitLinkInstance, XYZ)>();
		foreach (CollisionElementTreeItem collisionElement in collisionElements)
		{
			foreach (Element item in collisionDirectShapes)
			{
				if (collisionElement.IsMatchWithDirectShape(item))
				{
					list.Add((item.Id, _document, null, new XYZ(0.0, 0.0, 0.0)));
				}
			}
		}
		return list;
	}

	private List<Element> GetCollisionDirectShapes()
	{
		ICollection<Element> collection = new FilteredElementCollector(Document).OfClass(typeof(DirectShape)).ToElements();
		Schema schema = Schema.Lookup(_schemaGuid);
		List<Element> list = new List<Element>();
		if (schema != null)
		{
			foreach (Element item in collection)
			{
				if (item.GetEntity(schema).IsValid())
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private async void DeleteDirectShapes(List<ElementId> directShapesIds)
	{
		await RevitTask.RaiseGlobal<DeleteDirectShapesExternalEvent, List<ElementId>, bool>(directShapesIds);
	}

	private List<(CollisionElementTreeItem, Color)> GetElementsWithColor(Dictionary<CollisionElementTreeItem, HashSet<int>> elementsWithIndexes)
	{
		List<(CollisionElementTreeItem, Color)> list = new List<(CollisionElementTreeItem, Color)>();
		foreach (KeyValuePair<CollisionElementTreeItem, HashSet<int>> elementsWithIndex in elementsWithIndexes)
		{
			if (elementsWithIndex.Value.Count == 1)
			{
				if (elementsWithIndex.Value.First() == 1)
				{
					list.Add((elementsWithIndex.Key, _greenColor));
				}
				else
				{
					list.Add((elementsWithIndex.Key, _redColor));
				}
			}
			else
			{
				list.Add((elementsWithIndex.Key, _yellowColor));
			}
		}
		return list;
	}

	private async void CreateDirectShapes(List<(CollisionElementTreeItem, Color)> elementsWithColor)
	{
		await RevitTask.RaiseGlobal<CreateDirectShapesExternalEvent, List<(Element, Color, RevitLinkInstance)>, bool>(elementsWithColor.Select(((CollisionElementTreeItem, Color) el) => (Element: el.Item1.Element, el.Item2, LinkInstance: el.Item1.LinkInstance)).ToList());
	}

	private async void ApplyFilterToCurrentView()
	{
		await RevitTask.RaiseGlobal<ApplyFilterToViewExternalEvent, object, bool>(2);
	}

	private async void RemoveFilterToCurrentView()
	{
		await RevitTask.RaiseGlobal<RemoveFilterToViewExternalEvent, object, bool>(2);
	}

	private async void TrimElements((ICollection<(ElementId, Document, RevitLinkInstance, XYZ)>, ISelector) elementInfos, XYZ pointConflict)
	{
		PointConflict = pointConflict;
		await RevitTask.RaiseGlobal<TrimElementsExternalEvent, (ICollection<(ElementId, Document, RevitLinkInstance, XYZ)>, ISelector), bool>(elementInfos);
	}

	private async void SelectElements((ICollection<(ElementId, Document, RevitLinkInstance)>, ISelector) elementInfos)
	{
		await RevitTask.RaiseGlobal<SelectElementsExternalEvent, (ICollection<(ElementId, Document, RevitLinkInstance)>, ISelector), bool>(elementInfos);
	}

	public async void TrimViewByConflictPoint(double boxDimension, XYZ point)
	{
		if (!IsProcessing)
		{
			PointConflict = point;
			IsProcessing = true;
			await RevitTask.RaiseGlobal<TrimBySizeExternalEvent, (double, XYZ), bool>((boxDimension, point));
			IsProcessing = false;
		}
	}

	public MatrixResultViewModel()
	{
		_isAdmin = AuthManager.Instance.IsAdmin;
		RevitTask.Initialize();
		RevitTask.RegisterGlobal(new TrimElementsExternalEvent());
		RevitTask.RegisterGlobal(new SelectElementsExternalEvent());
		RevitTask.RegisterGlobal(new TrimBySizeExternalEvent());
		RevitTask.RegisterGlobal(new ApplyFilterToViewExternalEvent());
		RevitTask.RegisterGlobal(new RemoveFilterToViewExternalEvent());
		RevitTask.RegisterGlobal(new CreateDirectShapesExternalEvent());
		RevitTask.RegisterGlobal(new DeleteDirectShapesExternalEvent());
		SetStatuses();
		_directoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BimContourCore", "Revit", "MatrixResult");
	}

	private void LoadCommonLib()
	{
		if (Activator.CreateInstance(RevitCommonAssemblyLoader.LoadForRevitVersion(Assembly.GetAssembly(GetType()), Document.Application.VersionNumber).GetTypes().FirstOrDefault((Type f) => f.Name == "Selector" && f.IsClass)) is ISelector selector)
		{
			_selector = selector;
		}
	}

	private void SetTreeItems(BtcAnalysisResultDto analysis)
	{
		_checkedConflict = GetStatusConflictTreeItems(analysis);
		Dictionary<string, HashSet<string>> userAttributes = new Dictionary<string, HashSet<string>>();
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<string> hashSet2 = new HashSet<string>();
		HashSet<string> hashSet3 = new HashSet<string> { string.Empty };
		TreeModel treeModel = new TreeModel();
		List<CollisionMatrixResultDto> list = new List<CollisionMatrixResultDto>();
		List<CollisionMatrixResultDto> collisionMatrixResultsWithComments = GetCollisionMatrixResultsWithComments(analysis.Id);
		if (collisionMatrixResultsWithComments != null)
		{
			analysis.Trees.CollisionMatrixResults = collisionMatrixResultsWithComments;
		}
		foreach (CollisionMatrixResultDto collisionMatrixResult in analysis.Trees.CollisionMatrixResults)
		{
			list.Add(collisionMatrixResult);
		}
		_linkInstances = (from RevitLinkInstance link in new FilteredElementCollector(Document).OfClass(typeof(RevitLinkInstance))
			where link.GetLinkDocument() != null
			select link).ToList();
		string arg = LocalizationManager.Instance.Localize("Conflict") as string;
		foreach (CollisionMatrixResultDto item in list)
		{
			CollisionMatrixRootTreeItem collisionMatrixRootTreeItem = new CollisionMatrixRootTreeItem(item.Name);
			if (item.CollisionGroupResults == null)
			{
				continue;
			}
			foreach (CollisionGroupResultDto collisionGroupResult in item.CollisionGroupResults)
			{
				hashSet.Add(collisionGroupResult.FirstSetName);
				hashSet2.Add(collisionGroupResult.SecondSetName);
				CollisionGroupTreeItem collisionGroupTreeItem = new CollisionGroupTreeItem(collisionGroupResult, item.Name);
				double gap = collisionGroupResult.CollisionOptions.Gap;
				for (int num = 0; num < collisionGroupResult.CollisionPairResults.Count; num++)
				{
					CollisionPairResultDto collisionPairResultDto = collisionGroupResult.CollisionPairResults[num];
					CollisionConflictTreeItem collisionConflictTreeItem = new CollisionConflictTreeItem($"{num + 1} {arg}", collisionGroupResult.GroupName, item.Name, collisionPairResultDto, collisionGroupTreeItem, gap, Document);
					bool flag = IsElementChecked(collisionConflictTreeItem);
					collisionConflictTreeItem.ChangeChecked += OnTreeItemStatusCheckedChange;
					collisionConflictTreeItem.IsChecked = flag;
					collisionConflictTreeItem.Children.Add(new CollisionElementTreeItem(collisionPairResultDto.First, Document, collisionGroupTreeItem, gap, ModelMappings, _linkInstances, collisionPairResultDto, flag));
					collisionConflictTreeItem.Children.Add(new CollisionElementTreeItem(collisionPairResultDto.Second, Document, collisionGroupTreeItem, gap, ModelMappings, _linkInstances, collisionPairResultDto, flag));
					collisionConflictTreeItem.RefreshExtendedToolTip(collisionGroupTreeItem);
					collisionGroupTreeItem.Children.Add(collisionConflictTreeItem);
					if (collisionPairResultDto.Comment != null)
					{
						hashSet3.Add(collisionPairResultDto.Comment);
					}
					DefineUserAttributes(userAttributes, collisionPairResultDto);
				}
				collisionMatrixRootTreeItem.Children.Add(collisionGroupTreeItem);
			}
			treeModel.Tree.Children.Add(collisionMatrixRootTreeItem);
		}
		Tree = treeModel;
		UserAttributes = GetUserAttributeModels(userAttributes);
		FirstSets = new ObservableCollection<SetModel>(hashSet.Select((string name) => new SetModel(this, name)));
		SecondSets = new ObservableCollection<SetModel>(hashSet2.Select((string name) => new SetModel(this, name)));
		Comments = new ObservableCollection<CommentModel>(hashSet3.Select((string value) => new CommentModel(this, value)));
		DefineLevelModels(Document);
		OnPropertyChanged("Tree");
		OnPropertyChanged("UserAttributes");
		OnPropertyChanged("FirstSets");
		OnPropertyChanged("SecondSets");
		OnPropertyChanged("Comments");
		OnFilterChanged();
	}

	private ObservableCollection<UserAttributeModel> GetUserAttributeModels(Dictionary<string, HashSet<string>> userAttributes)
	{
		ObservableCollection<UserAttributeModel> observableCollection = new ObservableCollection<UserAttributeModel>();
		foreach (string item in userAttributes.Keys.OrderBy((string name) => name).ToList())
		{
			userAttributes[item].Add(string.Empty);
			observableCollection.Add(new UserAttributeModel(this, item, userAttributes[item].ToList()));
		}
		return observableCollection;
	}

	private void DefineUserAttributes(Dictionary<string, HashSet<string>> userAttributes, CollisionPairResultDto collisionPairResult)
	{
		AddUserAttributes(userAttributes, collisionPairResult.First?.UserAttributes);
		AddUserAttributes(userAttributes, collisionPairResult.Second?.UserAttributes);
	}

	private static void AddUserAttributes(Dictionary<string, HashSet<string>> userAttributes, List<UserAttributeDto> attributes)
	{
		if (attributes == null)
		{
			return;
		}
		foreach (UserAttributeDto attribute in attributes)
		{
			if (!string.IsNullOrEmpty(attribute?.Name))
			{
				string item = attribute.Value ?? string.Empty;
				if (!userAttributes.TryGetValue(attribute.Name, out var value))
				{
					value = new HashSet<string>();
					userAttributes[attribute.Name] = value;
				}
				value.Add(item);
			}
		}
	}

	private List<CollisionMatrixResultDto> GetCollisionMatrixResultsWithComments(Guid id)
	{
		try
		{
			using HttpClient httpClient = new HttpClient();
			AuthManager.Instance.SetAuthorization(httpClient);
			HttpResponseMessage result = httpClient.GetAsync($"{BimContourCoreUrls.Instance.GetProjectControlServer()}/api/app/collisionMatrixResult/{id}").GetAwaiter().GetResult();
			if (!result.IsSuccessStatusCode)
			{
				throw new Exception($"Ошибка запроса: {result.StatusCode} - {result.ReasonPhrase}");
			}
			using MemoryStream stream = new MemoryStream(result.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult());
			using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
			return JsonConvert.DeserializeObject<List<CollisionMatrixResultDto>>(streamReader.ReadToEnd());
		}
		catch
		{
			return null;
		}
	}

	private void DefineLevelModels(Document doc)
	{
		LevelModels.Clear();
		List<(HashSet<ElementId>, Document)> list = new List<(HashSet<ElementId>, Document)>();
		foreach (TreeItem child in Tree.Tree.Children)
		{
			foreach (IGrouping<string, CollisionElementTreeItem> item2 in from el in GetElementsByTreeItem(child)
				where el.ElementIsFound
				group el by el.Document.Title)
			{
				Document document = item2.First().Document;
				List<CollisionElementTreeItem> list2 = item2.ToList();
				HashSet<ElementId> hashSet = new HashSet<ElementId>();
				foreach (CollisionElementTreeItem item3 in list2)
				{
					if (item3.LevelId != ElementId.InvalidElementId)
					{
						hashSet.Add(item3.Level.Id);
					}
				}
				list.Add((hashSet, document));
			}
		}
		foreach (var (source, document2) in list)
		{
			foreach (Level level in (from Level level2 in source.Select(document2.GetElement)
				orderby level2.Elevation
				select level2).ToList())
			{
				int num = LevelModels.FindIndex((LevelModel levelModel2) => levelModel2.Name == level.Name && levelModel2.Elevation == level.Elevation);
				if (num == -1)
				{
					LevelModel item = new LevelModel(this, document2, level);
					LevelModels.Add(item);
					continue;
				}
				LevelModel levelModel = LevelModels[num];
				if (!levelModel.ToolTip.Contains(document2.Title))
				{
					levelModel.ToolTip.Add(document2.Title);
				}
			}
		}
		LevelModels = new ObservableCollection<LevelModel>(LevelModels.OrderBy((LevelModel l) => l.Elevation).ToList());
		LevelModels.Add(new LevelModel(this));
		OnPropertyChanged("LevelModels");
	}

	private void SetStatuses()
	{
		string name = LocalizationManager.Instance.Localize("All") as string;
		string name2 = LocalizationManager.Instance.Localize("Processed") as string;
		string name3 = LocalizationManager.Instance.Localize("NotProcessed") as string;
		Statuses.Add(new StatusModel
		{
			Name = name,
			Status = CheckedStatus.None
		});
		Statuses.Add(new StatusModel
		{
			Name = name2,
			Status = CheckedStatus.Checked
		});
		Statuses.Add(new StatusModel
		{
			Name = name3,
			Status = CheckedStatus.NoChecked
		});
		SelectedStatus = Statuses.First();
		OnPropertyChanged("Statuses");
		OnPropertyChanged("SelectedStatus");
		string name4 = LocalizationManager.Instance.Localize("Found") as string;
		string name5 = LocalizationManager.Instance.Localize("NotFound") as string;
		Findings.Add(new FindingModel
		{
			Name = name,
			Status = FindingStatus.All
		});
		Findings.Add(new FindingModel
		{
			Name = name4,
			Status = FindingStatus.IsFound
		});
		Findings.Add(new FindingModel
		{
			Name = name5,
			Status = FindingStatus.IsNoFound
		});
		SelectedFinding = Findings.First();
		OnPropertyChanged("Findings");
		OnPropertyChanged("SelectedFinding");
		string name6 = LocalizationManager.Instance.Localize("Intersection") as string;
		string name7 = LocalizationManager.Instance.Localize("Projection") as string;
		CollisionTypes.Add(new CollisionTypeModel(this, name6));
		CollisionTypes.Add(new CollisionTypeModel(this, name7));
		OnPropertyChanged("CollisionTypes");
		string name8 = LocalizationManager.Instance.Localize("ByIntersection") as string;
		string name9 = LocalizationManager.Instance.Localize("ByVolumeNew") as string;
		string name10 = LocalizationManager.Instance.Localize("IntersectionMinimumDistance") as string;
		string name11 = LocalizationManager.Instance.Localize("ByXOYProjection") as string;
		string name12 = LocalizationManager.Instance.Localize("ByVolume") as string;
		IntersectionTypes.Add(new IntersectionTypeModel(this, name8));
		IntersectionTypes.Add(new IntersectionTypeModel(this, name9));
		IntersectionTypes.Add(new IntersectionTypeModel(this, name10));
		IntersectionTypes.Add(new IntersectionTypeModel(this, name11));
		IntersectionTypes.Add(new IntersectionTypeModel(this, name12));
		OnPropertyChanged("IntersectionTypes");
	}

	private void SetAllItemVisible(IEnumerable<TreeItem> items, bool isVisible)
	{
		foreach (TreeItem item in items)
		{
			item.IsVisible = isVisible;
			if (item.Children.Count > 0)
			{
				SetAllItemVisible(item.Children, isVisible);
			}
		}
	}

	private void OnTreeItemStatusCheckedChange(object sender, EventArgs e)
	{
		if (!_saveStatusEnable)
		{
			_saveStatusEnable = true;
		}
	}

	public void OnFilterChanged()
	{
		if (Tree != null)
		{
			Tree.Tree.Visibility = System.Windows.Visibility.Visible;
			SetAllItemVisible(Tree.Tree.Children, isVisible: true);
			LevelFilter();
			UserAttributeFilter();
			CommentFilter();
			FirstSetNameFilter();
			SecondSetNameFilter();
			StatusFilter();
			IntersectionTypeFilter();
			CollisionTypeFilter();
			ElementFoundFilter();
			CountFilter();
			ReturnVisibleOneElementInConflicts();
		}
	}

	private void ReturnVisibleOneElementInConflicts()
	{
		foreach (TreeItem child in Tree.Tree.Children)
		{
			foreach (CollisionConflictTreeItem item in (from c in GetConflictsByTreeItem(child)
				where c.IsVisible
				select c).ToList())
			{
				List<TreeItem> list = item.Children.Where((TreeItem e) => !e.IsVisible).ToList();
				List<TreeItem> source = item.Children.Where((TreeItem e) => e.IsVisible).ToList();
				if (list.Any() && source.Any())
				{
					SetAllItemVisible(list, isVisible: true);
				}
			}
		}
	}

	private void IntersectionTypeFilter()
	{
		List<string> selectedCollisionTypes = (from t in IntersectionTypes
			where t.IsChecked
			select t.Name).ToList();
		foreach (TreeItem child in Tree.Tree.Children)
		{
			List<CollisionGroupTreeItem> items = (from g in GetGroupsByTreeItem(child)
				where g.IsVisible
				where !selectedCollisionTypes.Contains(g.IntersectionType)
				select g).ToList();
			SetAllItemVisible(items, isVisible: false);
		}
	}

	private void CollisionTypeFilter()
	{
		List<string> selectedCollisionTypes = (from t in CollisionTypes
			where t.IsChecked
			select t.Name).ToList();
		foreach (TreeItem child in Tree.Tree.Children)
		{
			List<CollisionGroupTreeItem> items = (from g in GetGroupsByTreeItem(child)
				where g.IsVisible
				where !selectedCollisionTypes.Contains(g.CollisionType)
				select g).ToList();
			SetAllItemVisible(items, isVisible: false);
		}
	}

	private void CountFilter()
	{
		if (Tree != null)
		{
			SetVisibleFromDown(Tree.Tree);
		}
	}

	private void SetVisibleFromDown(TreeItem parent)
	{
		foreach (TreeItem child in parent.Children)
		{
			SetVisibleFromDown(child);
		}
		if (!(parent is CollisionElementTreeItem) && ((parent.Children.Count > 0 && parent.Children.All((TreeItem child) => !child.IsVisible)) || parent.Children.Count == 0))
		{
			parent.IsVisible = false;
		}
	}

	private void ElementFoundFilter()
	{
		if (SelectedFinding.Status == FindingStatus.All)
		{
			return;
		}
		bool visible = SelectedFinding.Status == FindingStatus.IsFound;
		foreach (TreeItem child in Tree.Tree.Children)
		{
			List<CollisionElementTreeItem> items = GetElementsByTreeItem(child).Where((CollisionElementTreeItem x) =>
			{
				if (!x.IsVisible)
				{
					return false;
				}
				x.RefreshPresence();
				return x.ElementIsFound != visible;
			}).ToList();
			SetAllItemVisible(items, isVisible: false);
		}
	}

	private void StatusFilter()
	{
		if (SelectedStatus.Status == CheckedStatus.None)
		{
			return;
		}
		bool visible = SelectedStatus.Status == CheckedStatus.Checked;
		foreach (TreeItem child in Tree.Tree.Children)
		{
			IEnumerable<CollisionConflictTreeItem> items = from res in GetConflictsByTreeItem(child)
				where res.IsVisible && res.IsChecked != visible
				select res;
			SetAllItemVisible(items, isVisible: false);
		}
	}

	private void SecondSetNameFilter()
	{
		List<string> selectedSecondSetName = (from x in SecondSets
			where x.IsChecked
			select x.Name).ToList();
		foreach (TreeItem child in Tree.Tree.Children)
		{
			List<CollisionGroupTreeItem> items = (from x in GetGroupsByTreeItem(child)
				where x.IsVisible
				where !selectedSecondSetName.Contains(x.SecondSetName)
				select x).ToList();
			SetAllItemVisible(items, isVisible: false);
		}
	}

	private void FirstSetNameFilter()
	{
		List<string> selectedFirstSetName = (from x in FirstSets
			where x.IsChecked
			select x.Name).ToList();
		foreach (TreeItem child in Tree.Tree.Children)
		{
			List<CollisionGroupTreeItem> items = (from x in GetGroupsByTreeItem(child)
				where x.IsVisible
				where !selectedFirstSetName.Contains(x.FirstSetName)
				select x).ToList();
			SetAllItemVisible(items, isVisible: false);
		}
	}

	private void CommentFilter()
	{
		List<string> selectedComment = (from x in Comments
			where x.IsChecked
			select x.Value).ToList();
		foreach (TreeItem child in Tree.Tree.Children)
		{
			List<CollisionConflictTreeItem> items = (from x in GetConflictsByTreeItem(child)
				where x.IsVisible
				where !selectedComment.Contains(x.Comment)
				select x).ToList();
			SetAllItemVisible(items, isVisible: false);
		}
	}

	private void UserAttributeFilter()
	{
		Dictionary<string, HashSet<string>> selectedAttributes = (from attr in UserAttributes
			select (Name: attr.Name, (from v in attr.Values
				where v.IsChecked
				select v.Value ?? string.Empty).ToHashSet()) into attr
			where attr.Item2.Count > 0
			select attr).ToDictionary(((string Name, HashSet<string>) attr) => attr.Name, ((string Name, HashSet<string>) attr) => attr.Item2);
		if (UserAttributes.Count == 0)
		{
			return;
		}
		foreach (TreeItem child in Tree.Tree.Children)
		{
			List<CollisionElementTreeItem> items = (from x in GetElementsByTreeItem(child)
				where x.IsVisible
				where !ElementMatchesUserAttributeFilter(x, selectedAttributes)
				select x).ToList();
			SetAllItemVisible(items, isVisible: false);
		}
	}

	private static bool ElementMatchesUserAttributeFilter(CollisionElementTreeItem element, Dictionary<string, HashSet<string>> selectedAttributes)
	{
		List<UserAttribute> source = element.UserAttributes ?? new List<UserAttribute>();
		if (source.Any((UserAttribute ua) => selectedAttributes.TryGetValue(ua.Name, out var value) && value.Contains(ua.Value ?? string.Empty)))
		{
			return true;
		}
		foreach (KeyValuePair<string, HashSet<string>> pair in selectedAttributes)
		{
			if (pair.Value.Contains(string.Empty) && source.All((UserAttribute ua) => ua.Name != pair.Key))
			{
				return true;
			}
		}
		return false;
	}

	private void LevelFilter()
	{
		List<LevelModel> list = LevelModels.Where((LevelModel x) => x.IsChecked).ToList();
		foreach (TreeItem child in Tree.Tree.Children)
		{
			List<CollisionElementTreeItem> list2 = (from x in GetElementsByTreeItem(child)
				where x.IsVisible
				select x).ToList();
			List<CollisionElementTreeItem> list3 = new List<CollisionElementTreeItem>();
			foreach (CollisionElementTreeItem item in list2)
			{
				bool flag = false;
				foreach (LevelModel item2 in list)
				{
					if (item2.LevelId == -1)
					{
						if (item.LevelId == ElementId.InvalidElementId)
						{
							flag = true;
							break;
						}
					}
					else if (item2.Name == item.Level?.Name && item2.Elevation == item.Level?.Elevation)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list3.Add(item);
				}
			}
			SetAllItemVisible(list3, isVisible: false);
		}
	}

	private bool IsElementChecked(CollisionConflictTreeItem collisionConflictTreeItem)
	{
		return _checkedConflict.FirstOrDefault((CheckedConflict item) => item.GroupName == collisionConflictTreeItem.GroupName && item.ConflictName == collisionConflictTreeItem.Name && item.RootName == collisionConflictTreeItem.RootName)?.IsChecked ?? false;
	}

	private List<CheckedConflict> GetStatusConflictTreeItems(BtcAnalysisResultDto analysis)
	{
		if (!Directory.Exists(_directoryPath))
		{
			Directory.CreateDirectory(_directoryPath);
		}
		string path = Path.Combine(_directoryPath, $"{analysis.Id}.json");
		List<CheckedConflict> list = new List<CheckedConflict>();
		if (File.Exists(path))
		{
			using StreamReader reader = File.OpenText(path);
			if (new JsonSerializer().Deserialize(reader, typeof(List<CheckedConflict>)) is List<CheckedConflict> collection)
			{
				list.AddRange(collection);
			}
		}
		return list;
	}

	private List<CollisionElementTreeItem> GetElementsByTreeItem(object treeItem)
	{
		List<CollisionElementTreeItem> list = new List<CollisionElementTreeItem>();
		if (!(treeItem is CollisionMatrixRootTreeItem collisionMatrixRootTreeItem))
		{
			if (!(treeItem is CollisionGroupTreeItem collisionGroupTreeItem))
			{
				if (!(treeItem is CollisionConflictTreeItem collisionConflictTreeItem))
				{
					if (treeItem is CollisionElementTreeItem item)
					{
						list.Add(item);
					}
				}
				else
				{
					foreach (CollisionElementTreeItem child in collisionConflictTreeItem.Children)
					{
						list.Add(child);
					}
				}
			}
			else
			{
				foreach (CollisionConflictTreeItem child2 in collisionGroupTreeItem.Children)
				{
					list.AddRange(GetElementsByTreeItem(child2));
				}
			}
		}
		else
		{
			foreach (CollisionGroupTreeItem child3 in collisionMatrixRootTreeItem.Children)
			{
				list.AddRange(GetElementsByTreeItem(child3));
			}
		}
		return list;
	}

	private List<CollisionConflictTreeItem> GetConflictsByTreeItem(object treeItem)
	{
		List<CollisionConflictTreeItem> list = new List<CollisionConflictTreeItem>();
		if (!(treeItem is CollisionMatrixRootTreeItem collisionMatrixRootTreeItem))
		{
			if (!(treeItem is CollisionGroupTreeItem collisionGroupTreeItem))
			{
				if (treeItem is CollisionConflictTreeItem item)
				{
					list.Add(item);
				}
			}
			else
			{
				foreach (CollisionConflictTreeItem child in collisionGroupTreeItem.Children)
				{
					list.Add(child);
				}
			}
		}
		else
		{
			foreach (CollisionGroupTreeItem child2 in collisionMatrixRootTreeItem.Children)
			{
				foreach (CollisionConflictTreeItem child3 in child2.Children)
				{
					list.Add(child3);
				}
			}
		}
		return list;
	}

	private List<CollisionGroupTreeItem> GetGroupsByTreeItem(object treeItem)
	{
		List<CollisionGroupTreeItem> list = new List<CollisionGroupTreeItem>();
		if (!(treeItem is CollisionMatrixRootTreeItem collisionMatrixRootTreeItem))
		{
			if (treeItem is CollisionGroupTreeItem item)
			{
				list.Add(item);
			}
		}
		else
		{
			foreach (CollisionGroupTreeItem child in collisionMatrixRootTreeItem.Children)
			{
				list.Add(child);
			}
		}
		return list;
	}
}
