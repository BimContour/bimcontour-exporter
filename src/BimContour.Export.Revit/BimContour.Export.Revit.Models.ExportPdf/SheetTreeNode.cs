using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.ViewModels.SendData;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace BimContour.Export.Revit.Models.ExportPdf;

public class SheetTreeNode : ObservableObject
{
	private bool _suppressSelectionNotify;

	[ObservableProperty]
	private bool? _isSelected;

	public SendDataOptionsViewModel Owner { get; }

	public SheetTreeNode Parent { get; set; }

	public string DisplayName { get; set; }

	public bool IsGroup { get; set; }

	public ViewSheet Sheet { get; set; }

	public ObservableCollection<SheetTreeNode> Children { get; } = new ObservableCollection<SheetTreeNode>();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool? IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			if (!EqualityComparer<bool?>.Default.Equals(_isSelected, value))
			{
				bool? isSelected = _isSelected;
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSelected);
				_isSelected = value;
				OnIsSelectedChanged(isSelected, value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSelected);
			}
		}
	}

	public SheetTreeNode(SendDataOptionsViewModel owner)
	{
		Owner = owner;
	}

	public void SetSelectedSilent(bool? value)
	{
		_suppressSelectionNotify = true;
		IsSelected = value;
		_suppressSelectionNotify = false;
	}

	public void ApplySelectToSubtree(bool select)
	{
		_suppressSelectionNotify = true;
		ApplySelectRecursive(this, select);
		RecalculateGroupStatesRecursive(this);
		_suppressSelectionNotify = false;
		UpdateAncestorsCheckState();
		Owner?.OnAnySheetCheckChanged();
	}

	public void RecalculateFromChildren()
	{
		if (IsGroup)
		{
			(int total, int selected) tuple = CountLeaves();
			int item = tuple.total;
			int item2 = tuple.selected;
			bool? selectedSilent;
			if (item != 0)
			{
				if (item2 != 0)
				{
					selectedSilent = ((item2 == item) ? new bool?(true) : ((bool?)null));
				}
				else
				{
					selectedSilent = false;
				}
			}
			else
			{
				selectedSilent = false;
			}
			SetSelectedSilent(selectedSilent);
		}
	}

	public void UpdateAncestorsCheckState()
	{
		for (SheetTreeNode parent = Parent; parent != null; parent = parent.Parent)
		{
			parent.RecalculateFromChildren();
		}
	}

	private (int total, int selected) CountLeaves()
	{
		int total = 0;
		int selected = 0;
		CountLeavesRecursive(this, ref total, ref selected);
		return (total: total, selected: selected);
	}

	private static void CountLeavesRecursive(SheetTreeNode node, ref int total, ref int selected)
	{
		if (node.Sheet != null)
		{
			total++;
			if (node.IsSelected == true)
			{
				selected++;
			}
		}
		foreach (SheetTreeNode child in node.Children)
		{
			CountLeavesRecursive(child, ref total, ref selected);
		}
	}

	private static void ApplySelectRecursive(SheetTreeNode node, bool select)
	{
		if (node.Sheet != null)
		{
			node.SetSelectedSilent(select);
		}
		foreach (SheetTreeNode child in node.Children)
		{
			ApplySelectRecursive(child, select);
		}
	}

	private static void RecalculateGroupStatesRecursive(SheetTreeNode node)
	{
		foreach (SheetTreeNode child in node.Children)
		{
			RecalculateGroupStatesRecursive(child);
		}
		if (node.IsGroup)
		{
			node.RecalculateFromChildren();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsSelectedChanged(bool? oldValue, bool? newValue)
	{
		if (!_suppressSelectionNotify && Owner != null)
		{
			if (IsGroup)
			{
				bool flag = oldValue != true;
				ApplySelectToSubtree(flag);
			}
			else
			{
				UpdateAncestorsCheckState();
				Owner.OnAnySheetCheckChanged();
			}
		}
	}
}
