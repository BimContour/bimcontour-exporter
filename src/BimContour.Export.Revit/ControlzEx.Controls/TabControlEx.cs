using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using ControlzEx.Automation.Peers;
using ControlzEx.Internal;

namespace ControlzEx.Controls;

[TemplatePart(Name = "PART_HeaderPanel", Type = typeof(Panel))]
[TemplatePart(Name = "PART_ItemsHolder", Type = typeof(Panel))]
internal class TabControlEx : TabControl
{
	private static readonly MethodInfo updateSelectedContentMethodInfo;

	private Panel itemsHolder;

	public static readonly DependencyProperty ChildContentVisibilityProperty;

	public static readonly DependencyProperty TabPanelVisibilityProperty;

	public static readonly DependencyProperty OwningTabItemProperty;

	public static readonly DependencyProperty OwningItemProperty;

	public static readonly DependencyProperty MoveFocusToContentWhenSelectionChangesProperty;

	public bool MoveFocusToContentWhenSelectionChanges
	{
		get
		{
			return (bool)GetValue(MoveFocusToContentWhenSelectionChangesProperty);
		}
		set
		{
			SetValue(MoveFocusToContentWhenSelectionChangesProperty, value);
		}
	}

	public Visibility TabPanelVisibility
	{
		get
		{
			return (Visibility)GetValue(TabPanelVisibilityProperty);
		}
		set
		{
			SetValue(TabPanelVisibilityProperty, value);
		}
	}

	public Visibility ChildContentVisibility
	{
		get
		{
			return (Visibility)GetValue(ChildContentVisibilityProperty);
		}
		set
		{
			SetValue(ChildContentVisibilityProperty, value);
		}
	}

	[AttachedPropertyBrowsableForType(typeof(ContentPresenter))]
	public static TabItem GetOwningTabItem(DependencyObject element)
	{
		return (TabItem)element.GetValue(OwningTabItemProperty);
	}

	public static void SetOwningTabItem(DependencyObject element, TabItem value)
	{
		element.SetValue(OwningTabItemProperty, value);
	}

	public static void SetOwningItem(DependencyObject element, object value)
	{
		element.SetValue(OwningItemProperty, value);
	}

	[AttachedPropertyBrowsableForType(typeof(ContentPresenter))]
	public static object GetOwningItem(DependencyObject element)
	{
		return element.GetValue(OwningItemProperty);
	}

	static TabControlEx()
	{
		updateSelectedContentMethodInfo = typeof(TabControl).GetMethod("UpdateSelectedContent", BindingFlags.Instance | BindingFlags.NonPublic);
		ChildContentVisibilityProperty = DependencyProperty.Register("ChildContentVisibility", typeof(Visibility), typeof(TabControlEx), new PropertyMetadata(Visibility.Visible));
		TabPanelVisibilityProperty = DependencyProperty.Register("TabPanelVisibility", typeof(Visibility), typeof(TabControlEx), new PropertyMetadata(Visibility.Visible));
		OwningTabItemProperty = DependencyProperty.RegisterAttached("OwningTabItem", typeof(TabItem), typeof(TabControlEx), new PropertyMetadata((object)null));
		OwningItemProperty = DependencyProperty.RegisterAttached("OwningItem", typeof(object), typeof(TabControlEx), new PropertyMetadata((object)null));
		MoveFocusToContentWhenSelectionChangesProperty = DependencyProperty.Register("MoveFocusToContentWhenSelectionChanges", typeof(bool), typeof(TabControlEx), new PropertyMetadata(false));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(TabControlEx), new FrameworkPropertyMetadata(typeof(TabControlEx)));
	}

	public TabControlEx()
	{
		Loaded += HandleTabControlExLoaded;
		Unloaded += HandleTabControlExUnloaded;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ClearItemsHolder();
		itemsHolder = Template.FindName("PART_ItemsHolder", this) as Panel;
		RefreshItemsHolder();
	}

	protected override void OnInitialized(EventArgs e)
	{
		base.OnInitialized(e);
		ItemContainerGenerator.StatusChanged += OnGeneratorStatusChanged;
		ItemContainerGenerator.ItemsChanged += OnGeneratorItemsChanged;
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnItemsChanged(e);
		if (itemsHolder == null)
		{
			return;
		}
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Reset:
			RefreshItemsHolder();
			break;
		case NotifyCollectionChangedAction.Add:
		case NotifyCollectionChangedAction.Remove:
			if (e.OldItems != null)
			{
				foreach (object oldItem in e.OldItems)
				{
					ContentPresenter contentPresenter = FindChildContentPresenter(oldItem, null);
					if (contentPresenter != null)
					{
						itemsHolder.Children.Remove(contentPresenter);
					}
				}
			}
			UpdateSelectedContent();
			break;
		case NotifyCollectionChangedAction.Replace:
			RefreshItemsHolder();
			break;
		case NotifyCollectionChangedAction.Move:
			break;
		}
	}

	protected override void OnSelectionChanged(SelectionChangedEventArgs e)
	{
		if (itemsHolder == null)
		{
			base.OnSelectionChanged(e);
			return;
		}
		if (FrameworkAppContextSwitches.SelectionPropertiesCanLagBehindSelectionChangedEvent)
		{
			RaiseSelectionChangedEvent(e);
			if (IsKeyboardFocusWithin)
			{
				GetSelectedTabItem()?.SetFocus();
			}
			UpdateSelectedContent();
		}
		else
		{
			bool isKeyboardFocusWithin = IsKeyboardFocusWithin;
			UpdateSelectedContent();
			if (isKeyboardFocusWithin)
			{
				GetSelectedTabItem()?.SetFocus();
			}
			RaiseSelectionChangedEvent(e);
		}
		if (AutomationPeer.ListenerExists(AutomationEvents.SelectionPatternOnInvalidated) || AutomationPeer.ListenerExists(AutomationEvents.SelectionItemPatternOnElementSelected) || AutomationPeer.ListenerExists(AutomationEvents.SelectionItemPatternOnElementAddedToSelection) || AutomationPeer.ListenerExists(AutomationEvents.SelectionItemPatternOnElementRemovedFromSelection))
		{
			(UIElementAutomationPeer.CreatePeerForElement(this) as TabControlAutomationPeer)?.RaiseSelectionEvents(e);
		}
	}

	private void RaiseSelectionChangedEvent(SelectionChangedEventArgs e)
	{
		RaiseEvent(e);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (e.Key == Key.Tab && (e.KeyboardDevice.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
		{
			KeyboardNavigationMode controlTabNavigation = KeyboardNavigation.GetControlTabNavigation(this);
			if (controlTabNavigation != KeyboardNavigationMode.Cycle && controlTabNavigation != KeyboardNavigationMode.Continue)
			{
				return;
			}
		}
		base.OnKeyDown(e);
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		if (itemsHolder == null)
		{
			return base.OnCreateAutomationPeer();
		}
		return new TabControlExAutomationPeer(this);
	}

	public TabItem GetSelectedTabItem()
	{
		object selectedItem = SelectedItem;
		if (selectedItem == null)
		{
			return null;
		}
		TabItem tabItem = selectedItem as TabItem;
		if (tabItem == null)
		{
			tabItem = ItemContainerGenerator.ContainerFromIndex(SelectedIndex) as TabItem;
			if (tabItem == null || selectedItem != ItemContainerGenerator.ItemFromContainer(tabItem))
			{
				tabItem = ItemContainerGenerator.ContainerFromItem(selectedItem) as TabItem;
			}
		}
		return tabItem;
	}

	private void ClearItemsHolder()
	{
		if (itemsHolder == null)
		{
			return;
		}
		foreach (object child in itemsHolder.Children)
		{
			ContentPresenter contentPresenter = child as ContentPresenter;
			contentPresenter?.ClearValue(OwningItemProperty);
			contentPresenter?.ClearValue(OwningTabItemProperty);
		}
		itemsHolder.Children.Clear();
	}

	private void RefreshItemsHolder()
	{
		ClearItemsHolder();
		UpdateSelectedContent();
	}

	private void HandleTabControlExLoaded(object sender, RoutedEventArgs e)
	{
		RefreshItemsHolder();
	}

	private void HandleTabControlExUnloaded(object sender, RoutedEventArgs e)
	{
		ClearItemsHolder();
	}

	private void OnGeneratorStatusChanged(object sender, EventArgs e)
	{
		if (ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
		{
			UpdateSelectedContent();
		}
	}

	private void OnGeneratorItemsChanged(object sender, ItemsChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			RefreshItemsHolder();
		}
	}

	private void UpdateSelectedContent()
	{
		if (itemsHolder == null)
		{
			return;
		}
		updateSelectedContentMethodInfo.Invoke(this, null);
		TabItem selectedTabItem = GetSelectedTabItem();
		if (selectedTabItem != null)
		{
			CreateChildContentPresenterIfRequired(SelectedItem, selectedTabItem);
		}
		foreach (ContentPresenter child in itemsHolder.Children)
		{
			TabItem tabItem = ((TabItem)ItemContainerGenerator.ContainerFromItem(GetOwningItem(child))) ?? GetOwningTabItem(child);
			if (tabItem.IsSelected)
			{
				child.Visibility = Visibility.Visible;
				child.HorizontalAlignment = tabItem.HorizontalContentAlignment;
				child.VerticalAlignment = tabItem.VerticalContentAlignment;
				if (tabItem.ContentTemplate == null && tabItem.ContentTemplateSelector == null && tabItem.ContentStringFormat == null)
				{
					child.ContentTemplate = ContentTemplate;
					child.ContentTemplateSelector = ContentTemplateSelector;
					child.ContentStringFormat = ContentStringFormat;
				}
				else
				{
					child.ContentTemplate = tabItem.ContentTemplate;
					child.ContentTemplateSelector = tabItem.ContentTemplateSelector;
					child.ContentStringFormat = tabItem.ContentStringFormat;
				}
			}
			else
			{
				child.Visibility = Visibility.Collapsed;
			}
			if (MoveFocusToContentWhenSelectionChanges)
			{
				MoveFocusToContent(child, tabItem);
			}
		}
	}

	private void CreateChildContentPresenterIfRequired(object item, TabItem tabItem)
	{
		if (item != null && FindChildContentPresenter(item, tabItem) == null)
		{
			ContentPresenter contentPresenter = new ContentPresenter();
			contentPresenter.Content = ((item is TabItem tabItem2) ? tabItem2.Content : item);
			contentPresenter.Visibility = Visibility.Collapsed;
			ContentPresenter element = contentPresenter;
			TabItem tabItem3 = (item as TabItem) ?? ((TabItem)ItemContainerGenerator.ContainerFromItem(item));
			if (tabItem3 == null)
			{
				throw new Exception("No owning TabItem could be found.");
			}
			SetOwningItem(element, item);
			SetOwningTabItem(element, tabItem3);
			itemsHolder.Children.Add(element);
		}
	}

	public ContentPresenter FindChildContentPresenter(object item, TabItem tabItem)
	{
		if (item == null)
		{
			return null;
		}
		if (itemsHolder == null)
		{
			return null;
		}
		List<ContentPresenter> source = itemsHolder.Children.OfType<ContentPresenter>().ToList();
		if (tabItem != null)
		{
			return source.FirstOrDefault((ContentPresenter contentPresenter) => GetOwningTabItem(contentPresenter) == tabItem) ?? source.FirstOrDefault((ContentPresenter contentPresenter) => GetOwningItem(contentPresenter) == item);
		}
		return source.FirstOrDefault((ContentPresenter contentPresenter) => GetOwningItem(contentPresenter) == item) ?? source.FirstOrDefault((ContentPresenter contentPresenter) => contentPresenter.Content == item);
	}

	private void MoveFocusToContent(ContentPresenter contentPresenter, TabItem tabItem)
	{
		if (contentPresenter.Visibility != Visibility.Visible || contentPresenter.IsKeyboardFocusWithin)
		{
			return;
		}
		ContentPresenter presenter = contentPresenter;
		Dispatcher.BeginInvoke(DispatcherPriority.Input, (Action)(() =>
		{
			tabItem.BringIntoView();
			presenter.BringIntoView();
			if (!presenter.IsKeyboardFocusWithin)
			{
				presenter.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
			}
		}));
	}
}
