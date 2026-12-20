using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MaterialDesignThemes.Wpf.Internal;

namespace MaterialDesignThemes.Wpf;

[DebuggerDisplay("Container for {DataContext}")]
[TemplatePart(Name = "PART_ContentPresenter", Type = typeof(TreeListViewContentPresenter))]
internal class TreeListViewItem : ListViewItem
{
	internal const string ContentPresenterPart = "PART_ContentPresenter";

	public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register("IsExpanded", typeof(bool), typeof(TreeListViewItem), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsExpandedChanged));

	public static readonly DependencyProperty HasItemsProperty = DependencyProperty.Register("HasItems", typeof(bool), typeof(TreeListViewItem), new PropertyMetadata(false));

	public static readonly DependencyProperty LevelProperty = DependencyProperty.Register("Level", typeof(int), typeof(TreeListViewItem), new PropertyMetadata(0));

	public static readonly DependencyProperty DisableExpandOnDoubleClickProperty = DependencyProperty.Register("DisableExpandOnDoubleClick", typeof(bool), typeof(TreeListViewItem), new PropertyMetadata(false));

	internal static readonly DependencyProperty ChildrenProperty = DependencyProperty.Register("Children", typeof(IEnumerable), typeof(TreeListViewItem), new PropertyMetadata(null, OnChildrenChanged));

	private TreeListViewContentPresenter? ContentPresenter { get; set; }

	private TreeListView? TreeListView { get; set; }

	public bool IsExpanded
	{
		get
		{
			return (bool)GetValue(IsExpandedProperty);
		}
		set
		{
			SetValue(IsExpandedProperty, value);
		}
	}

	public bool HasItems
	{
		get
		{
			return (bool)GetValue(HasItemsProperty);
		}
		set
		{
			SetValue(HasItemsProperty, value);
		}
	}

	public int Level
	{
		get
		{
			return (int)GetValue(LevelProperty);
		}
		set
		{
			SetValue(LevelProperty, value);
		}
	}

	public bool DisableExpandOnDoubleClick
	{
		get
		{
			return (bool)GetValue(DisableExpandOnDoubleClickProperty);
		}
		set
		{
			SetValue(DisableExpandOnDoubleClickProperty, value);
		}
	}

	internal IEnumerable? Children
	{
		get
		{
			return (IEnumerable)GetValue(ChildrenProperty);
		}
		set
		{
			SetValue(ChildrenProperty, value);
		}
	}

	public TreeListViewItem()
	{
	}

	public TreeListViewItem(TreeListView treeListView)
	{
		TreeListView = treeListView;
	}

	public IEnumerable<object?> GetChildren()
	{
		return Children?.OfType<object>() ?? Array.Empty<object>();
	}

	private static void OnIsExpandedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is TreeListViewItem { TreeListView: { } treeListView } treeListViewItem)
		{
			treeListView.ItemExpandedChanged(treeListViewItem);
		}
	}

	private static void OnChildrenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((TreeListViewItem)d).OnChildrenChanged(e);
	}

	private void OnChildrenChanged(DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue is INotifyCollectionChanged source)
		{
			CollectionChangedEventManager.RemoveHandler(source, CollectionChanged_CollectionChanged);
		}
		if (e.NewValue is INotifyCollectionChanged source2)
		{
			CollectionChangedEventManager.AddHandler(source2, CollectionChanged_CollectionChanged);
		}
		OnChildrenChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
	}

	private void CollectionChanged_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		OnChildrenChanged(e);
	}

	private void OnChildrenChanged(NotifyCollectionChangedEventArgs e)
	{
		UpdateHasChildren();
		TreeListView?.ItemsChildrenChanged(this, e);
	}

	internal void PrepareTreeListViewItem(object? item, TreeListView treeListView, int level, bool isExpanded)
	{
		Level = level;
		TreeListView = treeListView;
		Dispatcher.BeginInvoke((Action)(() =>
		{
			if (GetTemplate() is HierarchicalDataTemplate { ItemsSource: { } itemsSource })
			{
				SetBinding(ChildrenProperty, itemsSource);
			}
			IsExpanded = isExpanded;
		}));
		DataTemplate? GetTemplate()
		{
			DataTemplate? dataTemplate = ContentTemplate;
			if (dataTemplate == null)
			{
				dataTemplate = ContentTemplateSelector?.SelectTemplate(item, this);
				if (dataTemplate == null)
				{
					TreeListViewContentPresenter? contentPresenter = ContentPresenter;
					if (contentPresenter == null)
					{
						return null;
					}
					dataTemplate = contentPresenter.Template;
				}
			}
			return dataTemplate;
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ContentPresenter = GetTemplateChild("PART_ContentPresenter") as TreeListViewContentPresenter;
		TreeListViewContentPresenter contentPresenter = ContentPresenter;
		if (contentPresenter != null)
		{
			WeakEventManager<TreeListViewContentPresenter, EventArgs>.AddHandler(contentPresenter, "TemplateChanged", OnTemplateChanged);
		}
		void OnTemplateChanged(object? sender, EventArgs e)
		{
			PrepareTreeListViewItem(Content, TreeListView, Level, IsExpanded);
		}
	}

	internal void ClearTreeListViewItem(object _, TreeListView __)
	{
		if (Children is INotifyCollectionChanged source)
		{
			CollectionChangedEventManager.RemoveHandler(source, CollectionChanged_CollectionChanged);
		}
		TreeListView = null;
	}

	private void UpdateHasChildren()
	{
		SetCurrentValue(HasItemsProperty, GetChildren().Any());
	}

	protected override void OnMouseDoubleClick(MouseButtonEventArgs e)
	{
		base.OnMouseDoubleClick(e);
		if (!e.Handled && !DisableExpandOnDoubleClick && e.ChangedButton == MouseButton.Left)
		{
			IsExpanded = !IsExpanded;
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		base.OnKeyDown(e);
		if (e.Handled)
		{
			return;
		}
		switch (e.Key)
		{
		case Key.Right:
			IsExpanded = true;
			break;
		case Key.Left:
			if (IsExpanded)
			{
				IsExpanded = false;
			}
			else
			{
				TreeListView?.MoveSelectionToParent(this);
			}
			break;
		}
	}
}
