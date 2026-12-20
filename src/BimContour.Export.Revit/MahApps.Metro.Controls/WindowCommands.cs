using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Data;
using ControlzEx;
using ControlzEx.Theming;
using MahApps.Metro.Automation.Peers;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

[StyleTypedProperty(Property = "ItemContainerStyle", StyleTargetType = typeof(WindowCommands))]
internal class WindowCommands : ToolBar
{
	public static readonly DependencyProperty ThemeProperty;

	public static readonly DependencyProperty LightTemplateProperty;

	public static readonly DependencyProperty DarkTemplateProperty;

	public static readonly DependencyProperty ShowSeparatorsProperty;

	public static readonly DependencyProperty ShowLastSeparatorProperty;

	public static readonly DependencyProperty SeparatorHeightProperty;

	internal static readonly DependencyPropertyKey ParentWindowPropertyKey;

	public static readonly DependencyProperty ParentWindowProperty;

	public string Theme
	{
		get
		{
			return (string)GetValue(ThemeProperty);
		}
		set
		{
			SetValue(ThemeProperty, value);
		}
	}

	public ControlTemplate LightTemplate
	{
		get
		{
			return (ControlTemplate)GetValue(LightTemplateProperty);
		}
		set
		{
			SetValue(LightTemplateProperty, value);
		}
	}

	public ControlTemplate DarkTemplate
	{
		get
		{
			return (ControlTemplate)GetValue(DarkTemplateProperty);
		}
		set
		{
			SetValue(DarkTemplateProperty, value);
		}
	}

	public bool ShowSeparators
	{
		get
		{
			return (bool)GetValue(ShowSeparatorsProperty);
		}
		set
		{
			SetValue(ShowSeparatorsProperty, BooleanBoxes.Box(value));
		}
	}

	public bool ShowLastSeparator
	{
		get
		{
			return (bool)GetValue(ShowLastSeparatorProperty);
		}
		set
		{
			SetValue(ShowLastSeparatorProperty, BooleanBoxes.Box(value));
		}
	}

	[TypeConverter(typeof(LengthConverter))]
	public double SeparatorHeight
	{
		get
		{
			return (double)GetValue(SeparatorHeightProperty);
		}
		set
		{
			SetValue(SeparatorHeightProperty, value);
		}
	}

	public Window ParentWindow
	{
		get
		{
			return (Window)GetValue(ParentWindowProperty);
		}
		protected set
		{
			SetValue(ParentWindowPropertyKey, value);
		}
	}

	private static void OnThemePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue == e.OldValue || !(e.NewValue is string text))
		{
			return;
		}
		WindowCommands windowCommands = (WindowCommands)d;
		if (!(text == "Light"))
		{
			if (text == "Dark" && windowCommands.DarkTemplate != null)
			{
				windowCommands.SetValue(Control.TemplateProperty, windowCommands.DarkTemplate);
			}
		}
		else if (windowCommands.LightTemplate != null)
		{
			windowCommands.SetValue(Control.TemplateProperty, windowCommands.LightTemplate);
		}
	}

	private static void OnShowSeparatorsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != e.OldValue)
		{
			((WindowCommands)d).ResetSeparators();
		}
	}

	private static void OnShowLastSeparatorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != e.OldValue)
		{
			((WindowCommands)d).ResetSeparators(reset: false);
		}
	}

	static WindowCommands()
	{
		ThemeProperty = DependencyProperty.Register("Theme", typeof(string), typeof(WindowCommands), new PropertyMetadata(ThemeManager.BaseColorLight, OnThemePropertyChanged));
		LightTemplateProperty = DependencyProperty.Register("LightTemplate", typeof(ControlTemplate), typeof(WindowCommands), new PropertyMetadata(null));
		DarkTemplateProperty = DependencyProperty.Register("DarkTemplate", typeof(ControlTemplate), typeof(WindowCommands), new PropertyMetadata(null));
		ShowSeparatorsProperty = DependencyProperty.Register("ShowSeparators", typeof(bool), typeof(WindowCommands), new FrameworkPropertyMetadata(BooleanBoxes.TrueBox, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender, OnShowSeparatorsPropertyChanged));
		ShowLastSeparatorProperty = DependencyProperty.Register("ShowLastSeparator", typeof(bool), typeof(WindowCommands), new FrameworkPropertyMetadata(BooleanBoxes.TrueBox, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender, OnShowLastSeparatorPropertyChanged));
		SeparatorHeightProperty = DependencyProperty.Register("SeparatorHeight", typeof(double), typeof(WindowCommands), new FrameworkPropertyMetadata(15.0, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
		ParentWindowPropertyKey = DependencyProperty.RegisterReadOnly("ParentWindow", typeof(Window), typeof(WindowCommands), new PropertyMetadata(null));
		ParentWindowProperty = ParentWindowPropertyKey.DependencyProperty;
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(WindowCommands), new FrameworkPropertyMetadata(typeof(WindowCommands)));
	}

	public WindowCommands()
	{
		Loaded += WindowCommandsLoaded;
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return new WindowCommandsItem();
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is WindowCommandsItem;
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		base.PrepareContainerForItemOverride(element, item);
		if (element is WindowCommandsItem windowCommandsItem)
		{
			FrameworkElement frameworkElement = item as FrameworkElement;
			if (frameworkElement == null)
			{
				windowCommandsItem.ApplyTemplate();
				frameworkElement = windowCommandsItem.ContentTemplate?.LoadContent() as FrameworkElement;
			}
			frameworkElement?.SetBinding(ControlsHelper.ContentCharacterCasingProperty, new Binding
			{
				Source = this,
				Path = new PropertyPath(ControlsHelper.ContentCharacterCasingProperty)
			});
			AttachVisibilityHandler(windowCommandsItem, item as UIElement);
			ResetSeparators();
		}
	}

	protected override void ClearContainerForItemOverride(DependencyObject element, object item)
	{
		base.ClearContainerForItemOverride(element, item);
		if (item is FrameworkElement target)
		{
			BindingOperations.ClearBinding(target, ControlsHelper.ContentCharacterCasingProperty);
		}
		DetachVisibilityHandler(element as WindowCommandsItem);
		ResetSeparators(reset: false);
	}

	private void AttachVisibilityHandler(WindowCommandsItem container, UIElement item)
	{
		if (container == null)
		{
			return;
		}
		if (item == null)
		{
			container.ApplyTemplate();
			if (!(container.ContentTemplate?.LoadContent() is UIElement))
			{
				container.Visibility = Visibility.Collapsed;
			}
		}
		else
		{
			container.Visibility = item.Visibility;
			PropertyChangeNotifier propertyChangeNotifier = new PropertyChangeNotifier(item, UIElement.VisibilityProperty);
			propertyChangeNotifier.ValueChanged += VisibilityPropertyChanged;
			container.VisibilityPropertyChangeNotifier = propertyChangeNotifier;
		}
	}

	private void DetachVisibilityHandler(WindowCommandsItem container)
	{
		if (container != null)
		{
			container.VisibilityPropertyChangeNotifier = null;
		}
	}

	private void VisibilityPropertyChanged(object sender, EventArgs e)
	{
		if (sender is UIElement uIElement)
		{
			WindowCommandsItem windowCommandsItem = GetWindowCommandsItem(uIElement);
			if (windowCommandsItem != null)
			{
				windowCommandsItem.Visibility = uIElement.Visibility;
				ResetSeparators();
			}
		}
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnItemsChanged(e);
		ResetSeparators();
	}

	private void ResetSeparators(bool reset = true)
	{
		if (Items.Count == 0)
		{
			return;
		}
		List<WindowCommandsItem> list = GetWindowCommandsItems().ToList();
		if (reset)
		{
			foreach (WindowCommandsItem item in list)
			{
				item.IsSeparatorVisible = ShowSeparators;
			}
		}
		WindowCommandsItem windowCommandsItem = list.LastOrDefault((WindowCommandsItem i) => i.IsVisible);
		if (windowCommandsItem != null)
		{
			windowCommandsItem.IsSeparatorVisible = ShowSeparators && ShowLastSeparator;
		}
	}

	private WindowCommandsItem GetWindowCommandsItem(object item)
	{
		if (item is WindowCommandsItem result)
		{
			return result;
		}
		return (WindowCommandsItem)ItemContainerGenerator.ContainerFromItem(item);
	}

	private IEnumerable<WindowCommandsItem> GetWindowCommandsItems()
	{
		foreach (object item in (IEnumerable)Items)
		{
			WindowCommandsItem windowCommandsItem = GetWindowCommandsItem(item);
			if (windowCommandsItem != null)
			{
				yield return windowCommandsItem;
			}
		}
	}

	private void WindowCommandsLoaded(object sender, RoutedEventArgs e)
	{
		Loaded -= WindowCommandsLoaded;
		ContentPresenter contentPresenter = this.TryFindParent<ContentPresenter>();
		if (contentPresenter != null)
		{
			SetCurrentValue(DockPanel.DockProperty, contentPresenter.GetValue(DockPanel.DockProperty));
		}
		if (ParentWindow == null)
		{
			Window value = this.TryFindParent<Window>();
			SetValue(ParentWindowPropertyKey, value);
		}
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		return new WindowCommandsAutomationPeer(this);
	}
}
