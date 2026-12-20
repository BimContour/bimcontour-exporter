using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using BimContour.Export.Domain.Selector;
using BimContour.Export.Revit.Dtos.Analysis;
using BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto;
using BimContour.Export.Revit.Dtos.Analysis.ComplexCheckTreeDto.NewModels;
using BimContour.Export.Revit.Enums;
using BimContour.Export.Revit.ExternalEvents;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models;
using BimContour.Export.Revit.Models.AnalysisTree;
using BimContour.Export.Revit.Models.AnalysisTree.ComplexCheck;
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

public class ComplexCheckResultViewModel : ViewModelBase
{
	public class TreeWithStatuses
	{
		public string Name { get; set; }

		public bool? IsChecked { get; set; }

		public object Tag { get; set; }

		public List<TreeWithStatuses> Children { get; set; } = new List<TreeWithStatuses>();
	}

	private readonly string _directoryPath;

	private bool _saveStatusEnable;

	private Document _document;

	private BtcAnalysisResultDto _analysis;

	private string _projectName;

	private string _analysisModelName = string.Empty;

	private StatusModel _selectedStatus;

	private FindingModel _selectedFinding;

	private ISelector _selector;

	private List<CheckedTreeItem> СheckedTreeItems { get; set; } = new List<CheckedTreeItem>();

	public TreeWithStatuses TreeWithStatuses1 { get; set; }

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

	public List<TestQueryModel> TestQueryModels { get; set; } = new List<TestQueryModel>();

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

	public ObservableCollection<LevelModel> LevelModels { get; set; } = new ObservableCollection<LevelModel>();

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
			if ((selectAnalysisResultViewModel.SelectedAnalysis != null || selectAnalysisResultViewModel.SelectedModel != null) && selectAnalysisResult.DialogResult.HasValue && selectAnalysisResult.DialogResult.Value)
			{
				if (selectAnalysisResultViewModel.SelectedAnalysis.Trees.ComplexSchemesResultsTree == null)
				{
					MessageBox.Show("Анализ выполнен с ошибкой или в нём отсутствуют результаты комплексных проверок.");
				}
				else
				{
					Analysis = selectAnalysisResultViewModel.SelectedAnalysis;
					ProjectName = selectAnalysisResultViewModel.SelectedProject.Name;
					AnalysisModelName = selectAnalysisResultViewModel.SelectedModel?.Name;
				}
			}
		}
	});

	public ICommand SaveStatusInstanceTreeItemsCommand => new RelayCommand((object o) =>
	{
		try
		{
			if (o is TreeList)
			{
				_saveStatusEnable = false;
				TreeWithStatuses value = ConvertNode(Tree.Tree);
				JsonConvert.SerializeObject(value, Formatting.Indented);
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
		}
		catch (Exception)
		{
		}
	}, (object _) => _saveStatusEnable);

	public ICommand LeftDoubleClickCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList && (treeList.SelectedItem as TreeNode).Tag is TestElementTreeItem { ElementIsFound: var elementIsFound } testElementTreeItem)
		{
			if (!testElementTreeItem.RefreshPresence(Document))
			{
				if (elementIsFound)
				{
					MessageBox.Show(LocalizationManager.Instance.Localize("ElementSelectionIsNotPossible") as string);
				}
			}
			else
			{
				SelectElements((new List<(ElementId, Document, RevitLinkInstance)> { (testElementTreeItem.ElementId, Document, null) }, _selector));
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
				foreach (TestElementTreeItem item in GetElementsByTreeItem(selectedItem.Tag))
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
			TreeModel treeModel = CheckInfoTreeBuilder.BuildFromComplexSelection(treeList.SelectedItems.Cast<TreeNode>().ToList(), Document);
			if (treeModel.Tree.Children.Count != 0)
			{
				CheckInfoWindow.ShowModeless(new CheckInfoViewModel(CheckInfoMode.Complex, treeModel, Array.Empty<string>(), Document, _selector, (ICollection<(ElementId, Document, RevitLinkInstance)> infos, ISelector selector) =>
				{
					SelectElements((infos, selector));
				}));
			}
		}
	});

	public ICommand SetInstancesStatusAsTrueCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			foreach (TreeNode selectedItem in treeList.SelectedItems)
			{
				List<ComplexResultTreeItem> list = (from g in GetResultsByTreeItem(selectedItem.Tag)
					where g.IsCheckedPossible
					select g).ToList();
				List<ElementGroupTreeItem> list2 = (from g in GetGroupsByTreeItem(selectedItem.Tag)
					where g.IsCheckedPossible
					select g).ToList();
				List<TestElementTreeItem> list3 = (from g in GetElementsByTreeItem(selectedItem.Tag)
					where g.IsCheckedPossible
					select g).ToList();
				list.ForEach((ComplexResultTreeItem x) =>
				{
					x.IsChecked = true;
				});
				list2.ForEach((ElementGroupTreeItem x) =>
				{
					x.IsChecked = true;
				});
				list3.ForEach((TestElementTreeItem x) =>
				{
					x.IsChecked = true;
				});
			}
		}
	});

	public ICommand SetInstancesStatusAsFalseCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			foreach (TreeNode selectedItem in treeList.SelectedItems)
			{
				List<ComplexResultTreeItem> list = (from g in GetResultsByTreeItem(selectedItem.Tag)
					where g.IsCheckedPossible
					select g).ToList();
				List<ElementGroupTreeItem> list2 = (from g in GetGroupsByTreeItem(selectedItem.Tag)
					where g.IsCheckedPossible
					select g).ToList();
				List<TestElementTreeItem> list3 = (from g in GetElementsByTreeItem(selectedItem.Tag)
					where g.IsCheckedPossible
					select g).ToList();
				list.ForEach((ComplexResultTreeItem x) =>
				{
					x.IsChecked = false;
				});
				list2.ForEach((ElementGroupTreeItem x) =>
				{
					x.IsChecked = false;
				});
				list3.ForEach((TestElementTreeItem x) =>
				{
					x.IsChecked = false;
				});
			}
		}
	});

	public ComplexCheckResultViewModel()
	{
		SetStatuses();
		RevitTask.Initialize();
		RevitTask.RegisterGlobal(new SelectElementsExternalEvent());
		_directoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BimContourCore", "Revit", "ControlComplexChecksAnalysis");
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
		try
		{
			СheckedTreeItems = GetStatusTreeItems(analysis);
			TreeWithStatuses1 = GetTreeWithStatuses(analysis.Id);
			List<TestQueryModel> list = new List<TestQueryModel>();
			TreeModel treeModel = new TreeModel();
			List<ComplexRootCatsTreeDto> list2 = new List<ComplexRootCatsTreeDto>();
			foreach (ComplexSchemesResultsTree item in analysis.Trees.ComplexSchemesResultsTree)
			{
				list2.AddRange(item.ComplexResultsTree);
				list.AddRange(GetFailedTests(item));
			}
			list = (from t in list
				group t by t.Name into g
				select g.First()).OrderBy((TestQueryModel t) => t.Name, new NaturalSortStringComparer()).ToList();
			TestQueryModels = list;
			foreach (ComplexRootCatsTreeDto item2 in list2)
			{
				ComplexPositionTreeItem complexPositionTreeItem = new ComplexPositionTreeItem(item2);
				foreach (ComplexPositionsCatsTreeDto position in item2.Positions)
				{
					complexPositionTreeItem.Children.Add(GetPositionsRecursive(position));
				}
				treeModel.Tree.Children.Add(complexPositionTreeItem);
			}
			Tree = treeModel;
			GetLevels(Document);
			ApplyStatuses(Tree.Tree, TreeWithStatuses1);
			OnPropertyChanged("Tree");
			OnPropertyChanged("TestQueryModels");
			OnFilterChanged();
		}
		catch (Exception)
		{
		}
	}

	private void ApplyStatuses(object dataNode, TreeWithStatuses statusNode)
	{
		if (dataNode == null || statusNode == null)
		{
			return;
		}
		Type type = dataNode.GetType();
		PropertyInfo property = type.GetProperty("IsChecked");
		if (property != null && statusNode.IsChecked.HasValue)
		{
			property.SetValue(dataNode, statusNode.IsChecked.Value);
		}
		PropertyInfo property2 = type.GetProperty("Children");
		if (!(property2 == null) && property2.GetValue(dataNode) is IList list)
		{
			for (int i = 0; i < Math.Min(list.Count, statusNode.Children.Count); i++)
			{
				ApplyStatuses(list[i], statusNode.Children[i]);
			}
		}
	}

	private TreeWithStatuses? GetTreeWithStatuses(Guid id)
	{
		try
		{
			string path = Path.Combine(_directoryPath, $"{id}.json");
			if (!File.Exists(path))
			{
				return null;
			}
			using StreamReader reader = File.OpenText(path);
			using JsonTextReader reader2 = new JsonTextReader(reader);
			return new JsonSerializer().Deserialize<TreeWithStatuses>(reader2);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private List<TestQueryModel> GetFailedTests(ComplexSchemesResultsTree rootPositions)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (ComplexRootCatsTreeDto item in rootPositions.ComplexResultsTree)
		{
			foreach (ComplexPositionsCatsTreeDto position in item.Positions)
			{
				foreach (string item2 in GetAllFailedTestsRecursive(position))
				{
					hashSet.Add(item2);
				}
			}
		}
		return hashSet.Select((string name) => new TestQueryModel(this, name)).ToList();
	}

	private List<string> GetAllFailedTestsRecursive(ComplexPositionsCatsTreeDto position)
	{
		List<string> list = new List<string>();
		if (position.Positions.Count == 0)
		{
			if (position.Results == null)
			{
				return list;
			}
			foreach (ComplexResultDto result in position.Results)
			{
				if (result.TestNames == null || result.TestNames.Count == 0)
				{
					continue;
				}
				foreach (ElementGroupDto group in result.Groups)
				{
					if (group.ElementGroups != null)
					{
						foreach (ElementGroupDto elementGroup in group.ElementGroups)
						{
							foreach (string testName in result.TestNames)
							{
								if (!elementGroup.PositionTestResults.TryGetValue(testName, out var value) || value.FailedCount != 0)
								{
									list.Add(testName);
								}
							}
						}
						continue;
					}
					foreach (string testName2 in result.TestNames)
					{
						if (!group.PositionTestResults.TryGetValue(testName2, out var value2) || value2.FailedCount != 0)
						{
							list.Add(testName2);
						}
					}
				}
			}
		}
		else
		{
			foreach (ComplexPositionsCatsTreeDto position2 in position.Positions)
			{
				foreach (string item in GetAllFailedTestsRecursive(position2))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private List<CheckedTreeItem> GetStatusTreeItems(BtcAnalysisResultDto analysis)
	{
		try
		{
			if (!Directory.Exists(_directoryPath))
			{
				Directory.CreateDirectory(_directoryPath);
			}
			string path = Path.Combine(_directoryPath, $"{analysis.Id}.json");
			List<CheckedTreeItem> list = new List<CheckedTreeItem>();
			if (File.Exists(path))
			{
				using StreamReader reader = File.OpenText(path);
				if (new JsonSerializer().Deserialize(reader, typeof(List<CheckedTreeItem>)) is List<CheckedTreeItem> collection)
				{
					list.AddRange(collection);
				}
			}
			return list;
		}
		catch (Exception)
		{
			return new List<CheckedTreeItem>();
		}
	}

	private TreeItem GetPositionsRecursive(ComplexPositionsCatsTreeDto position)
	{
		ComplexPositionTreeItem complexPositionTreeItem = new ComplexPositionTreeItem(position);
		if (position.Positions.Count == 0)
		{
			if (position.Results != null)
			{
				foreach (ComplexResultDto result in position.Results)
				{
					if (result.TestNames == null || result.TestNames.Count == 0)
					{
						continue;
					}
					bool flag = IsItPossibleToCheckResult(position, result);
					bool flag2 = IsItPossibleToCheckLeafGroup(position);
					bool flag3 = !(flag | flag2);
					string text = position.Results.FirstOrDefault((ComplexResultDto res) => res.TestNames == null || res.TestNames.Count == 0)?.Name;
					ComplexResultTreeItem complexResultTreeItem = new ComplexResultTreeItem(result, complexPositionTreeItem.ToolTip, position.Name, flag);
					if (flag)
					{
						complexResultTreeItem.ChangeChecked += OnTreeItemStatusCheckedChange;
						if (СheckedTreeItems.Count != 0)
						{
							complexResultTreeItem.IsChecked = IsElementChecked(complexResultTreeItem);
						}
					}
					foreach (ElementGroupDto group in result.Groups)
					{
						if (group.ElementGroups != null)
						{
							List<TreeItem> list = new List<TreeItem>();
							foreach (ElementGroupDto elementGroup in group.ElementGroups)
							{
								TreeItem groupsRecursive = GetGroupsRecursive(elementGroup, position, result, flag2, flag3, text);
								if (groupsRecursive != null)
								{
									list.Add(groupsRecursive);
								}
							}
							list.Sort(new NaturalTreeItemNameComparer());
							list.ForEach(complexResultTreeItem.Children.Add);
							continue;
						}
						List<string> failedTestNames = GetFailedTestNames(result.TestNames, group.PositionTestResults);
						List<string> list2 = new List<string>();
						if (!string.IsNullOrWhiteSpace(position.Description))
						{
							list2.Add("Описание позиции: " + position.Description);
						}
						if (failedTestNames.Count != 0)
						{
							list2.Add("Не пройденные тесты:");
							list2.AddRange(failedTestNames);
						}
						if (failedTestNames.Count == 0)
						{
							continue;
						}
						foreach (TestElementDto element in group.Elements)
						{
							TestElementTreeItem testElementTreeItem = new TestElementTreeItem(Document, element.Name, position, list2, failedTestNames, result.Name, group.Name, flag3);
							if (element.Relations != null)
							{
								foreach (RelationGroupDto relation in element.Relations)
								{
									RelationGroupTreeItem relationGroupTreeItem = new RelationGroupTreeItem("Зависимые(" + text + ")", list2, failedTestNames);
									foreach (TestElementDto element2 in relation.Elements)
									{
										TestElementTreeItem item = new TestElementTreeItem(Document, element2.Name, position, list2, failedTestNames);
										relationGroupTreeItem.Children.Add(item);
									}
									testElementTreeItem.Children.Add(relationGroupTreeItem);
								}
							}
							complexResultTreeItem.Children.Add(testElementTreeItem);
						}
						if (group.Relations == null)
						{
							continue;
						}
						foreach (RelationGroupDto relation2 in group.Relations)
						{
							RelationGroupTreeItem relationGroupTreeItem2 = new RelationGroupTreeItem("Зависимые(" + text + ")", list2, failedTestNames);
							foreach (TestElementDto element3 in relation2.Elements)
							{
								TestElementTreeItem item2 = new TestElementTreeItem(Document, element3.Name, position, list2, failedTestNames);
								relationGroupTreeItem2.Children.Add(item2);
							}
							complexResultTreeItem.Children.Add(relationGroupTreeItem2);
						}
					}
					complexPositionTreeItem.Children.Add(complexResultTreeItem);
				}
			}
		}
		else
		{
			foreach (ComplexPositionsCatsTreeDto position2 in position.Positions)
			{
				complexPositionTreeItem.Children.Add(GetPositionsRecursive(position2));
			}
		}
		return complexPositionTreeItem;
	}

	private TreeItem GetGroupsRecursive(ElementGroupDto groupDto, ComplexPositionsCatsTreeDto position, ComplexResultDto resultDto, bool isItPossibleCheckLeafGroup, bool isItPossibleToCheckElement, string nameRelationResult)
	{
		bool flag = groupDto.ElementGroups == null || groupDto.ElementGroups.Count == 0;
		bool flag2 = isItPossibleCheckLeafGroup & flag;
		ElementGroupTreeItem elementGroupTreeItem = new ElementGroupTreeItem(groupDto, position, resultDto.Name, flag2);
		List<string> list = (elementGroupTreeItem.FailedTestNames = GetFailedTestNames(resultDto.TestNames, groupDto.PositionTestResults));
		if (list.Count == 0)
		{
			return null;
		}
		if (flag2)
		{
			elementGroupTreeItem.ChangeChecked += OnTreeItemStatusCheckedChange;
			if (СheckedTreeItems.Count != 0)
			{
				elementGroupTreeItem.IsChecked = IsElementChecked(elementGroupTreeItem);
			}
		}
		if (groupDto.ElementGroups == null || groupDto.ElementGroups.Count == 0)
		{
			foreach (TestElementDto element in groupDto.Elements)
			{
				if (element.PositionTestResults.All((KeyValuePair<string, PositionTestResult> kvp) => kvp.Value.FailedCount == 0))
				{
					continue;
				}
				TestElementTreeItem testElementTreeItem = new TestElementTreeItem(Document, element.Name, position, elementGroupTreeItem.ToolTip, list, resultDto.Name, groupDto.Name, isItPossibleToCheckElement);
				if (element.Relations != null)
				{
					foreach (RelationGroupDto relation in element.Relations)
					{
						RelationGroupTreeItem relationGroupTreeItem = new RelationGroupTreeItem("Зависимые(" + nameRelationResult + ")", elementGroupTreeItem.ToolTip, list);
						foreach (TestElementDto element2 in relation.Elements)
						{
							TestElementTreeItem item = new TestElementTreeItem(Document, element2.Name, position, elementGroupTreeItem.ToolTip, list);
							relationGroupTreeItem.Children.Add(item);
						}
						testElementTreeItem.Children.Add(relationGroupTreeItem);
					}
				}
				if (isItPossibleToCheckElement)
				{
					testElementTreeItem.ChangeChecked += OnTreeItemStatusCheckedChange;
					if (СheckedTreeItems.Count != 0)
					{
						testElementTreeItem.IsChecked = IsElementChecked(testElementTreeItem);
					}
				}
				elementGroupTreeItem.Children.Add(testElementTreeItem);
			}
			if (groupDto.Relations != null)
			{
				foreach (RelationGroupDto relation2 in groupDto.Relations)
				{
					RelationGroupTreeItem relationGroupTreeItem2 = new RelationGroupTreeItem("Зависимые(" + nameRelationResult + ")", elementGroupTreeItem.ToolTip, list);
					foreach (TestElementDto element3 in relation2.Elements)
					{
						TestElementTreeItem item2 = new TestElementTreeItem(Document, element3.Name, position, elementGroupTreeItem.ToolTip, list);
						relationGroupTreeItem2.Children.Add(item2);
					}
					elementGroupTreeItem.Children.Add(relationGroupTreeItem2);
				}
			}
		}
		else
		{
			List<TreeItem> list2 = new List<TreeItem>();
			foreach (ElementGroupDto elementGroup in groupDto.ElementGroups)
			{
				TreeItem groupsRecursive = GetGroupsRecursive(elementGroup, position, resultDto, isItPossibleCheckLeafGroup, isItPossibleToCheckElement, nameRelationResult);
				if (groupsRecursive != null)
				{
					list2.Add(groupsRecursive);
				}
			}
			list2.Sort(new NaturalTreeItemNameComparer());
			list2.ForEach(elementGroupTreeItem.Children.Add);
		}
		return elementGroupTreeItem;
	}

	private bool IsElementChecked(TreeItem treeItem)
	{
		TestElementTreeItem testElementTreeItem = treeItem as TestElementTreeItem;
		if (testElementTreeItem == null)
		{
			ElementGroupTreeItem elementGroupTreeItem = treeItem as ElementGroupTreeItem;
			if (elementGroupTreeItem == null)
			{
				ComplexResultTreeItem complexResultTreeItem = treeItem as ComplexResultTreeItem;
				if (complexResultTreeItem != null)
				{
					return СheckedTreeItems.FirstOrDefault((CheckedTreeItem item) => item.ResultName == complexResultTreeItem.Name && item.PositionName == complexResultTreeItem.PositionName)?.IsChecked ?? false;
				}
				throw new Exception("Неизвестный тип дерева");
			}
			return СheckedTreeItems.FirstOrDefault((CheckedTreeItem item) => item.GroupName == elementGroupTreeItem.Name && item.ResultName == elementGroupTreeItem.ResultName && item.PositionName == elementGroupTreeItem.PositionName)?.IsChecked ?? false;
		}
		return СheckedTreeItems.FirstOrDefault((CheckedTreeItem item) => item.ElementName == testElementTreeItem.Name && item.GroupName == testElementTreeItem.GroupName && item.ResultName == testElementTreeItem.ResultName && item.PositionName == testElementTreeItem.PositionName)?.IsChecked ?? false;
	}

	private List<string> GetFailedTestNames(List<string> testNames, Dictionary<string, PositionTestResult> positionTestResults)
	{
		List<string> list = new List<string>();
		foreach (string testName in testNames)
		{
			if (positionTestResults.TryGetValue(testName, out var value) && value.FailedCount != 0)
			{
				list.Add(testName);
			}
		}
		return list;
	}

	private bool IsItPossibleToCheckLeafGroup(ComplexPositionsCatsTreeDto position)
	{
		if (position.Results.Count == 1)
		{
			ElementGroupDto elementGroupDto = position.Results.First().Groups.First();
			if (elementGroupDto.ElementGroups == null || elementGroupDto.ElementGroups.Count == 0)
			{
				return false;
			}
			return true;
		}
		foreach (ElementGroupDto group in position.Results.First((ComplexResultDto res) => res.TestNames != null && res.TestNames.Count != 0).Groups)
		{
			if (group.ElementGroups == null)
			{
				continue;
			}
			foreach (ElementGroupDto elementGroup in group.ElementGroups)
			{
				if (HasDependentGroup(elementGroup))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool HasDependentGroup(ElementGroupDto group)
	{
		if (group.Relations != null && group.Relations.Count != 0 && group.Relations.First() != null)
		{
			return true;
		}
		if (group.ElementGroups != null)
		{
			foreach (ElementGroupDto elementGroup in group.ElementGroups)
			{
				if (HasDependentGroup(elementGroup))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsItPossibleToCheckResult(ComplexPositionsCatsTreeDto position, ComplexResultDto result)
	{
		if (position.Results.Count == 1)
		{
			ElementGroupDto elementGroupDto = result.Groups.First();
			if (elementGroupDto.ElementGroups == null || elementGroupDto.ElementGroups.Count == 0)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private void GetLevels(Document doc)
	{
		LevelModels.Clear();
		LevelModels.Add(new LevelModel(this));
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (TreeItem child in Tree.Tree.Children)
		{
			foreach (TestElementTreeItem item in (from el in GetElementsByTreeItem(child)
				where el.RefreshPresence(doc)
				select el).ToList())
			{
				if (item.Element != null && item.Element.LevelId != ElementId.InvalidElementId)
				{
					hashSet.Add(item.Element.LevelId);
				}
			}
		}
		(from Level x in hashSet.Select(doc.GetElement)
			orderby x.Name
			select new LevelModel(this, x)).ToList().ForEach(LevelModels.Add);
		OnPropertyChanged("LevelModels");
	}

	public void OnFilterChanged()
	{
		if (Tree != null)
		{
			SetAllItemVisible(Tree.Tree.Children, isVisible: true);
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

	private void LevelFilter()
	{
		IEnumerable<int> selectedLevelIds = from x in LevelModels
			where x.IsChecked
			select x.LevelId;
		foreach (TreeItem child in Tree.Tree.Children)
		{
			List<TestElementTreeItem> items = (from x in GetElementsByTreeItem(child)
				where x.IsVisible
				where x.RefreshPresence(Document)
				where !selectedLevelIds.Contains(x.Element.LevelId.IntegerValue)
				select x).ToList();
			SetAllItemVisible(items, isVisible: false);
		}
	}

	private void TestQueryFilter()
	{
		List<string> selectedTests = (from x in TestQueryModels
			where x.IsChecked
			select x.Name).ToList();
		foreach (TreeItem child in Tree.Tree.Children)
		{
			List<TestElementTreeItem> items = (from elem in GetElementsByTreeItem(child)
				where elem.IsVisible
				where selectedTests.Intersect(elem.FailedTestNames).Count() == 0
				select elem).ToList();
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
			IEnumerable<ComplexResultTreeItem> items = from res in GetResultsByTreeItem(child)
				where res.IsCheckedPossible && res.IsVisible && res.IsChecked != visible
				select res;
			SetAllItemVisible(items, isVisible: false);
			IEnumerable<ElementGroupTreeItem> items2 = from @group in GetGroupsByTreeItem(child)
				where @group.IsCheckedPossible && @group.IsVisible && @group.IsChecked != visible
				select @group;
			SetAllItemVisible(items2, isVisible: false);
			IEnumerable<TestElementTreeItem> items3 = from element in GetElementsByTreeItem(child)
				where element.IsCheckedPossible && element.IsVisible && element.IsChecked != visible
				select element;
			SetAllItemVisible(items3, isVisible: false);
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
			List<TestElementTreeItem> items = GetElementsByTreeItem(child).Where((TestElementTreeItem x) =>
			{
				if (!x.IsVisible)
				{
					return false;
				}
				x.RefreshPresence(Document);
				return x.ElementIsFound != visible;
			}).ToList();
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
		if (!(parent is TestElementTreeItem) && ((parent.Children.Count > 0 && parent.Children.All((TreeItem child) => !child.IsVisible)) || (parent.Children.Count == 0 && !(parent is ElementGroupTreeItem) && !(parent is RelationGroupTreeItem))))
		{
			parent.IsVisible = false;
		}
	}

	private void LoadCommonLib()
	{
		if (Activator.CreateInstance(RevitCommonAssemblyLoader.LoadForRevitVersion(Assembly.GetAssembly(GetType()), Document.Application.VersionNumber).GetTypes().FirstOrDefault((Type f) => f.Name == "Selector" && f.IsClass)) is ISelector selector)
		{
			_selector = selector;
		}
	}

	private void OnTreeItemStatusCheckedChange(object sender, EventArgs e)
	{
		if (!_saveStatusEnable)
		{
			_saveStatusEnable = true;
		}
	}

	private TreeWithStatuses ConvertNode(object node)
	{
		TreeWithStatuses treeWithStatuses = new TreeWithStatuses();
		Type type = node.GetType();
		PropertyInfo property = type.GetProperty("Name");
		if (property != null)
		{
			treeWithStatuses.Name = property.GetValue(node)?.ToString();
		}
		PropertyInfo property2 = type.GetProperty("IsChecked");
		if (property2 != null)
		{
			treeWithStatuses.IsChecked = property2.GetValue(node) as bool?;
		}
		PropertyInfo property3 = type.GetProperty("Tag");
		if (property3 != null)
		{
			treeWithStatuses.Tag = property3.GetValue(node);
		}
		PropertyInfo property4 = type.GetProperty("Children");
		if (property4 != null && property4.GetValue(node) is IEnumerable<object> enumerable)
		{
			foreach (object item in enumerable)
			{
				treeWithStatuses.Children.Add(ConvertNode(item));
			}
		}
		return treeWithStatuses;
	}

	private List<TestElementTreeItem> GetElementsByTreeItem(object treeItem)
	{
		List<TestElementTreeItem> list = new List<TestElementTreeItem>();
		if (!(treeItem is ComplexPositionTreeItem complexPositionTreeItem))
		{
			if (!(treeItem is ComplexResultTreeItem complexResultTreeItem))
			{
				if (!(treeItem is ElementGroupTreeItem elementGroupTreeItem))
				{
					if (!(treeItem is RelationGroupTreeItem relationGroupTreeItem))
					{
						if (treeItem is TestElementTreeItem testElementTreeItem)
						{
							if (testElementTreeItem.Children.Count != 0)
							{
								foreach (RelationGroupTreeItem child in testElementTreeItem.Children)
								{
									list.AddRange(GetElementsByTreeItem(child));
								}
							}
							list.Add(testElementTreeItem);
						}
					}
					else
					{
						foreach (TestElementTreeItem child2 in relationGroupTreeItem.Children)
						{
							list.Add(child2);
						}
					}
				}
				else
				{
					foreach (TreeItem child3 in elementGroupTreeItem.Children)
					{
						list.AddRange(GetElementsByTreeItem(child3));
					}
				}
			}
			else
			{
				foreach (TreeItem child4 in complexResultTreeItem.Children)
				{
					list.AddRange(GetElementsByTreeItem(child4));
				}
			}
		}
		else
		{
			foreach (TreeItem child5 in complexPositionTreeItem.Children)
			{
				list.AddRange(GetElementsByTreeItem(child5));
			}
		}
		return list;
	}

	private List<ElementGroupTreeItem> GetGroupsByTreeItem(object treeItem)
	{
		List<ElementGroupTreeItem> list = new List<ElementGroupTreeItem>();
		if (!(treeItem is ComplexPositionTreeItem complexPositionTreeItem))
		{
			if (!(treeItem is ComplexResultTreeItem complexResultTreeItem))
			{
				if (treeItem is ElementGroupTreeItem elementGroupTreeItem)
				{
					list.Add(elementGroupTreeItem);
					foreach (TreeItem child in elementGroupTreeItem.Children)
					{
						list.AddRange(GetGroupsByTreeItem(child));
					}
				}
			}
			else
			{
				foreach (TreeItem child2 in complexResultTreeItem.Children)
				{
					if (!(child2 is ElementGroupTreeItem elementGroupTreeItem2))
					{
						continue;
					}
					list.Add(elementGroupTreeItem2);
					foreach (TreeItem child3 in elementGroupTreeItem2.Children)
					{
						list.AddRange(GetGroupsByTreeItem(child3));
					}
				}
			}
		}
		else
		{
			foreach (TreeItem child4 in complexPositionTreeItem.Children)
			{
				list.AddRange(GetGroupsByTreeItem(child4));
			}
		}
		return list;
	}

	private List<ComplexResultTreeItem> GetResultsByTreeItem(object treeItem)
	{
		List<ComplexResultTreeItem> list = new List<ComplexResultTreeItem>();
		if (!(treeItem is ComplexPositionTreeItem complexPositionTreeItem))
		{
			if (treeItem is ComplexResultTreeItem item)
			{
				list.Add(item);
			}
		}
		else
		{
			foreach (TreeItem child in complexPositionTreeItem.Children)
			{
				list.AddRange(GetResultsByTreeItem(child));
			}
		}
		return list;
	}

	private async void SelectElements((ICollection<(ElementId, Document, RevitLinkInstance)>, ISelector) elementInfos)
	{
		await RevitTask.RaiseGlobal<SelectElementsExternalEvent, (ICollection<(ElementId, Document, RevitLinkInstance)>, ISelector), bool>(elementInfos);
	}
}
