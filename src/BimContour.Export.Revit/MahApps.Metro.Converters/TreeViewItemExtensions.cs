using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Converters;

internal static class TreeViewItemExtensions
{
	public static int GetDepth(this TreeViewItem item)
	{
		return item.GetAncestors().TakeWhile((DependencyObject e) => !(e is TreeView)).OfType<TreeViewItem>()
			.Count();
	}
}
