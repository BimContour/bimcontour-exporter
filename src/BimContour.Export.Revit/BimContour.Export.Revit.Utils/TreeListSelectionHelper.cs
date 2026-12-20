using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BimContour.Export.Revit.Models.Tree;

namespace BimContour.Export.Revit.Utils;

public static class TreeListSelectionHelper
{
	public static void SelectItemUnderMouse(DependencyObject source, TreeList tree)
	{
		if (tree == null || source == null)
		{
			return;
		}
		TreeListItem treeListItem = FindAncestor<TreeListItem>(source);
		if (treeListItem?.Node == null)
		{
			return;
		}
		if (!tree.SelectedItems.Contains(treeListItem.Node))
		{
			if ((Keyboard.Modifiers & ModifierKeys.Control) == 0)
			{
				tree.SelectedItems.Clear();
			}
			treeListItem.IsSelected = true;
		}
		treeListItem.Focus();
	}

	private static T FindAncestor<T>(DependencyObject current) where T : DependencyObject
	{
		while (current != null)
		{
			if (current is T result)
			{
				return result;
			}
			current = VisualTreeHelper.GetParent(current);
		}
		return null;
	}
}
