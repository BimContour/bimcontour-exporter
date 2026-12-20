using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ControlzEx;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

[TemplatePart(Name = "HamburgerButton", Type = typeof(Button))]
[TemplatePart(Name = "ButtonsListView", Type = typeof(ListBox))]
[TemplatePart(Name = "OptionsListView", Type = typeof(ListBox))]
[StyleTypedProperty(Property = "HamburgerButtonStyle", StyleTargetType = typeof(Button))]
[StyleTypedProperty(Property = "OptionsItemContainerStyle", StyleTargetType = typeof(ListBoxItem))]
[StyleTypedProperty(Property = "ResizeThumbStyle", StyleTargetType = typeof(MetroThumb))]
[StyleTypedProperty(Property = "ItemContainerStyle", StyleTargetType = typeof(ListBoxItem))]
[StyleTypedProperty(Property = "HeaderItemContainerStyle", StyleTargetType = typeof(ListBoxItem))]
[StyleTypedProperty(Property = "SeparatorItemContainerStyle", StyleTargetType = typeof(ListBoxItem))]
[StyleTypedProperty(Property = "ItemFocusVisualStyle", StyleTargetType = typeof(Control))]
internal class HamburgerMenu : ContentControl
{
	private Button hamburgerButton;

	private ListBox buttonsListView;

	private ListBox optionsListView;

	private readonly PropertyChangeNotifier actualWidthPropertyChangeNotifier;

	public static readonly RoutedEvent ItemClickEvent = EventManager.RegisterRoutedEvent("ItemClick", RoutingStrategy.Direct, typeof(ItemClickRoutedEventHandler), typeof(HamburgerMenu));

	public static readonly RoutedEvent OptionsItemClickEvent = EventManager.RegisterRoutedEvent("OptionsItemClick", RoutingStrategy.Direct, typeof(ItemClickRoutedEventHandler), typeof(HamburgerMenu));

	public static readonly RoutedEvent ItemInvokedEvent = EventManager.RegisterRoutedEvent("ItemInvoked", RoutingStrategy.Direct, typeof(HamburgerMenuItemInvokedRoutedEventHandler), typeof(HamburgerMenu));

	public static readonly RoutedEvent HamburgerButtonClickEvent = EventManager.RegisterRoutedEvent("HamburgerButtonClick", RoutingStrategy.Direct, typeof(RoutedEventHandler), typeof(HamburgerMenu));

	public static readonly DependencyProperty HamburgerWidthProperty = DependencyProperty.Register("HamburgerWidth", typeof(double), typeof(HamburgerMenu), new PropertyMetadata(48.0));

	public static readonly DependencyProperty HamburgerHeightProperty = DependencyProperty.Register("HamburgerHeight", typeof(double), typeof(HamburgerMenu), new PropertyMetadata(48.0));

	public static readonly DependencyProperty HamburgerMarginProperty = DependencyProperty.Register("HamburgerMargin", typeof(Thickness), typeof(HamburgerMenu), new PropertyMetadata(default(Thickness)));

	public static readonly DependencyProperty HamburgerVisibilityProperty = DependencyProperty.Register("HamburgerVisibility", typeof(Visibility), typeof(HamburgerMenu), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty HamburgerButtonStyleProperty = DependencyProperty.Register("HamburgerButtonStyle", typeof(Style), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty HamburgerButtonTemplateProperty = DependencyProperty.Register("HamburgerButtonTemplate", typeof(DataTemplate), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty HamburgerButtonNameProperty = DependencyProperty.Register("HamburgerButtonName", typeof(string), typeof(HamburgerMenu), new UIPropertyMetadata(string.Empty), IsNotNull);

	public static readonly DependencyProperty HamburgerButtonHelpTextProperty = DependencyProperty.Register("HamburgerButtonHelpText", typeof(string), typeof(HamburgerMenu), new UIPropertyMetadata(string.Empty), IsNotNull);

	public static readonly DependencyProperty HamburgerMenuHeaderTemplateProperty = DependencyProperty.Register("HamburgerMenuHeaderTemplate", typeof(DataTemplate), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty OptionsItemsSourceProperty = DependencyProperty.Register("OptionsItemsSource", typeof(object), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty OptionsItemContainerStyleProperty = DependencyProperty.Register("OptionsItemContainerStyle", typeof(Style), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty OptionsItemTemplateProperty = DependencyProperty.Register("OptionsItemTemplate", typeof(DataTemplate), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty OptionsItemTemplateSelectorProperty = DependencyProperty.Register("OptionsItemTemplateSelector", typeof(DataTemplateSelector), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty OptionsVisibilityProperty = DependencyProperty.Register("OptionsVisibility", typeof(Visibility), typeof(HamburgerMenu), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty SelectedOptionsItemProperty = DependencyProperty.Register("SelectedOptionsItem", typeof(object), typeof(HamburgerMenu), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

	public static readonly DependencyProperty SelectedOptionsIndexProperty = DependencyProperty.Register("SelectedOptionsIndex", typeof(int), typeof(HamburgerMenu), new FrameworkPropertyMetadata(-1, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal));

	public static readonly DependencyProperty OptionsItemCommandProperty = DependencyProperty.Register("OptionsItemCommand", typeof(ICommand), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty OptionsItemCommandParameterProperty = DependencyProperty.Register("OptionsItemCommandParameter", typeof(object), typeof(HamburgerMenu), new PropertyMetadata(null));

	private ControlTemplate _defaultItemFocusVisualTemplate;

	public static readonly DependencyProperty OpenPaneLengthProperty = DependencyProperty.Register("OpenPaneLength", typeof(double), typeof(HamburgerMenu), new PropertyMetadata(240.0, OpenPaneLengthPropertyChangedCallback, OnOpenPaneLengthCoerceValueCallback));

	public static readonly DependencyProperty CompactPaneLengthProperty = DependencyProperty.Register("CompactPaneLength", typeof(double), typeof(HamburgerMenu), new PropertyMetadata(48.0, OnCompactPaneLengthPropertyChangedCallback));

	public static readonly DependencyProperty MinimumOpenPaneLengthProperty = DependencyProperty.Register("MinimumOpenPaneLength", typeof(double), typeof(HamburgerMenu), new PropertyMetadata(100.0, MinimumOpenPaneLengthPropertyChangedCallback));

	public static readonly DependencyProperty MaximumOpenPaneLengthProperty = DependencyProperty.Register("MaximumOpenPaneLength", typeof(double), typeof(HamburgerMenu), new PropertyMetadata(500.0, OnMaximumOpenPaneLengthPropertyChangedCallback));

	public static readonly DependencyProperty CanResizeOpenPaneProperty = DependencyProperty.Register("CanResizeOpenPane", typeof(bool), typeof(HamburgerMenu), new PropertyMetadata(BooleanBoxes.FalseBox, OnCanResizeOpenPanePropertyChangedCallback));

	public static readonly DependencyProperty ResizeThumbStyleProperty = DependencyProperty.Register("ResizeThumbStyle", typeof(Style), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty PanePlacementProperty = DependencyProperty.Register("PanePlacement", typeof(SplitViewPanePlacement), typeof(HamburgerMenu), new PropertyMetadata(SplitViewPanePlacement.Left));

	public static readonly DependencyProperty DisplayModeProperty = DependencyProperty.Register("DisplayMode", typeof(SplitViewDisplayMode), typeof(HamburgerMenu), new PropertyMetadata(SplitViewDisplayMode.CompactInline, OnDisplayModePropertyChangedCallback));

	public static readonly DependencyProperty PaneMarginProperty = DependencyProperty.Register("PaneMargin", typeof(Thickness), typeof(HamburgerMenu), new PropertyMetadata(default(Thickness)));

	public static readonly DependencyProperty PaneHeaderMarginProperty = DependencyProperty.Register("PaneHeaderMargin", typeof(Thickness), typeof(HamburgerMenu), new PropertyMetadata(default(Thickness)));

	public static readonly DependencyProperty PaneBackgroundProperty = DependencyProperty.Register("PaneBackground", typeof(Brush), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty PaneForegroundProperty = DependencyProperty.Register("PaneForeground", typeof(Brush), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty IsPaneOpenProperty = DependencyProperty.Register("IsPaneOpen", typeof(bool), typeof(HamburgerMenu), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsPaneOpenPropertyChangedCallback));

	public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register("ItemsSource", typeof(object), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty ItemContainerStyleProperty = DependencyProperty.Register("ItemContainerStyle", typeof(Style), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty HeaderItemContainerStyleProperty = DependencyProperty.Register("HeaderItemContainerStyle", typeof(Style), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty SeparatorItemContainerStyleProperty = DependencyProperty.Register("SeparatorItemContainerStyle", typeof(Style), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty ItemTemplateProperty = DependencyProperty.Register("ItemTemplate", typeof(DataTemplate), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty ItemTemplateSelectorProperty = DependencyProperty.Register("ItemTemplateSelector", typeof(DataTemplateSelector), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register("SelectedItem", typeof(object), typeof(HamburgerMenu), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

	public static readonly DependencyProperty SelectedIndexProperty = DependencyProperty.Register("SelectedIndex", typeof(int), typeof(HamburgerMenu), new FrameworkPropertyMetadata(-1, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal));

	public static readonly DependencyProperty ContentTransitionProperty = DependencyProperty.Register("ContentTransition", typeof(TransitionType), typeof(HamburgerMenu), new FrameworkPropertyMetadata(TransitionType.Normal));

	public static readonly DependencyProperty ItemCommandProperty = DependencyProperty.Register("ItemCommand", typeof(ICommand), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty ItemCommandParameterProperty = DependencyProperty.Register("ItemCommandParameter", typeof(object), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty VerticalScrollBarOnLeftSideProperty = DependencyProperty.Register("VerticalScrollBarOnLeftSide", typeof(bool), typeof(HamburgerMenu), new PropertyMetadata(BooleanBoxes.FalseBox));

	public static readonly DependencyProperty ShowSelectionIndicatorProperty = DependencyProperty.Register("ShowSelectionIndicator", typeof(bool), typeof(HamburgerMenu), new PropertyMetadata(BooleanBoxes.FalseBox));

	private static readonly DependencyPropertyKey ItemFocusVisualStylePropertyKey = DependencyProperty.RegisterReadOnly("ItemFocusVisualStyle", typeof(Style), typeof(HamburgerMenu), new PropertyMetadata(null));

	public static readonly DependencyProperty ItemFocusVisualStyleProperty = ItemFocusVisualStylePropertyKey.DependencyProperty;

	public double HamburgerWidth
	{
		get
		{
			return (double)GetValue(HamburgerWidthProperty);
		}
		set
		{
			SetValue(HamburgerWidthProperty, value);
		}
	}

	public double HamburgerHeight
	{
		get
		{
			return (double)GetValue(HamburgerHeightProperty);
		}
		set
		{
			SetValue(HamburgerHeightProperty, value);
		}
	}

	public Thickness HamburgerMargin
	{
		get
		{
			return (Thickness)GetValue(HamburgerMarginProperty);
		}
		set
		{
			SetValue(HamburgerMarginProperty, value);
		}
	}

	public Visibility HamburgerVisibility
	{
		get
		{
			return (Visibility)GetValue(HamburgerVisibilityProperty);
		}
		set
		{
			SetValue(HamburgerVisibilityProperty, value);
		}
	}

	public Style HamburgerButtonStyle
	{
		get
		{
			return (Style)GetValue(HamburgerButtonStyleProperty);
		}
		set
		{
			SetValue(HamburgerButtonStyleProperty, value);
		}
	}

	public DataTemplate HamburgerButtonTemplate
	{
		get
		{
			return (DataTemplate)GetValue(HamburgerButtonTemplateProperty);
		}
		set
		{
			SetValue(HamburgerButtonTemplateProperty, value);
		}
	}

	public string HamburgerButtonName
	{
		get
		{
			return (string)GetValue(HamburgerButtonNameProperty);
		}
		set
		{
			SetValue(HamburgerButtonNameProperty, value);
		}
	}

	public string HamburgerButtonHelpText
	{
		get
		{
			return (string)GetValue(HamburgerButtonHelpTextProperty);
		}
		set
		{
			SetValue(HamburgerButtonHelpTextProperty, value);
		}
	}

	public DataTemplate HamburgerMenuHeaderTemplate
	{
		get
		{
			return (DataTemplate)GetValue(HamburgerMenuHeaderTemplateProperty);
		}
		set
		{
			SetValue(HamburgerMenuHeaderTemplateProperty, value);
		}
	}

	public object OptionsItemsSource
	{
		get
		{
			return GetValue(OptionsItemsSourceProperty);
		}
		set
		{
			SetValue(OptionsItemsSourceProperty, value);
		}
	}

	public Style OptionsItemContainerStyle
	{
		get
		{
			return (Style)GetValue(OptionsItemContainerStyleProperty);
		}
		set
		{
			SetValue(OptionsItemContainerStyleProperty, value);
		}
	}

	public DataTemplate OptionsItemTemplate
	{
		get
		{
			return (DataTemplate)GetValue(OptionsItemTemplateProperty);
		}
		set
		{
			SetValue(OptionsItemTemplateProperty, value);
		}
	}

	public DataTemplateSelector OptionsItemTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(OptionsItemTemplateSelectorProperty);
		}
		set
		{
			SetValue(OptionsItemTemplateSelectorProperty, value);
		}
	}

	public Visibility OptionsVisibility
	{
		get
		{
			return (Visibility)GetValue(OptionsVisibilityProperty);
		}
		set
		{
			SetValue(OptionsVisibilityProperty, value);
		}
	}

	public object SelectedOptionsItem
	{
		get
		{
			return GetValue(SelectedOptionsItemProperty);
		}
		set
		{
			SetValue(SelectedOptionsItemProperty, value);
		}
	}

	public int SelectedOptionsIndex
	{
		get
		{
			return (int)GetValue(SelectedOptionsIndexProperty);
		}
		set
		{
			SetValue(SelectedOptionsIndexProperty, value);
		}
	}

	public ICommand OptionsItemCommand
	{
		get
		{
			return (ICommand)GetValue(OptionsItemCommandProperty);
		}
		set
		{
			SetValue(OptionsItemCommandProperty, value);
		}
	}

	public object OptionsItemCommandParameter
	{
		get
		{
			return GetValue(OptionsItemCommandParameterProperty);
		}
		set
		{
			SetValue(OptionsItemCommandParameterProperty, value);
		}
	}

	public ItemCollection OptionsItems
	{
		get
		{
			if (optionsListView == null)
			{
				throw new Exception("OptionsListView is not defined yet. Please use OptionsItemsSource instead.");
			}
			return optionsListView.Items;
		}
	}

	public double OpenPaneLength
	{
		get
		{
			return (double)GetValue(OpenPaneLengthProperty);
		}
		set
		{
			SetValue(OpenPaneLengthProperty, value);
		}
	}

	public double CompactPaneLength
	{
		get
		{
			return (double)GetValue(CompactPaneLengthProperty);
		}
		set
		{
			SetValue(CompactPaneLengthProperty, value);
		}
	}

	public double MinimumOpenPaneLength
	{
		get
		{
			return (double)GetValue(MinimumOpenPaneLengthProperty);
		}
		set
		{
			SetValue(MinimumOpenPaneLengthProperty, value);
		}
	}

	public double MaximumOpenPaneLength
	{
		get
		{
			return (double)GetValue(MaximumOpenPaneLengthProperty);
		}
		set
		{
			SetValue(MaximumOpenPaneLengthProperty, value);
		}
	}

	public bool CanResizeOpenPane
	{
		get
		{
			return (bool)GetValue(CanResizeOpenPaneProperty);
		}
		set
		{
			SetValue(CanResizeOpenPaneProperty, BooleanBoxes.Box(value));
		}
	}

	public Style ResizeThumbStyle
	{
		get
		{
			return (Style)GetValue(ResizeThumbStyleProperty);
		}
		set
		{
			SetValue(ResizeThumbStyleProperty, value);
		}
	}

	public SplitViewPanePlacement PanePlacement
	{
		get
		{
			return (SplitViewPanePlacement)GetValue(PanePlacementProperty);
		}
		set
		{
			SetValue(PanePlacementProperty, value);
		}
	}

	public SplitViewDisplayMode DisplayMode
	{
		get
		{
			return (SplitViewDisplayMode)GetValue(DisplayModeProperty);
		}
		set
		{
			SetValue(DisplayModeProperty, value);
		}
	}

	public Thickness PaneMargin
	{
		get
		{
			return (Thickness)GetValue(PaneMarginProperty);
		}
		set
		{
			SetValue(PaneMarginProperty, value);
		}
	}

	public Thickness PaneHeaderMargin
	{
		get
		{
			return (Thickness)GetValue(PaneHeaderMarginProperty);
		}
		set
		{
			SetValue(PaneHeaderMarginProperty, value);
		}
	}

	public Brush PaneBackground
	{
		get
		{
			return (Brush)GetValue(PaneBackgroundProperty);
		}
		set
		{
			SetValue(PaneBackgroundProperty, value);
		}
	}

	public Brush PaneForeground
	{
		get
		{
			return (Brush)GetValue(PaneForegroundProperty);
		}
		set
		{
			SetValue(PaneForegroundProperty, value);
		}
	}

	public bool IsPaneOpen
	{
		get
		{
			return (bool)GetValue(IsPaneOpenProperty);
		}
		set
		{
			SetValue(IsPaneOpenProperty, BooleanBoxes.Box(value));
		}
	}

	public object ItemsSource
	{
		get
		{
			return GetValue(ItemsSourceProperty);
		}
		set
		{
			SetValue(ItemsSourceProperty, value);
		}
	}

	public Style ItemContainerStyle
	{
		get
		{
			return (Style)GetValue(ItemContainerStyleProperty);
		}
		set
		{
			SetValue(ItemContainerStyleProperty, value);
		}
	}

	public Style HeaderItemContainerStyle
	{
		get
		{
			return (Style)GetValue(HeaderItemContainerStyleProperty);
		}
		set
		{
			SetValue(HeaderItemContainerStyleProperty, value);
		}
	}

	public Style SeparatorItemContainerStyle
	{
		get
		{
			return (Style)GetValue(SeparatorItemContainerStyleProperty);
		}
		set
		{
			SetValue(SeparatorItemContainerStyleProperty, value);
		}
	}

	public DataTemplate ItemTemplate
	{
		get
		{
			return (DataTemplate)GetValue(ItemTemplateProperty);
		}
		set
		{
			SetValue(ItemTemplateProperty, value);
		}
	}

	public DataTemplateSelector ItemTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(ItemTemplateSelectorProperty);
		}
		set
		{
			SetValue(ItemTemplateSelectorProperty, value);
		}
	}

	public object SelectedItem
	{
		get
		{
			return GetValue(SelectedItemProperty);
		}
		set
		{
			SetValue(SelectedItemProperty, value);
		}
	}

	public int SelectedIndex
	{
		get
		{
			return (int)GetValue(SelectedIndexProperty);
		}
		set
		{
			SetValue(SelectedIndexProperty, value);
		}
	}

	public TransitionType ContentTransition
	{
		get
		{
			return (TransitionType)GetValue(ContentTransitionProperty);
		}
		set
		{
			SetValue(ContentTransitionProperty, value);
		}
	}

	public ICommand ItemCommand
	{
		get
		{
			return (ICommand)GetValue(ItemCommandProperty);
		}
		set
		{
			SetValue(ItemCommandProperty, value);
		}
	}

	public object ItemCommandParameter
	{
		get
		{
			return GetValue(ItemCommandParameterProperty);
		}
		set
		{
			SetValue(ItemCommandParameterProperty, value);
		}
	}

	public bool VerticalScrollBarOnLeftSide
	{
		get
		{
			return (bool)GetValue(VerticalScrollBarOnLeftSideProperty);
		}
		set
		{
			SetValue(VerticalScrollBarOnLeftSideProperty, BooleanBoxes.Box(value));
		}
	}

	public bool ShowSelectionIndicator
	{
		get
		{
			return (bool)GetValue(ShowSelectionIndicatorProperty);
		}
		set
		{
			SetValue(ShowSelectionIndicatorProperty, BooleanBoxes.Box(value));
		}
	}

	public Style ItemFocusVisualStyle
	{
		get
		{
			return (Style)GetValue(ItemFocusVisualStyleProperty);
		}
		protected set
		{
			SetValue(ItemFocusVisualStylePropertyKey, value);
		}
	}

	public ItemCollection Items
	{
		get
		{
			if (buttonsListView == null)
			{
				throw new Exception("ButtonsListView is not defined yet. Please use ItemsSource instead.");
			}
			return buttonsListView.Items;
		}
	}

	public event ItemClickRoutedEventHandler ItemClick
	{
		add
		{
			AddHandler(ItemClickEvent, value);
		}
		remove
		{
			RemoveHandler(ItemClickEvent, value);
		}
	}

	public event ItemClickRoutedEventHandler OptionsItemClick
	{
		add
		{
			AddHandler(OptionsItemClickEvent, value);
		}
		remove
		{
			RemoveHandler(OptionsItemClickEvent, value);
		}
	}

	public event HamburgerMenuItemInvokedRoutedEventHandler ItemInvoked
	{
		add
		{
			AddHandler(ItemInvokedEvent, value);
		}
		remove
		{
			RemoveHandler(ItemInvokedEvent, value);
		}
	}

	public event RoutedEventHandler HamburgerButtonClick
	{
		add
		{
			AddHandler(HamburgerButtonClickEvent, value);
		}
		remove
		{
			RemoveHandler(HamburgerButtonClickEvent, value);
		}
	}

	public HamburgerMenu()
	{
		DefaultStyleKey = typeof(HamburgerMenu);
		actualWidthPropertyChangeNotifier = new PropertyChangeNotifier(this, FrameworkElement.ActualWidthProperty);
		actualWidthPropertyChangeNotifier.ValueChanged += (object s, EventArgs e) =>
		{
			CoerceValue(OpenPaneLengthProperty);
		};
	}

	public override void OnApplyTemplate()
	{
		if (hamburgerButton != null)
		{
			hamburgerButton.Click -= OnHamburgerButtonClick;
		}
		if (buttonsListView != null)
		{
			buttonsListView.SelectionChanged -= ButtonsListView_SelectionChanged;
		}
		if (optionsListView != null)
		{
			optionsListView.SelectionChanged -= OptionsListView_SelectionChanged;
		}
		hamburgerButton = GetTemplateChild("HamburgerButton") as Button;
		buttonsListView = GetTemplateChild("ButtonsListView") as ListBox;
		optionsListView = GetTemplateChild("OptionsListView") as ListBox;
		if (hamburgerButton != null)
		{
			hamburgerButton.Click += OnHamburgerButtonClick;
		}
		if (buttonsListView != null)
		{
			buttonsListView.SelectionChanged += ButtonsListView_SelectionChanged;
		}
		if (optionsListView != null)
		{
			optionsListView.SelectionChanged += OptionsListView_SelectionChanged;
		}
		ChangeItemFocusVisualStyle();
		Loaded -= HamburgerMenu_Loaded;
		Loaded += HamburgerMenu_Loaded;
		base.OnApplyTemplate();
	}

	private void HamburgerMenu_Loaded(object sender, RoutedEventArgs e)
	{
		if (GetValue(ContentControl.ContentProperty) != null)
		{
			return;
		}
		object obj = buttonsListView?.SelectedItem;
		bool flag = CanRaiseItemEvents(obj);
		if (flag && RaiseItemEvents(obj))
		{
			return;
		}
		object obj2 = optionsListView?.SelectedItem;
		bool flag2 = CanRaiseOptionsItemEvents(obj2);
		if ((!flag2 || !RaiseOptionsItemEvents(obj2)) && (flag | flag2))
		{
			object obj3 = obj ?? obj2;
			if (obj3 != null)
			{
				SetCurrentValue(ContentControl.ContentProperty, obj3);
			}
		}
	}

	private void OnHamburgerButtonClick(object sender, RoutedEventArgs e)
	{
		RoutedEventArgs e2 = new RoutedEventArgs(HamburgerButtonClickEvent, sender);
		RaiseEvent(e2);
		if (!e2.Handled)
		{
			IsPaneOpen = !IsPaneOpen;
		}
	}

	private bool OnItemClick()
	{
		object selectedItem = buttonsListView.SelectedItem;
		if (!CanRaiseItemEvents(selectedItem))
		{
			return false;
		}
		(selectedItem as HamburgerMenuItem)?.RaiseCommand();
		RaiseItemCommand();
		bool flag = RaiseItemEvents(selectedItem);
		if (flag && optionsListView != null)
		{
			optionsListView.SelectedIndex = -1;
		}
		return flag;
	}

	private bool CanRaiseItemEvents(object selectedItem)
	{
		if (selectedItem == null)
		{
			return false;
		}
		if (selectedItem is IHamburgerMenuHeaderItem || selectedItem is IHamburgerMenuSeparatorItem)
		{
			if (buttonsListView != null)
			{
				buttonsListView.SelectedIndex = -1;
			}
			return false;
		}
		return true;
	}

	private bool RaiseItemEvents(object selectedItem)
	{
		if (selectedItem == null)
		{
			return false;
		}
		ItemClickEventArgs e = new ItemClickEventArgs(ItemClickEvent, this)
		{
			ClickedItem = selectedItem
		};
		RaiseEvent(e);
		HamburgerMenuItemInvokedEventArgs e2 = new HamburgerMenuItemInvokedEventArgs(ItemInvokedEvent, this)
		{
			InvokedItem = selectedItem,
			IsItemOptions = false
		};
		RaiseEvent(e2);
		if (!e.Handled)
		{
			return !e2.Handled;
		}
		return false;
	}

	private bool OnOptionsItemClick()
	{
		object selectedItem = optionsListView.SelectedItem;
		if (!CanRaiseOptionsItemEvents(selectedItem))
		{
			return false;
		}
		(selectedItem as HamburgerMenuItem)?.RaiseCommand();
		RaiseOptionsItemCommand();
		bool flag = RaiseOptionsItemEvents(selectedItem);
		if (flag && buttonsListView != null)
		{
			buttonsListView.SelectedIndex = -1;
		}
		return flag;
	}

	private bool CanRaiseOptionsItemEvents(object selectedItem)
	{
		if (selectedItem == null)
		{
			return false;
		}
		if (selectedItem is IHamburgerMenuHeaderItem || selectedItem is IHamburgerMenuSeparatorItem)
		{
			if (optionsListView != null)
			{
				optionsListView.SelectedIndex = -1;
			}
			return false;
		}
		return true;
	}

	private bool RaiseOptionsItemEvents(object selectedItem)
	{
		if (selectedItem == null)
		{
			return false;
		}
		if (selectedItem is IHamburgerMenuHeaderItem || selectedItem is IHamburgerMenuSeparatorItem)
		{
			return false;
		}
		ItemClickEventArgs e = new ItemClickEventArgs(OptionsItemClickEvent, this)
		{
			ClickedItem = selectedItem
		};
		RaiseEvent(e);
		HamburgerMenuItemInvokedEventArgs e2 = new HamburgerMenuItemInvokedEventArgs(ItemInvokedEvent, this)
		{
			InvokedItem = selectedItem,
			IsItemOptions = true
		};
		RaiseEvent(e2);
		if (!e.Handled)
		{
			return !e2.Handled;
		}
		return false;
	}

	private void ButtonsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!(sender is ListBox listBox))
		{
			return;
		}
		listBox.SelectionChanged -= ButtonsListView_SelectionChanged;
		if (e.AddedItems != null && e.AddedItems.Count > 0 && !OnItemClick())
		{
			if (e.RemovedItems.Count > 0)
			{
				listBox.SelectedItem = e.RemovedItems[0];
			}
			else
			{
				listBox.SelectedIndex = -1;
			}
		}
		listBox.SelectionChanged += ButtonsListView_SelectionChanged;
	}

	private void OptionsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!(sender is ListBox listBox))
		{
			return;
		}
		listBox.SelectionChanged -= OptionsListView_SelectionChanged;
		if (e.AddedItems != null && e.AddedItems.Count > 0 && !OnOptionsItemClick())
		{
			if (e.RemovedItems.Count > 0)
			{
				listBox.SelectedItem = e.RemovedItems[0];
			}
			else
			{
				listBox.SelectedIndex = -1;
			}
		}
		listBox.SelectionChanged += OptionsListView_SelectionChanged;
	}

	private static bool IsNotNull(object value)
	{
		return value != null;
	}

	public void RaiseOptionsItemCommand()
	{
		ICommand optionsItemCommand = OptionsItemCommand;
		object parameter = OptionsItemCommandParameter ?? this;
		if (optionsItemCommand != null && optionsItemCommand.CanExecute(parameter))
		{
			optionsItemCommand.Execute(parameter);
		}
	}

	private static object OnOpenPaneLengthCoerceValueCallback(DependencyObject dependencyObject, object inputValue)
	{
		if (dependencyObject is HamburgerMenu { ActualWidth: >0.0 } hamburgerMenu && inputValue is double num)
		{
			double num2 = ((hamburgerMenu.DisplayMode == SplitViewDisplayMode.CompactInline || hamburgerMenu.DisplayMode == SplitViewDisplayMode.CompactOverlay) ? Math.Max(hamburgerMenu.CompactPaneLength, hamburgerMenu.MinimumOpenPaneLength) : Math.Max(0.0, hamburgerMenu.MinimumOpenPaneLength));
			if (num2 < 0.0)
			{
				num2 = 0.0;
			}
			double num3 = Math.Min(hamburgerMenu.ActualWidth, hamburgerMenu.MaximumOpenPaneLength);
			if (num3 < num2)
			{
				num2 = num3;
			}
			if (num < num2)
			{
				return num2;
			}
			if (num > num3)
			{
				return num3;
			}
			return num;
		}
		return inputValue;
	}

	private static void OpenPaneLengthPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
	{
		if (args.NewValue != args.OldValue && dependencyObject is HamburgerMenu hamburgerMenu)
		{
			hamburgerMenu.ChangeItemFocusVisualStyle();
		}
	}

	private static void OnCompactPaneLengthPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.NewValue is double && dependencyObject is HamburgerMenu hamburgerMenu)
		{
			hamburgerMenu.CoerceValue(OpenPaneLengthProperty);
			hamburgerMenu.ChangeItemFocusVisualStyle();
		}
	}

	private static void MinimumOpenPaneLengthPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.NewValue is double && dependencyObject is HamburgerMenu hamburgerMenu)
		{
			hamburgerMenu.CoerceValue(OpenPaneLengthProperty);
			hamburgerMenu.ChangeItemFocusVisualStyle();
		}
	}

	private static void OnMaximumOpenPaneLengthPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.NewValue is double && dependencyObject is HamburgerMenu hamburgerMenu)
		{
			hamburgerMenu.CoerceValue(OpenPaneLengthProperty);
			hamburgerMenu.ChangeItemFocusVisualStyle();
		}
	}

	private static void OnCanResizeOpenPanePropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.NewValue is bool && dependencyObject is HamburgerMenu hamburgerMenu)
		{
			hamburgerMenu.CoerceValue(OpenPaneLengthProperty);
		}
	}

	private static void OnDisplayModePropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.NewValue is SplitViewDisplayMode && dependencyObject is HamburgerMenu hamburgerMenu)
		{
			hamburgerMenu.CoerceValue(OpenPaneLengthProperty);
		}
	}

	private static void IsPaneOpenPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
	{
		if (args.NewValue != args.OldValue)
		{
			(dependencyObject as HamburgerMenu)?.ChangeItemFocusVisualStyle();
		}
	}

	public void RaiseItemCommand()
	{
		ICommand itemCommand = ItemCommand;
		object parameter = ItemCommandParameter ?? this;
		if (itemCommand != null && itemCommand.CanExecute(parameter))
		{
			itemCommand.Execute(parameter);
		}
	}

	private void ChangeItemFocusVisualStyle()
	{
		_defaultItemFocusVisualTemplate = _defaultItemFocusVisualTemplate ?? (TryFindResource("MahApps.Templates.HamburgerMenuItem.FocusVisual") as ControlTemplate);
		if (_defaultItemFocusVisualTemplate != null)
		{
			Style style = new Style(typeof(Control));
			style.Setters.Add(new Setter(Control.TemplateProperty, _defaultItemFocusVisualTemplate));
			style.Setters.Add(new Setter(FrameworkElement.WidthProperty, IsPaneOpen ? OpenPaneLength : CompactPaneLength));
			style.Setters.Add(new Setter(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left));
			style.Seal();
			SetValue(ItemFocusVisualStylePropertyKey, style);
		}
	}
}
