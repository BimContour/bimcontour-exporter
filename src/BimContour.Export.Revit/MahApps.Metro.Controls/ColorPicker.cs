using System;
using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace MahApps.Metro.Controls;

[TemplatePart(Name = "PART_Popup", Type = typeof(Popup))]
[TemplatePart(Name = "PART_ColorPaletteStandard", Type = typeof(ColorPalette))]
[TemplatePart(Name = "PART_ColorPaletteAvailable", Type = typeof(ColorPalette))]
[TemplatePart(Name = "PART_ColorPaletteCustom01", Type = typeof(ColorPalette))]
[TemplatePart(Name = "PART_ColorPaletteCustom02", Type = typeof(ColorPalette))]
[TemplatePart(Name = "PART_ColorPaletteRecent", Type = typeof(ColorPalette))]
[TemplatePart(Name = "PART_PopupTabControl", Type = typeof(TabControl))]
[TemplatePart(Name = "PART_ColorPalettesTab", Type = typeof(TabItem))]
[TemplatePart(Name = "PART_AdvancedTab", Type = typeof(TabItem))]
[StyleTypedProperty(Property = "StandardColorPaletteStyle", StyleTargetType = typeof(ColorPalette))]
[StyleTypedProperty(Property = "AvailableColorPaletteStyle", StyleTargetType = typeof(ColorPalette))]
[StyleTypedProperty(Property = "CustomColorPalette01Style", StyleTargetType = typeof(ColorPalette))]
[StyleTypedProperty(Property = "RecentColorPaletteStyle", StyleTargetType = typeof(ColorPalette))]
[StyleTypedProperty(Property = "CustomColorPalette02Style", StyleTargetType = typeof(ColorPalette))]
[StyleTypedProperty(Property = "TabControlStyle", StyleTargetType = typeof(TabControl))]
[StyleTypedProperty(Property = "TabItemStyle", StyleTargetType = typeof(TabItem))]
internal class ColorPicker : ColorPickerBase
{
	private Popup PART_Popup;

	private ColorPalette PART_ColorPaletteStandard;

	private ColorPalette PART_ColorPaletteAvailable;

	private ColorPalette PART_ColorPaletteCustom01;

	private ColorPalette PART_ColorPaletteCustom02;

	private ColorPalette PART_ColorPaletteRecent;

	private TabControl PART_PopupTabControl;

	private TabItem PART_ColorPalettesTab;

	private TabItem PART_AdvancedTab;

	public static readonly RoutedEvent DropDownClosedEvent;

	public static readonly RoutedEvent DropDownOpenedEvent;

	public static readonly DependencyProperty DropDownHeightProperty;

	public static readonly DependencyProperty DropDownWidthProperty;

	public static readonly DependencyProperty IsDropDownOpenProperty;

	public static readonly DependencyProperty SelectedColorTemplateProperty;

	public static readonly DependencyProperty AddToRecentColorsTriggerProperty;

	public static readonly DependencyProperty IsAvailableColorPaletteVisibleProperty;

	public static readonly DependencyProperty AvailableColorPaletteHeaderProperty;

	public static readonly DependencyProperty AvailableColorPaletteHeaderTemplateProperty;

	public static readonly DependencyProperty AvailableColorPaletteItemsSourceProperty;

	public static readonly DependencyProperty AvailableColorPaletteStyleProperty;

	public static readonly DependencyProperty IsCustomColorPalette01VisibleProperty;

	public static readonly DependencyProperty CustomColorPalette01HeaderProperty;

	public static readonly DependencyProperty CustomColorPalette01HeaderTemplateProperty;

	public static readonly DependencyProperty CustomColorPalette01ItemsSourceProperty;

	public static readonly DependencyProperty CustomColorPalette01StyleProperty;

	public static readonly DependencyProperty IsCustomColorPalette02VisibleProperty;

	public static readonly DependencyProperty CustomColorPalette02HeaderProperty;

	public static readonly DependencyProperty CustomColorPalette02HeaderTemplateProperty;

	public static readonly DependencyProperty CustomColorPalette02ItemsSourceProperty;

	public static readonly DependencyProperty CustomColorPalette02StyleProperty;

	public static readonly DependencyProperty IsRecentColorPaletteVisibleProperty;

	public static readonly DependencyProperty RecentColorPaletteHeaderProperty;

	public static readonly DependencyProperty RecentColorPaletteHeaderTemplateProperty;

	public static readonly DependencyProperty RecentColorPaletteItemsSourceProperty;

	public static readonly DependencyProperty RecentColorPaletteStyleProperty;

	public static readonly DependencyProperty IsStandardColorPaletteVisibleProperty;

	public static readonly DependencyProperty StandardColorPaletteHeaderProperty;

	public static readonly DependencyProperty StandardColorPaletteHeaderTemplateProperty;

	public static readonly DependencyProperty StandardColorPaletteItemsSourceProperty;

	public static readonly DependencyProperty StandardColorPaletteStyleProperty;

	public static readonly DependencyProperty TabControlStyleProperty;

	public static readonly DependencyProperty TabItemStyleProperty;

	public static readonly DependencyProperty ColorPalettesTabHeaderProperty;

	public static readonly DependencyProperty ColorPalettesTabHeaderTemplateProperty;

	public static readonly DependencyProperty IsColorPalettesTabVisibleProperty;

	public static readonly DependencyProperty AdvancedTabHeaderProperty;

	public static readonly DependencyProperty AdvancedTabHeaderTemplateProperty;

	public static readonly DependencyProperty IsAdvancedTabVisibleProperty;

	public double DropDownHeight
	{
		get
		{
			return (double)GetValue(DropDownHeightProperty);
		}
		set
		{
			SetValue(DropDownHeightProperty, value);
		}
	}

	[Bindable(true)]
	[Category("Layout")]
	[TypeConverter(typeof(LengthConverter))]
	public double DropDownWidth
	{
		get
		{
			return (double)GetValue(DropDownWidthProperty);
		}
		set
		{
			SetValue(DropDownWidthProperty, value);
		}
	}

	[Bindable(true)]
	[Browsable(false)]
	[Category("Appearance")]
	public bool IsDropDownOpen
	{
		get
		{
			return (bool)GetValue(IsDropDownOpenProperty);
		}
		set
		{
			SetValue(IsDropDownOpenProperty, value);
		}
	}

	public DataTemplate SelectedColorTemplate
	{
		get
		{
			return (DataTemplate)GetValue(SelectedColorTemplateProperty);
		}
		set
		{
			SetValue(SelectedColorTemplateProperty, value);
		}
	}

	public AddToRecentColorsTrigger AddToRecentColorsTrigger
	{
		get
		{
			return (AddToRecentColorsTrigger)GetValue(AddToRecentColorsTriggerProperty);
		}
		set
		{
			SetValue(AddToRecentColorsTriggerProperty, value);
		}
	}

	public bool IsAvailableColorPaletteVisible
	{
		get
		{
			return (bool)GetValue(IsAvailableColorPaletteVisibleProperty);
		}
		set
		{
			SetValue(IsAvailableColorPaletteVisibleProperty, value);
		}
	}

	public object AvailableColorPaletteHeader
	{
		get
		{
			return GetValue(AvailableColorPaletteHeaderProperty);
		}
		set
		{
			SetValue(AvailableColorPaletteHeaderProperty, value);
		}
	}

	public DataTemplate AvailableColorPaletteHeaderTemplate
	{
		get
		{
			return (DataTemplate)GetValue(AvailableColorPaletteHeaderTemplateProperty);
		}
		set
		{
			SetValue(AvailableColorPaletteHeaderTemplateProperty, value);
		}
	}

	public IEnumerable AvailableColorPaletteItemsSource
	{
		get
		{
			return (IEnumerable)GetValue(AvailableColorPaletteItemsSourceProperty);
		}
		set
		{
			SetValue(AvailableColorPaletteItemsSourceProperty, value);
		}
	}

	public Style AvailableColorPaletteStyle
	{
		get
		{
			return (Style)GetValue(AvailableColorPaletteStyleProperty);
		}
		set
		{
			SetValue(AvailableColorPaletteStyleProperty, value);
		}
	}

	public bool IsCustomColorPalette01Visible
	{
		get
		{
			return (bool)GetValue(IsCustomColorPalette01VisibleProperty);
		}
		set
		{
			SetValue(IsCustomColorPalette01VisibleProperty, value);
		}
	}

	public object CustomColorPalette01Header
	{
		get
		{
			return GetValue(CustomColorPalette01HeaderProperty);
		}
		set
		{
			SetValue(CustomColorPalette01HeaderProperty, value);
		}
	}

	public DataTemplate CustomColorPalette01HeaderTemplate
	{
		get
		{
			return (DataTemplate)GetValue(CustomColorPalette01HeaderTemplateProperty);
		}
		set
		{
			SetValue(CustomColorPalette01HeaderTemplateProperty, value);
		}
	}

	public IEnumerable CustomColorPalette01ItemsSource
	{
		get
		{
			return (IEnumerable)GetValue(CustomColorPalette01ItemsSourceProperty);
		}
		set
		{
			SetValue(CustomColorPalette01ItemsSourceProperty, value);
		}
	}

	public Style CustomColorPalette01Style
	{
		get
		{
			return (Style)GetValue(CustomColorPalette01StyleProperty);
		}
		set
		{
			SetValue(CustomColorPalette01StyleProperty, value);
		}
	}

	public bool IsCustomColorPalette02Visible
	{
		get
		{
			return (bool)GetValue(IsCustomColorPalette02VisibleProperty);
		}
		set
		{
			SetValue(IsCustomColorPalette02VisibleProperty, value);
		}
	}

	public object CustomColorPalette02Header
	{
		get
		{
			return GetValue(CustomColorPalette02HeaderProperty);
		}
		set
		{
			SetValue(CustomColorPalette02HeaderProperty, value);
		}
	}

	public DataTemplate CustomColorPalette02HeaderTemplate
	{
		get
		{
			return (DataTemplate)GetValue(CustomColorPalette02HeaderTemplateProperty);
		}
		set
		{
			SetValue(CustomColorPalette02HeaderTemplateProperty, value);
		}
	}

	public IEnumerable CustomColorPalette02ItemsSource
	{
		get
		{
			return (IEnumerable)GetValue(CustomColorPalette02ItemsSourceProperty);
		}
		set
		{
			SetValue(CustomColorPalette02ItemsSourceProperty, value);
		}
	}

	public Style CustomColorPalette02Style
	{
		get
		{
			return (Style)GetValue(CustomColorPalette02StyleProperty);
		}
		set
		{
			SetValue(CustomColorPalette02StyleProperty, value);
		}
	}

	public bool IsRecentColorPaletteVisible
	{
		get
		{
			return (bool)GetValue(IsRecentColorPaletteVisibleProperty);
		}
		set
		{
			SetValue(IsRecentColorPaletteVisibleProperty, value);
		}
	}

	public object RecentColorPaletteHeader
	{
		get
		{
			return GetValue(RecentColorPaletteHeaderProperty);
		}
		set
		{
			SetValue(RecentColorPaletteHeaderProperty, value);
		}
	}

	public DataTemplate RecentColorPaletteHeaderTemplate
	{
		get
		{
			return (DataTemplate)GetValue(RecentColorPaletteHeaderTemplateProperty);
		}
		set
		{
			SetValue(RecentColorPaletteHeaderTemplateProperty, value);
		}
	}

	public IEnumerable RecentColorPaletteItemsSource
	{
		get
		{
			return (IEnumerable)GetValue(RecentColorPaletteItemsSourceProperty);
		}
		set
		{
			SetValue(RecentColorPaletteItemsSourceProperty, value);
		}
	}

	public Style RecentColorPaletteStyle
	{
		get
		{
			return (Style)GetValue(RecentColorPaletteStyleProperty);
		}
		set
		{
			SetValue(RecentColorPaletteStyleProperty, value);
		}
	}

	public bool IsStandardColorPaletteVisible
	{
		get
		{
			return (bool)GetValue(IsStandardColorPaletteVisibleProperty);
		}
		set
		{
			SetValue(IsStandardColorPaletteVisibleProperty, value);
		}
	}

	public object StandardColorPaletteHeader
	{
		get
		{
			return GetValue(StandardColorPaletteHeaderProperty);
		}
		set
		{
			SetValue(StandardColorPaletteHeaderProperty, value);
		}
	}

	public object StandardColorPaletteHeaderTemplate
	{
		get
		{
			return GetValue(StandardColorPaletteHeaderTemplateProperty);
		}
		set
		{
			SetValue(StandardColorPaletteHeaderTemplateProperty, value);
		}
	}

	public IEnumerable StandardColorPaletteItemsSource
	{
		get
		{
			return (IEnumerable)GetValue(StandardColorPaletteItemsSourceProperty);
		}
		set
		{
			SetValue(StandardColorPaletteItemsSourceProperty, value);
		}
	}

	public Style StandardColorPaletteStyle
	{
		get
		{
			return (Style)GetValue(StandardColorPaletteStyleProperty);
		}
		set
		{
			SetValue(StandardColorPaletteStyleProperty, value);
		}
	}

	public Style TabControlStyle
	{
		get
		{
			return (Style)GetValue(TabControlStyleProperty);
		}
		set
		{
			SetValue(TabControlStyleProperty, value);
		}
	}

	public Style TabItemStyle
	{
		get
		{
			return (Style)GetValue(TabItemStyleProperty);
		}
		set
		{
			SetValue(TabItemStyleProperty, value);
		}
	}

	public object ColorPalettesTabHeader
	{
		get
		{
			return GetValue(ColorPalettesTabHeaderProperty);
		}
		set
		{
			SetValue(ColorPalettesTabHeaderProperty, value);
		}
	}

	public DataTemplate ColorPalettesTabHeaderTemplate
	{
		get
		{
			return (DataTemplate)GetValue(ColorPalettesTabHeaderTemplateProperty);
		}
		set
		{
			SetValue(ColorPalettesTabHeaderTemplateProperty, value);
		}
	}

	public bool IsColorPalettesTabVisible
	{
		get
		{
			return (bool)GetValue(IsColorPalettesTabVisibleProperty);
		}
		set
		{
			SetValue(IsColorPalettesTabVisibleProperty, value);
		}
	}

	public object AdvancedTabHeader
	{
		get
		{
			return GetValue(AdvancedTabHeaderProperty);
		}
		set
		{
			SetValue(AdvancedTabHeaderProperty, value);
		}
	}

	public DataTemplate AdvancedTabHeaderTemplate
	{
		get
		{
			return (DataTemplate)GetValue(AdvancedTabHeaderTemplateProperty);
		}
		set
		{
			SetValue(AdvancedTabHeaderTemplateProperty, value);
		}
	}

	public bool IsAdvancedTabVisible
	{
		get
		{
			return (bool)GetValue(IsAdvancedTabVisibleProperty);
		}
		set
		{
			SetValue(IsAdvancedTabVisibleProperty, value);
		}
	}

	public event EventHandler<EventArgs> DropDownClosed
	{
		add
		{
			AddHandler(DropDownClosedEvent, value);
		}
		remove
		{
			RemoveHandler(DropDownClosedEvent, value);
		}
	}

	public event EventHandler<EventArgs> DropDownOpened
	{
		add
		{
			AddHandler(DropDownOpenedEvent, value);
		}
		remove
		{
			RemoveHandler(DropDownOpenedEvent, value);
		}
	}

	public override void OnApplyTemplate()
	{
		if (PART_ColorPaletteStandard != null)
		{
			PART_ColorPaletteStandard.SelectionChanged -= ColorPalette_SelectionChanged;
		}
		if (PART_ColorPaletteAvailable != null)
		{
			PART_ColorPaletteAvailable.SelectionChanged -= ColorPalette_SelectionChanged;
		}
		if (PART_ColorPaletteCustom01 != null)
		{
			PART_ColorPaletteCustom01.SelectionChanged -= ColorPalette_SelectionChanged;
		}
		if (PART_ColorPaletteCustom02 != null)
		{
			PART_ColorPaletteCustom02.SelectionChanged -= ColorPalette_SelectionChanged;
		}
		if (PART_ColorPaletteRecent != null)
		{
			PART_ColorPaletteRecent.SelectionChanged -= ColorPalette_SelectionChanged;
		}
		base.OnApplyTemplate();
		PART_Popup = GetTemplateChild("PART_Popup") as Popup;
		PART_ColorPaletteStandard = GetTemplateChild("PART_ColorPaletteStandard") as ColorPalette;
		PART_ColorPaletteAvailable = GetTemplateChild("PART_ColorPaletteAvailable") as ColorPalette;
		PART_ColorPaletteCustom01 = GetTemplateChild("PART_ColorPaletteCustom01") as ColorPalette;
		PART_ColorPaletteCustom02 = GetTemplateChild("PART_ColorPaletteCustom02") as ColorPalette;
		PART_ColorPaletteRecent = GetTemplateChild("PART_ColorPaletteRecent") as ColorPalette;
		PART_PopupTabControl = GetTemplateChild("PART_PopupTabControl") as TabControl;
		PART_ColorPalettesTab = GetTemplateChild("PART_ColorPalettesTab") as TabItem;
		PART_AdvancedTab = GetTemplateChild("PART_AdvancedTab") as TabItem;
		if (PART_ColorPaletteStandard != null)
		{
			PART_ColorPaletteStandard.SelectionChanged += ColorPalette_SelectionChanged;
		}
		if (PART_ColorPaletteAvailable != null)
		{
			PART_ColorPaletteAvailable.SelectionChanged += ColorPalette_SelectionChanged;
		}
		if (PART_ColorPaletteCustom01 != null)
		{
			PART_ColorPaletteCustom01.SelectionChanged += ColorPalette_SelectionChanged;
		}
		if (PART_ColorPaletteCustom02 != null)
		{
			PART_ColorPaletteCustom02.SelectionChanged += ColorPalette_SelectionChanged;
		}
		if (PART_ColorPaletteRecent != null)
		{
			PART_ColorPaletteRecent.SelectionChanged += ColorPalette_SelectionChanged;
		}
		ValidateTabItems();
	}

	internal override void OnSelectedColorChanged(Color? oldValue, Color? newValue)
	{
		base.OnSelectedColorChanged(newValue, oldValue);
		PART_ColorPaletteAvailable?.SetCurrentValue(Selector.SelectedValueProperty, newValue);
		PART_ColorPaletteStandard?.SetCurrentValue(Selector.SelectedValueProperty, newValue);
		PART_ColorPaletteCustom01?.SetCurrentValue(Selector.SelectedValueProperty, newValue);
		PART_ColorPaletteCustom02?.SetCurrentValue(Selector.SelectedValueProperty, newValue);
		PART_ColorPaletteRecent?.SetCurrentValue(Selector.SelectedValueProperty, newValue);
		if (AddToRecentColorsTrigger == AddToRecentColorsTrigger.SelectedColorChanged && SelectedColor.HasValue)
		{
			BuildInColorPalettes.AddColorToRecentColors(newValue, RecentColorPaletteItemsSource, BuildInColorPalettes.GetMaximumRecentColorsCount(this));
		}
	}

	private void ColorPalette_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ColorPalette colorPalette && !ColorIsUpdating)
		{
			SetCurrentValue(ColorPickerBase.SelectedColorProperty, colorPalette.SelectedItem as Color?);
		}
	}

	private static void OnIsDropDownOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ColorPicker colorPicker = d as ColorPicker;
		if (colorPicker == null)
		{
			return;
		}
		if ((bool)e.NewValue)
		{
			colorPicker.RaiseEvent(new RoutedEventArgs(DropDownOpenedEvent));
			Action method = () =>
			{
				colorPicker.Focus();
				Mouse.Capture(colorPicker, CaptureMode.SubTree);
				colorPicker.ValidateTabItems();
				if (colorPicker.PART_PopupTabControl.SelectedItem == colorPicker.PART_ColorPalettesTab)
				{
					if (colorPicker.IsStandardColorPaletteVisible && colorPicker.PART_ColorPaletteStandard != null)
					{
						colorPicker.PART_ColorPaletteStandard.FocusSelectedItem();
					}
					else if (colorPicker.IsAvailableColorPaletteVisible && colorPicker.PART_ColorPaletteAvailable != null)
					{
						colorPicker.PART_ColorPaletteAvailable.FocusSelectedItem();
					}
					else if (colorPicker.IsCustomColorPalette01Visible && colorPicker.PART_ColorPaletteCustom01 != null)
					{
						colorPicker.PART_ColorPaletteCustom01.FocusSelectedItem();
					}
					else if (colorPicker.IsCustomColorPalette02Visible && colorPicker.PART_ColorPaletteCustom02 != null)
					{
						colorPicker.PART_ColorPaletteCustom02.FocusSelectedItem();
					}
					else if (colorPicker.IsRecentColorPaletteVisible && colorPicker.PART_ColorPaletteRecent != null)
					{
						colorPicker.PART_ColorPaletteRecent.FocusSelectedItem();
					}
				}
				else if (colorPicker.PART_PopupTabControl.SelectedItem == colorPicker.PART_AdvancedTab)
				{
					colorPicker.PART_AdvancedTab.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
				}
			};
			colorPicker.Dispatcher.BeginInvoke(DispatcherPriority.Send, method);
		}
		else
		{
			colorPicker.RaiseEvent(new RoutedEventArgs(DropDownClosedEvent));
			if (Mouse.Captured == colorPicker)
			{
				Mouse.Capture(null);
			}
			if (colorPicker.AddToRecentColorsTrigger == AddToRecentColorsTrigger.ColorPickerClosed && colorPicker.SelectedColor.HasValue)
			{
				BuildInColorPalettes.AddColorToRecentColors(colorPicker.SelectedColor, colorPicker.RecentColorPaletteItemsSource, BuildInColorPalettes.GetMaximumRecentColorsCount(colorPicker));
			}
		}
	}

	private static void OnLostMouseCapture(object sender, MouseEventArgs e)
	{
		ColorPicker colorPicker = (ColorPicker)sender;
		if (Mouse.Captured == colorPicker)
		{
			return;
		}
		if (e.OriginalSource == colorPicker)
		{
			if (Mouse.Captured == null || !(Mouse.Captured as DependencyObject).IsDescendantOf(colorPicker))
			{
				colorPicker.Close();
			}
		}
		else if ((e.OriginalSource as DependencyObject).IsDescendantOf(colorPicker))
		{
			if (colorPicker.IsDropDownOpen && Mouse.Captured == null)
			{
				Mouse.Capture(colorPicker, CaptureMode.SubTree);
				e.Handled = true;
			}
		}
		else
		{
			colorPicker.Close();
		}
	}

	private static void OnMouseDown(object sender, MouseButtonEventArgs e)
	{
		ColorPicker colorPicker = (ColorPicker)sender;
		ContextMenu contextMenu = colorPicker.ContextMenu;
		if ((contextMenu == null || !contextMenu.IsOpen) && !colorPicker.IsKeyboardFocusWithin)
		{
			colorPicker.Focus();
		}
		e.Handled = true;
		if (Mouse.Captured == colorPicker && e.OriginalSource == colorPicker)
		{
			colorPicker.Close();
		}
	}

	private void Close()
	{
		if (IsDropDownOpen)
		{
			SetCurrentValue(IsDropDownOpenProperty, false);
		}
	}

	private static void OnIsTabVisiblePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ColorPicker { IsInitialized: not false } colorPicker)
		{
			colorPicker.ValidateTabItems();
		}
	}

	private void ValidateTabItems()
	{
		if (!IsAdvancedTabVisible && !IsColorPalettesTabVisible)
		{
			PART_PopupTabControl.SelectedIndex = -1;
		}
		else if (PART_PopupTabControl.SelectedItem == PART_ColorPalettesTab && !IsColorPalettesTabVisible)
		{
			PART_PopupTabControl.SelectedItem = PART_AdvancedTab;
		}
		else if (PART_PopupTabControl.SelectedItem == PART_AdvancedTab && !IsAdvancedTabVisible)
		{
			PART_PopupTabControl.SelectedItem = PART_ColorPalettesTab;
		}
		else if (IsColorPalettesTabVisible)
		{
			PART_ColorPalettesTab.IsSelected = true;
		}
		else if (IsAdvancedTabVisible)
		{
			PART_AdvancedTab.IsSelected = true;
		}
	}

	static ColorPicker()
	{
		DropDownClosedEvent = EventManager.RegisterRoutedEvent("DropDownClosed", RoutingStrategy.Bubble, typeof(EventHandler<EventArgs>), typeof(ColorPicker));
		DropDownOpenedEvent = EventManager.RegisterRoutedEvent("DropDownOpened", RoutingStrategy.Bubble, typeof(EventHandler<EventArgs>), typeof(ColorPicker));
		DropDownHeightProperty = DependencyProperty.Register("DropDownHeight", typeof(double), typeof(ColorPicker), new PropertyMetadata(300.0));
		DropDownWidthProperty = DependencyProperty.Register("DropDownWidth", typeof(double), typeof(ColorPicker), new PropertyMetadata(300.0));
		IsDropDownOpenProperty = DependencyProperty.Register("IsDropDownOpen", typeof(bool), typeof(ColorPicker), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsDropDownOpenChanged));
		SelectedColorTemplateProperty = DependencyProperty.Register("SelectedColorTemplate", typeof(DataTemplate), typeof(ColorPicker), new PropertyMetadata(null));
		AddToRecentColorsTriggerProperty = DependencyProperty.Register("AddToRecentColorsTrigger", typeof(AddToRecentColorsTrigger), typeof(ColorPicker), new PropertyMetadata(AddToRecentColorsTrigger.ColorPickerClosed));
		IsAvailableColorPaletteVisibleProperty = DependencyProperty.Register("IsAvailableColorPaletteVisible", typeof(bool), typeof(ColorPicker), new PropertyMetadata(true));
		AvailableColorPaletteHeaderProperty = DependencyProperty.Register("AvailableColorPaletteHeader", typeof(object), typeof(ColorPicker), new PropertyMetadata("Available"));
		AvailableColorPaletteHeaderTemplateProperty = DependencyProperty.Register("AvailableColorPaletteHeaderTemplate", typeof(DataTemplate), typeof(ColorPicker), new PropertyMetadata((object)null));
		AvailableColorPaletteItemsSourceProperty = DependencyProperty.Register("AvailableColorPaletteItemsSource", typeof(IEnumerable), typeof(ColorPicker), new PropertyMetadata(null));
		AvailableColorPaletteStyleProperty = DependencyProperty.Register("AvailableColorPaletteStyle", typeof(Style), typeof(ColorPicker), new PropertyMetadata(null));
		IsCustomColorPalette01VisibleProperty = DependencyProperty.Register("IsCustomColorPalette01Visible", typeof(bool), typeof(ColorPicker), new PropertyMetadata(false));
		CustomColorPalette01HeaderProperty = DependencyProperty.Register("CustomColorPalette01Header", typeof(object), typeof(ColorPicker), new PropertyMetadata("Custom 01"));
		CustomColorPalette01HeaderTemplateProperty = DependencyProperty.Register("CustomColorPalette01HeaderTemplate", typeof(DataTemplate), typeof(ColorPicker), new PropertyMetadata(null));
		CustomColorPalette01ItemsSourceProperty = DependencyProperty.Register("CustomColorPalette01ItemsSource", typeof(IEnumerable), typeof(ColorPicker), new PropertyMetadata(null));
		CustomColorPalette01StyleProperty = DependencyProperty.Register("CustomColorPalette01Style", typeof(Style), typeof(ColorPicker), new PropertyMetadata(null));
		IsCustomColorPalette02VisibleProperty = DependencyProperty.Register("IsCustomColorPalette02Visible", typeof(bool), typeof(ColorPicker), new PropertyMetadata(false));
		CustomColorPalette02HeaderProperty = DependencyProperty.Register("CustomColorPalette02Header", typeof(object), typeof(ColorPicker), new PropertyMetadata("Custom 02"));
		CustomColorPalette02HeaderTemplateProperty = DependencyProperty.Register("CustomColorPalette02HeaderTemplate", typeof(DataTemplate), typeof(ColorPicker), new PropertyMetadata(null));
		CustomColorPalette02ItemsSourceProperty = DependencyProperty.Register("CustomColorPalette02ItemsSource", typeof(IEnumerable), typeof(ColorPicker), new PropertyMetadata(null));
		CustomColorPalette02StyleProperty = DependencyProperty.Register("CustomColorPalette02Style", typeof(Style), typeof(ColorPicker), new PropertyMetadata(null));
		IsRecentColorPaletteVisibleProperty = DependencyProperty.Register("IsRecentColorPaletteVisible", typeof(bool), typeof(ColorPicker), new PropertyMetadata(true));
		RecentColorPaletteHeaderProperty = DependencyProperty.Register("RecentColorPaletteHeader", typeof(object), typeof(ColorPicker), new PropertyMetadata("Recent"));
		RecentColorPaletteHeaderTemplateProperty = DependencyProperty.Register("RecentColorPaletteHeaderTemplate", typeof(DataTemplate), typeof(ColorPicker), new PropertyMetadata(null));
		RecentColorPaletteItemsSourceProperty = DependencyProperty.Register("RecentColorPaletteItemsSource", typeof(IEnumerable), typeof(ColorPicker), new PropertyMetadata(null));
		RecentColorPaletteStyleProperty = DependencyProperty.Register("RecentColorPaletteStyle", typeof(Style), typeof(ColorPicker), new PropertyMetadata(null));
		IsStandardColorPaletteVisibleProperty = DependencyProperty.Register("IsStandardColorPaletteVisible", typeof(bool), typeof(ColorPicker), new PropertyMetadata(true));
		StandardColorPaletteHeaderProperty = DependencyProperty.Register("StandardColorPaletteHeader", typeof(object), typeof(ColorPicker), new PropertyMetadata("Standard"));
		StandardColorPaletteHeaderTemplateProperty = DependencyProperty.Register("StandardColorPaletteHeaderTemplate", typeof(object), typeof(ColorPicker), new PropertyMetadata(null));
		StandardColorPaletteItemsSourceProperty = DependencyProperty.Register("StandardColorPaletteItemsSource", typeof(IEnumerable), typeof(ColorPicker), new PropertyMetadata(null));
		StandardColorPaletteStyleProperty = DependencyProperty.Register("StandardColorPaletteStyle", typeof(Style), typeof(ColorPicker), new PropertyMetadata(null));
		TabControlStyleProperty = DependencyProperty.Register("TabControlStyle", typeof(Style), typeof(ColorPicker), new PropertyMetadata(null));
		TabItemStyleProperty = DependencyProperty.Register("TabItemStyle", typeof(Style), typeof(ColorPicker), new PropertyMetadata(null));
		ColorPalettesTabHeaderProperty = DependencyProperty.Register("ColorPalettesTabHeader", typeof(object), typeof(ColorPicker), new PropertyMetadata("Palettes"));
		ColorPalettesTabHeaderTemplateProperty = DependencyProperty.Register("ColorPalettesTabHeaderTemplate", typeof(DataTemplate), typeof(ColorPicker), new PropertyMetadata(null));
		IsColorPalettesTabVisibleProperty = DependencyProperty.Register("IsColorPalettesTabVisible", typeof(bool), typeof(ColorPicker), new PropertyMetadata(true, OnIsTabVisiblePropertyChanged));
		AdvancedTabHeaderProperty = DependencyProperty.Register("AdvancedTabHeader", typeof(object), typeof(ColorPicker), new PropertyMetadata("Advanced"));
		AdvancedTabHeaderTemplateProperty = DependencyProperty.Register("AdvancedTabHeaderTemplate", typeof(DataTemplate), typeof(ColorPicker), new PropertyMetadata(null));
		IsAdvancedTabVisibleProperty = DependencyProperty.Register("IsAdvancedTabVisible", typeof(bool), typeof(ColorPicker), new PropertyMetadata(true, OnIsTabVisiblePropertyChanged));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ColorPicker), new FrameworkPropertyMetadata(typeof(ColorPicker)));
		EventManager.RegisterClassHandler(typeof(ColorPicker), Mouse.LostMouseCaptureEvent, new MouseEventHandler(OnLostMouseCapture));
		EventManager.RegisterClassHandler(typeof(ColorPicker), Mouse.MouseDownEvent, new MouseButtonEventHandler(OnMouseDown), handledEventsToo: true);
	}
}
