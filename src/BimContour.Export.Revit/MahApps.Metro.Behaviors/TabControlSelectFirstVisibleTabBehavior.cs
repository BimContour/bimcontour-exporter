using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Xaml.Behaviors;

namespace MahApps.Metro.Behaviors;

internal class TabControlSelectFirstVisibleTabBehavior : Behavior<TabControl>
{
	protected override void OnAttached()
	{
		AssociatedObject.SelectionChanged += OnSelectionChanged;
	}

	private void OnSelectionChanged(object sender, SelectionChangedEventArgs args)
	{
		List<TabItem> list = AssociatedObject.Items.Cast<TabItem>().ToList();
		if (!(AssociatedObject.SelectedItem is TabItem { Visibility: Visibility.Visible }))
		{
			TabItem tabItem2 = list.FirstOrDefault((TabItem t) => t.Visibility == Visibility.Visible);
			if (tabItem2 != null)
			{
				AssociatedObject.SelectedIndex = list.IndexOf(tabItem2);
			}
			else
			{
				AssociatedObject.SelectedItem = null;
			}
		}
	}

	protected override void OnDetaching()
	{
		AssociatedObject.SelectionChanged -= OnSelectionChanged;
	}
}
