using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using BimContour.Export.Domain.Selector;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models.AnalysisTree;
using BimContour.Export.Revit.Models.CheckInfo;
using BimContour.Export.Revit.Models.Tree;
using BimContour.Export.Revit.Utils.Mvvm;

namespace BimContour.Export.Revit.ViewModels.CheckInfo;

public class CheckInfoViewModel : ViewModelBase
{
	private readonly Document _document;

	private readonly ISelector _selector;

	private readonly Action<ICollection<(ElementId, Document, RevitLinkInstance)>, ISelector> _selectElements;

	private readonly Action<ICollection<(ElementId, Document, RevitLinkInstance, XYZ)>, ISelector, XYZ> _trimConflict;

	public CheckInfoMode Mode { get; }

	public TreeModel Tree { get; }

	public IReadOnlyList<string> AttributeColumnNames { get; }

	public ICommand SelectSelectedCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList treeList)
		{
			List<(ElementId, Document, RevitLinkInstance)> list = CollectElementInfos(treeList.SelectedItems.Cast<TreeNode>());
			if (list.Count == 0)
			{
				MessageBox.Show(LocalizationManager.Instance.Localize("ElementSelectionIsNotPossible") as string);
			}
			else
			{
				_selectElements?.Invoke(list, _selector);
			}
		}
	});

	public ICommand DoubleClickCommand => new RelayCommand((object o) =>
	{
		if (o is TreeList { SelectedItem: TreeNode { Tag: var tag } })
		{
			CheckInfoRow row = tag as CheckInfoRow;
			if (row != null)
			{
				if (Mode == CheckInfoMode.Collision && row.IsConflict)
				{
					if (!(_document?.ActiveView is View3D))
					{
						MessageBox.Show(LocalizationManager.Instance.Localize("Only3DView") as string);
					}
					else if (row.ElementInfos == null || row.ElementInfos.Count < 2 || row.ElementInfos.Any((ElementSelectionInfo e) => !e.ElementIsFound || e.ElementId == null || e.Document == null))
					{
						MessageBox.Show(LocalizationManager.Instance.Localize("AllConflictElementsNeeded") as string);
					}
					else
					{
						List<(ElementId, Document, RevitLinkInstance, XYZ)> arg = row.ElementInfos.Select((ElementSelectionInfo e) => (ElementId: e.ElementId, Document: e.Document, LinkInstance: e.LinkInstance, ConflictPoint: row.ConflictPoint)).ToList();
						_trimConflict?.Invoke(arg, _selector, row.ConflictPoint);
					}
				}
				else
				{
					List<(ElementId, Document, RevitLinkInstance)> list = CollectElementInfosFromRow(row);
					if (list.Count == 0)
					{
						MessageBox.Show(LocalizationManager.Instance.Localize("ElementSelectionIsNotPossible") as string);
					}
					else
					{
						_selectElements?.Invoke(list, _selector);
					}
				}
			}
		}
	});

	public CheckInfoViewModel(CheckInfoMode mode, TreeModel tree, IReadOnlyList<string> attributeColumnNames, Document document, ISelector selector, Action<ICollection<(ElementId, Document, RevitLinkInstance)>, ISelector> selectElements, Action<ICollection<(ElementId, Document, RevitLinkInstance, XYZ)>, ISelector, XYZ> trimConflict = null)
	{
		Mode = mode;
		Tree = tree;
		AttributeColumnNames = attributeColumnNames ?? Array.Empty<string>();
		_document = document;
		_selector = selector;
		_selectElements = selectElements;
		_trimConflict = trimConflict;
	}

	private static List<(ElementId, Document, RevitLinkInstance)> CollectElementInfos(IEnumerable<TreeNode> nodes)
	{
		List<(ElementId, Document, RevitLinkInstance)> list = new List<(ElementId, Document, RevitLinkInstance)>();
		foreach (TreeNode node in nodes)
		{
			if (node.Tag is CheckInfoRow row)
			{
				list.AddRange(CollectElementInfosFromRow(row));
			}
		}
		return (from x in list
			where x.Item1 != null && x.Item1 != ElementId.InvalidElementId && x.Item2 != null
			group x by (x.Item1.IntegerValue, Title: x.Item2.Title, x.Item3?.Id?.IntegerValue) into g
			select g.First()).ToList();
	}

	private static List<(ElementId, Document, RevitLinkInstance)> CollectElementInfosFromRow(CheckInfoRow row)
	{
		List<(ElementId, Document, RevitLinkInstance)> result = new List<(ElementId, Document, RevitLinkInstance)>();
		Walk(row);
		return result;
		void Walk(CheckInfoRow current)
		{
			if (current.ElementInfos != null)
			{
				foreach (ElementSelectionInfo item in current.ElementInfos.Where((ElementSelectionInfo e) => e.ElementIsFound && e.ElementId != null && e.Document != null))
				{
					result.Add((item.ElementId, item.Document, item.LinkInstance));
				}
			}
			foreach (CheckInfoRow item2 in current.Children.OfType<CheckInfoRow>())
			{
				Walk(item2);
			}
		}
	}
}
