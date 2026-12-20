using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using BimContour.Export.Domain.Selector;
using BimContour.Export.Revit.Dtos.Analysis;
using BimContour.Export.Revit.Dtos.Analysis.ElementsTreeDto;
using BimContour.Export.Revit.Enums;
using BimContour.Export.Revit.ExternalEvents;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models;
using BimContour.Export.Revit.Models.AnalysisTree;
using BimContour.Export.Revit.Models.CheckInfo;
using BimContour.Export.Revit.Models.Tree;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.Utils;
using BimContour.Export.Revit.Utils.CheckInfo;
using BimContour.Export.Revit.Utils.Mvvm;
using BimContour.Export.Revit.ViewModels.CheckInfo;
using BimContour.Export.Revit.Views;
using Newtonsoft.Json;
using Revit.Async;

namespace BimContour.Export.Revit.ViewModels;

public class AnalysisResultViewModel : ViewModelBase
{
	private readonly string _directoryPath;

	private bool _saveStatusEanable;

	private Document _document;

	private BtcAnalysisResultDto _analisys;

	private string _projectName;

	private string _analisysModelName = string.Empty;

	private StatusModel _selectedStatus;

	private FindingModel _selectedFinding;

	private ISelector _selector;

	public TreeModel Tree { get; set; }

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

	public BtcAnalysisResultDto Analysis
	{
		get
		{
			return _analisys;
		}
		set
		{
			_analisys = value;
			LoadCommonLib();
			GetLevels(Document);
			SetTreeItems(_analisys);
			OnPropertyChanged("Analysis");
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

	public string AnalisysModelName
	{
		get
		{
			return _analisysModelName;
		}
		set
		{
			_analisysModelName = value;
			OnPropertyChanged("AnalisysModelName");
		}
	}

	public List<CategoryModel> CategoryModels { get; set; } = new List<CategoryModel>();

	public ObservableCollection<LevelModel> LevelModels { get; set; } = new ObservableCollection<LevelModel>();

	public List<TestQueryModel> TestQueryModels { get; set; } = new List<TestQueryModel>();

	public List<StatusModel> Statuses { get; set; } = new List<StatusModel>();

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

	public List<FindingModel> Findings { get; set; } = new List<FindingModel>();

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
			if (selectAnalysisResultViewModel.SelectedAnalysis != null || selectAnalysisResultViewModel.SelectedModel != null)
			{
				if (selectAnalysisResultViewModel.SelectedAnalysis.Trees.ElementsResultsTree == null)
				{
					MessageBox.Show("Анализ выполнен с ошибкой или в нём нет элементов.");
				}
				else if (selectAnalysisResult.DialogResult.HasValue && selectAnalysisResult.DialogResult.Value)
				{
					Analysis = selectAnalysisResultViewModel.SelectedAnalysis;
					ProjectName = selectAnalysisResultViewModel.SelectedProject.Name;
					AnalisysModelName = selectAnalysisResultViewModel.SelectedModel?.Name;
				}
			}
		}
	});

	public ICommand SelectTreeItemsCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			List<ElementId> list = new List<ElementId>();
			bool flag = false;
			foreach (TreeNode selectedItem in treeList.SelectedItems)
			{
				foreach (InstanceTreeItem item in GetAllInstancesByTreeItem(selectedItem.Tag))
				{
					bool elementIsFound = item.ElementIsFound;
					if (item.RefreshPresence(Document))
					{
						list.Add(item.ElementId);
					}
					else if (elementIsFound)
					{
						flag = true;
					}
				}
			}
			List<(ElementId, Document, RevitLinkInstance)> list2 = (from id in list.Distinct()
				select ((ElementId id, Document Document, RevitLinkInstance))(id: id, Document: Document, null)).ToList();
			if (list2.Count == 0)
			{
				if (flag)
				{
					MessageBox.Show(LocalizationManager.Instance.Localize("ElementSelectionIsNotPossible") as string);
				}
			}
			else
			{
				SelectElements((list2, _selector));
			}
		}
	});

	public ICommand ShowCheckInfoCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList && treeList.SelectedItems.Count != 0)
		{
			TreeModel treeModel = CheckInfoTreeBuilder.BuildFromAnalysisSelection(treeList.SelectedItems.Cast<TreeNode>().ToList(), Document);
			if (treeModel.Tree.Children.Count != 0)
			{
				CheckInfoWindow.ShowModeless(new CheckInfoViewModel(CheckInfoMode.Analysis, treeModel, Array.Empty<string>(), Document, _selector, (ICollection<(ElementId, Document, RevitLinkInstance)> infos, ISelector selector) =>
				{
					SelectElements((infos, selector));
				}));
			}
		}
	});

	public ICommand LeftDoubleClickCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			object tag = (treeList.SelectedItem as TreeNode).Tag;
			List<ElementId> list = new List<ElementId>();
			bool flag = false;
			foreach (InstanceTreeItem item in GetAllInstancesByTreeItem(tag))
			{
				bool elementIsFound = item.ElementIsFound;
				if (item.RefreshPresence(Document))
				{
					list.Add(item.ElementId);
				}
				else if (elementIsFound)
				{
					flag = true;
				}
			}
			List<(ElementId, Document, RevitLinkInstance)> list2 = (from id in list.Distinct()
				select ((ElementId id, Document Document, RevitLinkInstance))(id: id, Document: Document, null)).ToList();
			if (list2.Count == 0)
			{
				if (flag)
				{
					MessageBox.Show(LocalizationManager.Instance.Localize("ElementSelectionIsNotPossible") as string);
				}
			}
			else
			{
				SelectElements((list2, _selector));
			}
		}
	});

	public ICommand SaveStatusInstanceTreeItemsCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList tree)
		{
			_saveStatusEanable = false;
			IEnumerable<CheckedInstanceTreeItem> value = from x in GetInstanceTreeItems(tree)
				select new CheckedInstanceTreeItem
				{
					Name = x.Name,
					IsChecked = x.IsChecked
				};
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
				new JsonSerializer().Serialize(textWriter, value);
			}
			OnFilterChanged();
		}
	}, (object _) => _saveStatusEanable);

	public ICommand SetInstancesStatusAsTrueCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			List<InstanceTreeItem> list = new List<InstanceTreeItem>();
			foreach (TreeNode selectedItem in treeList.SelectedItems)
			{
				list.AddRange(GetAllInstancesByTreeItem(selectedItem.Tag));
			}
			list.ForEach((InstanceTreeItem x) =>
			{
				x.IsChecked = true;
			});
		}
	});

	public ICommand SetInstancesStatusAsFalseCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			List<InstanceTreeItem> list = new List<InstanceTreeItem>();
			foreach (TreeNode selectedItem in treeList.SelectedItems)
			{
				list.AddRange(GetAllInstancesByTreeItem(selectedItem.Tag));
			}
			list.ForEach((InstanceTreeItem x) =>
			{
				x.IsChecked = false;
			});
		}
	});

	public AnalysisResultViewModel()
	{
		RevitTask.Initialize();
		RevitTask.RegisterGlobal(new SelectElementsExternalEvent());
		SetStatuses();
		_directoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BimContourCore", "Revit", "ControlAnalysis");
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
	}

	private void SetTreeItems(BtcAnalysisResultDto analysis)
	{
		TreeModel tree = new TreeModel();
		List<TestQueryModel> testQueryNames = new List<TestQueryModel>();
		List<CheckedInstanceTreeItem> checkedInstances = GetStatusInstanceTreeItems(analysis);
		CategoryModels.Clear();
		analysis.Trees.ElementsResultsTree?.Where((ElementStatusElsTreeDto x) => x.Status == EvalTestStatus.NotAllTestsPassed).ToList().ForEach((ElementStatusElsTreeDto result) =>
		{
			result.CategoryGroups?.OrderBy((CategoryElsTreeDto x) => x.Name).ToList().ForEach((CategoryElsTreeDto category) =>
			{
				CategoryModels.Add(new CategoryModel(this, category.Name));
				CategoryTreeItem categoryItem = new CategoryTreeItem(category.Name, category.PositionsCount);
				category.TypeGroups?.OrderBy((TypeElsTreeDto x) => x.Name).ToList().ForEach((TypeElsTreeDto type) =>
				{
					TypeTreeItem typeItem = new TypeTreeItem($"{type.Name} ({type.Elements.Count})");
					type.Elements?.OrderBy((InstanceElsTreeDto x) => x.Name).ToList().ForEach((InstanceElsTreeDto element) =>
					{
						InstanceTreeItem instance = new InstanceTreeItem(element.Name, Document, element.Positions.Concat(element.IntermediatePositions).ToList());
						foreach (string testQueryName in instance.TestQueryNames)
						{
							if (!testQueryNames.Select((TestQueryModel x) => x.Name).Contains(testQueryName))
							{
								testQueryNames.Add(new TestQueryModel(this, testQueryName));
							}
						}
						instance.IsChecked = checkedInstances.Where((CheckedInstanceTreeItem x) => x.Name == instance.Name).FirstOrDefault()?.IsChecked ?? false;
						instance.ChangeChecked += OnInstanceStatusCheckedChange;
						typeItem.Children.Add(instance);
					});
					categoryItem.Children.Add(typeItem);
				});
				tree.Tree.Children.Add(categoryItem);
			});
		});
		Tree = tree;
		TestQueryModels = testQueryNames.OrderBy((TestQueryModel x) => x.Name).ToList();
		OnPropertyChanged("Tree");
		OnPropertyChanged("CategoryModels");
		OnPropertyChanged("TestQueryModels");
		OnFilterChanged();
	}

	private void OnInstanceStatusCheckedChange(object sender, EventArgs e)
	{
		if (!_saveStatusEanable)
		{
			_saveStatusEanable = true;
		}
	}

	private List<CheckedInstanceTreeItem> GetStatusInstanceTreeItems(BtcAnalysisResultDto analysis)
	{
		if (!Directory.Exists(_directoryPath))
		{
			Directory.CreateDirectory(_directoryPath);
		}
		string path = Path.Combine(_directoryPath, $"{analysis.Id}.json");
		List<CheckedInstanceTreeItem> list = new List<CheckedInstanceTreeItem>();
		if (File.Exists(path))
		{
			using StreamReader reader = File.OpenText(path);
			if (new JsonSerializer().Deserialize(reader, typeof(List<CheckedInstanceTreeItem>)) is List<CheckedInstanceTreeItem> collection)
			{
				list.AddRange(collection);
			}
		}
		return list;
	}

	private void GetLevels(Document doc)
	{
		LevelModels.Clear();
		LevelModels.Add(new LevelModel(this));
		(from Level x in new FilteredElementCollector(doc).WhereElementIsNotElementType().WherePasses(new ElementClassFilter(typeof(Level)))
			select new LevelModel(this, x) into x
			orderby x.Name
			select x).ToList().ForEach(LevelModels.Add);
		OnPropertyChanged("LevelModels");
	}

	public void OnFilterChanged()
	{
		ObservableCollection<TreeItem> observableCollection = Tree?.Tree.Children;
		if (observableCollection != null)
		{
			SetAllItemVisible(observableCollection, isVisible: true);
			CategoryNameFilter();
			LevelFilter();
			TestQueryFilter();
			StatusFilter();
			ElementFoundFilter();
			CountFilter();
		}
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

	private void CategoryNameFilter()
	{
		ObservableCollection<TreeItem> observableCollection = Tree?.Tree.Children;
		if (observableCollection == null)
		{
			return;
		}
		IEnumerable<string> source = from x in CategoryModels
			where x.IsChecked
			select x.Name;
		foreach (CategoryTreeItem item in observableCollection.Cast<CategoryTreeItem>())
		{
			if (item.IsVisible)
			{
				bool isVisible = source.Contains(item.Name);
				SetAllItemVisible(new List<CategoryTreeItem> { item }, isVisible);
			}
		}
	}

	private void LevelFilter()
	{
		ObservableCollection<TreeItem> observableCollection = Tree?.Tree.Children;
		if (observableCollection == null)
		{
			return;
		}
		IEnumerable<int> levelIds = from x in LevelModels
			where x.IsChecked
			select x.LevelId;
		foreach (TreeItem item in observableCollection)
		{
			if (!item.IsVisible)
			{
				continue;
			}
			foreach (TreeItem item2 in item.Children.Where((TreeItem x) => x.IsVisible))
			{
				IEnumerable<InstanceTreeItem> items = from InstanceTreeItem x in item2.Children.Where((TreeItem x) => x.IsVisible)
					where x.RefreshPresence(Document)
					where !levelIds.Contains(x.Element.LevelId.IntegerValue)
					select x;
				SetAllItemVisible(items, isVisible: false);
			}
		}
	}

	private void TestQueryFilter()
	{
		ObservableCollection<TreeItem> observableCollection = Tree?.Tree.Children;
		if (observableCollection == null)
		{
			return;
		}
		IEnumerable<string> tests = from x in TestQueryModels
			where x.IsChecked
			select x.Name;
		foreach (CategoryTreeItem item in observableCollection.Cast<CategoryTreeItem>())
		{
			if (!item.IsVisible)
			{
				continue;
			}
			foreach (TreeItem item2 in item.Children.Where((TreeItem x) => x.IsVisible))
			{
				IEnumerable<InstanceTreeItem> items = from InstanceTreeItem x in item2.Children.Where((TreeItem x) => x.IsVisible)
					where !tests.Intersect(x.TestQueryNames).Any()
					select x;
				SetAllItemVisible(items, isVisible: false);
			}
		}
	}

	private void StatusFilter()
	{
		if (SelectedStatus.Status == CheckedStatus.None)
		{
			return;
		}
		ObservableCollection<TreeItem> observableCollection = Tree?.Tree.Children;
		if (observableCollection == null)
		{
			return;
		}
		foreach (CategoryTreeItem item in observableCollection.Cast<CategoryTreeItem>())
		{
			if (!item.IsVisible)
			{
				continue;
			}
			foreach (TreeItem item2 in item.Children.Where((TreeItem x) => x.IsVisible))
			{
				bool visible = SelectedStatus.Status == CheckedStatus.Checked;
				IEnumerable<InstanceTreeItem> items = from InstanceTreeItem x in item2.Children.Where((TreeItem x) => x.IsVisible)
					where x.IsChecked != visible
					select x;
				SetAllItemVisible(items, isVisible: false);
			}
		}
	}

	private void ElementFoundFilter()
	{
		if (SelectedFinding.Status == FindingStatus.All)
		{
			return;
		}
		ObservableCollection<TreeItem> observableCollection = Tree?.Tree.Children;
		if (observableCollection == null)
		{
			return;
		}
		foreach (CategoryTreeItem item in observableCollection.Cast<CategoryTreeItem>())
		{
			if (!item.IsVisible)
			{
				continue;
			}
			foreach (TreeItem item2 in item.Children.Where((TreeItem x) => x.IsVisible))
			{
				bool visible = SelectedFinding.Status == FindingStatus.IsFound;
				IEnumerable<InstanceTreeItem> items = item2.Children.Where((TreeItem x) => x.IsVisible).Cast<InstanceTreeItem>().Where((InstanceTreeItem x) =>
				{
					x.RefreshPresence(Document);
					return x.ElementIsFound != visible;
				});
				SetAllItemVisible(items, isVisible: false);
			}
		}
	}

	private void CountFilter()
	{
		ObservableCollection<TreeItem> observableCollection = Tree?.Tree.Children;
		if (observableCollection == null)
		{
			return;
		}
		foreach (CategoryTreeItem item in observableCollection.Cast<CategoryTreeItem>())
		{
			if (!item.IsVisible)
			{
				continue;
			}
			foreach (TreeItem item2 in item.Children.Where((TreeItem x) => x.IsVisible))
			{
				int num = item2.Children.Where((TreeItem x) => !x.IsVisible).Count();
				if (item2.Children.Count == num)
				{
					item2.IsVisible = false;
				}
			}
			int num2 = item.Children.Where((TreeItem x) => !x.IsVisible).Count();
			if (item.Children.Count == num2)
			{
				item.IsVisible = false;
			}
		}
	}

	private void LoadCommonLib()
	{
		if (Activator.CreateInstance(RevitCommonAssemblyLoader.LoadForRevitVersion(Assembly.GetAssembly(GetType()), Document.Application.VersionNumber).GetTypes().FirstOrDefault((Type f) => f.Name == "Selector" && f.IsClass)) is ISelector selector)
		{
			_selector = selector;
		}
	}

	private List<InstanceTreeItem> GetInstanceTreeItems(TreeList tree)
	{
		List<InstanceTreeItem> instances = new List<InstanceTreeItem>();
		(from TreeNode x in tree.Items.SourceCollection.ToDynamicList()
			select x.Tag into x
			where x is CategoryTreeItem
			select x).Cast<CategoryTreeItem>().ToList().ForEach((CategoryTreeItem category) =>
		{
			category.Children.ToList().ForEach((TreeItem type) =>
			{
				type.Children.Cast<InstanceTreeItem>().ToList().ForEach((InstanceTreeItem instance) =>
				{
					instances.Add(instance);
				});
			});
		});
		return instances;
	}

	private List<InstanceTreeItem> GetAllInstancesByTreeItem(object item)
	{
		List<InstanceTreeItem> instances = new List<InstanceTreeItem>();
		if (!(item is CategoryTreeItem { Children: var children }))
		{
			if (!(item is TypeTreeItem typeTreeItem))
			{
				if (item is InstanceTreeItem item2)
				{
					instances.Add(item2);
				}
			}
			else
			{
				instances.AddRange(typeTreeItem.Children.Where((TreeItem x) => x.IsVisible).Cast<InstanceTreeItem>());
			}
		}
		else
		{
			children.Where((TreeItem x) => x.IsVisible).ToList().ForEach((TreeItem type) =>
			{
				instances.AddRange(type.Children.Where((TreeItem x) => x.IsVisible).Cast<InstanceTreeItem>());
			});
		}
		return instances;
	}

	private async void SelectElements((ICollection<(ElementId, Document, RevitLinkInstance)>, ISelector) elementInfos)
	{
		await RevitTask.RaiseGlobal<SelectElementsExternalEvent, (ICollection<(ElementId, Document, RevitLinkInstance)>, ISelector), bool>(elementInfos);
	}
}
