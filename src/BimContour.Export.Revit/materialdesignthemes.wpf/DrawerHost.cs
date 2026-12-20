using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

[TemplateVisualState(GroupName = "AllDrawers", Name = "AllClosed")]
[TemplateVisualState(GroupName = "AllDrawers", Name = "AnyOpen")]
[TemplateVisualState(GroupName = "LeftDrawer", Name = "LeftDrawerClosed")]
[TemplateVisualState(GroupName = "LeftDrawer", Name = "LeftDrawerOpen")]
[TemplateVisualState(GroupName = "TopDrawer", Name = "TopDrawerClosed")]
[TemplateVisualState(GroupName = "TopDrawer", Name = "TopDrawerOpen")]
[TemplateVisualState(GroupName = "RightDrawer", Name = "RightDrawerClosed")]
[TemplateVisualState(GroupName = "RightDrawer", Name = "RightDrawerOpen")]
[TemplateVisualState(GroupName = "BottomDrawer", Name = "BottomDrawerClosed")]
[TemplateVisualState(GroupName = "BottomDrawer", Name = "BottomDrawerOpen")]
[TemplatePart(Name = "PART_ContentCover", Type = typeof(FrameworkElement))]
[TemplatePart(Name = "PART_LeftDrawer", Type = typeof(FrameworkElement))]
[TemplatePart(Name = "PART_TopDrawer", Type = typeof(FrameworkElement))]
[TemplatePart(Name = "PART_RightDrawer", Type = typeof(FrameworkElement))]
[TemplatePart(Name = "PART_BottomDrawer", Type = typeof(FrameworkElement))]
internal class DrawerHost : ContentControl
{
	public const string TemplateAllDrawersGroupName = "AllDrawers";

	public const string TemplateAllDrawersAllClosedStateName = "AllClosed";

	public const string TemplateAllDrawersAnyOpenStateName = "AnyOpen";

	public const string TemplateLeftDrawerGroupName = "LeftDrawer";

	public const string TemplateLeftClosedStateName = "LeftDrawerClosed";

	public const string TemplateLeftOpenStateName = "LeftDrawerOpen";

	public const string TemplateTopDrawerGroupName = "TopDrawer";

	public const string TemplateTopClosedStateName = "TopDrawerClosed";

	public const string TemplateTopOpenStateName = "TopDrawerOpen";

	public const string TemplateRightDrawerGroupName = "RightDrawer";

	public const string TemplateRightClosedStateName = "RightDrawerClosed";

	public const string TemplateRightOpenStateName = "RightDrawerOpen";

	public const string TemplateBottomDrawerGroupName = "BottomDrawer";

	public const string TemplateBottomClosedStateName = "BottomDrawerClosed";

	public const string TemplateBottomOpenStateName = "BottomDrawerOpen";

	public const string TemplateContentCoverPartName = "PART_ContentCover";

	public const string TemplateLeftDrawerPartName = "PART_LeftDrawer";

	public const string TemplateTopDrawerPartName = "PART_TopDrawer";

	public const string TemplateRightDrawerPartName = "PART_RightDrawer";

	public const string TemplateBottomDrawerPartName = "PART_BottomDrawer";

	public static readonly RoutedCommand OpenDrawerCommand;

	public static readonly RoutedCommand CloseDrawerCommand;

	private FrameworkElement? _templateContentCoverElement;

	private FrameworkElement? _leftDrawerElement;

	private FrameworkElement? _topDrawerElement;

	private FrameworkElement? _rightDrawerElement;

	private FrameworkElement? _bottomDrawerElement;

	private bool _lockZIndexes;

	private readonly IDictionary<DependencyProperty, DependencyPropertyKey> _zIndexPropertyLookup = new Dictionary<DependencyProperty, DependencyPropertyKey>
	{
		{ IsLeftDrawerOpenProperty, LeftDrawerZIndexPropertyKey },
		{ IsTopDrawerOpenProperty, TopDrawerZIndexPropertyKey },
		{ IsRightDrawerOpenProperty, RightDrawerZIndexPropertyKey },
		{ IsBottomDrawerOpenProperty, BottomDrawerZIndexPropertyKey }
	};

	public static readonly DependencyProperty OverlayBackgroundProperty;

	public static readonly DependencyProperty OpenModeProperty;

	public static readonly DependencyProperty TopDrawerContentProperty;

	public static readonly DependencyProperty TopDrawerContentTemplateProperty;

	public static readonly DependencyProperty TopDrawerContentTemplateSelectorProperty;

	public static readonly DependencyProperty TopDrawerContentStringFormatProperty;

	public static readonly DependencyProperty TopDrawerBackgroundProperty;

	public static readonly DependencyProperty IsTopDrawerOpenProperty;

	private static readonly DependencyPropertyKey TopDrawerZIndexPropertyKey;

	public static readonly DependencyProperty TopDrawerZIndexProperty;

	public static readonly DependencyProperty TopDrawerCloseOnClickAwayProperty;

	public static readonly DependencyProperty TopDrawerCornerRadiusProperty;

	public static readonly DependencyProperty LeftDrawerContentProperty;

	public static readonly DependencyProperty LeftDrawerContentTemplateProperty;

	public static readonly DependencyProperty LeftDrawerContentTemplateSelectorProperty;

	public static readonly DependencyProperty LeftDrawerContentStringFormatProperty;

	public static readonly DependencyProperty LeftDrawerBackgroundProperty;

	public static readonly DependencyProperty IsLeftDrawerOpenProperty;

	private static readonly DependencyPropertyKey LeftDrawerZIndexPropertyKey;

	public static readonly DependencyProperty LeftDrawerZIndexProperty;

	public static readonly DependencyProperty LeftDrawerCloseOnClickAwayProperty;

	public static readonly DependencyProperty LeftDrawerCornerRadiusProperty;

	public static readonly DependencyProperty RightDrawerContentProperty;

	public static readonly DependencyProperty RightDrawerContentTemplateProperty;

	public static readonly DependencyProperty RightDrawerContentTemplateSelectorProperty;

	public static readonly DependencyProperty RightDrawerContentStringFormatProperty;

	public static readonly DependencyProperty RightDrawerBackgroundProperty;

	public static readonly DependencyProperty IsRightDrawerOpenProperty;

	private static readonly DependencyPropertyKey RightDrawerZIndexPropertyKey;

	public static readonly DependencyProperty RightDrawerZIndexProperty;

	public static readonly DependencyProperty RightDrawerCloseOnClickAwayProperty;

	public static readonly DependencyProperty RightDrawerCornerRadiusProperty;

	public static readonly DependencyProperty BottomDrawerContentProperty;

	public static readonly DependencyProperty BottomDrawerContentTemplateProperty;

	public static readonly DependencyProperty BottomDrawerContentTemplateSelectorProperty;

	public static readonly DependencyProperty BottomDrawerContentStringFormatProperty;

	public static readonly DependencyProperty BottomDrawerBackgroundProperty;

	public static readonly DependencyProperty IsBottomDrawerOpenProperty;

	private static readonly DependencyPropertyKey BottomDrawerZIndexPropertyKey;

	public static readonly DependencyProperty BottomDrawerZIndexProperty;

	public static readonly DependencyProperty BottomDrawerCloseOnClickAwayProperty;

	public static readonly DependencyProperty BottomDrawerCornerRadiusProperty;

	public static readonly RoutedEvent DrawerOpenedEvent;

	public static readonly RoutedEvent DrawerClosingEvent;

	public Brush? OverlayBackground
	{
		get
		{
			return (Brush)GetValue(OverlayBackgroundProperty);
		}
		set
		{
			SetValue(OverlayBackgroundProperty, value);
		}
	}

	public DrawerHostOpenMode OpenMode
	{
		get
		{
			return (DrawerHostOpenMode)GetValue(OpenModeProperty);
		}
		set
		{
			SetValue(OpenModeProperty, value);
		}
	}

	public object? TopDrawerContent
	{
		get
		{
			return GetValue(TopDrawerContentProperty);
		}
		set
		{
			SetValue(TopDrawerContentProperty, value);
		}
	}

	public DataTemplate? TopDrawerContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(TopDrawerContentTemplateProperty);
		}
		set
		{
			SetValue(TopDrawerContentTemplateProperty, value);
		}
	}

	public DataTemplateSelector? TopDrawerContentTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(TopDrawerContentTemplateSelectorProperty);
		}
		set
		{
			SetValue(TopDrawerContentTemplateSelectorProperty, value);
		}
	}

	public string? TopDrawerContentStringFormat
	{
		get
		{
			return (string)GetValue(TopDrawerContentStringFormatProperty);
		}
		set
		{
			SetValue(TopDrawerContentStringFormatProperty, value);
		}
	}

	public Brush? TopDrawerBackground
	{
		get
		{
			return (Brush)GetValue(TopDrawerBackgroundProperty);
		}
		set
		{
			SetValue(TopDrawerBackgroundProperty, value);
		}
	}

	public bool IsTopDrawerOpen
	{
		get
		{
			return (bool)GetValue(IsTopDrawerOpenProperty);
		}
		set
		{
			SetValue(IsTopDrawerOpenProperty, value);
		}
	}

	public int TopDrawerZIndex
	{
		get
		{
			return (int)GetValue(TopDrawerZIndexProperty);
		}
		private set
		{
			SetValue(TopDrawerZIndexPropertyKey, value);
		}
	}

	public bool TopDrawerCloseOnClickAway
	{
		get
		{
			return (bool)GetValue(TopDrawerCloseOnClickAwayProperty);
		}
		set
		{
			SetValue(TopDrawerCloseOnClickAwayProperty, value);
		}
	}

	public CornerRadius? TopDrawerCornerRadius
	{
		get
		{
			return (CornerRadius?)GetValue(TopDrawerCornerRadiusProperty);
		}
		set
		{
			SetValue(TopDrawerCornerRadiusProperty, value);
		}
	}

	public object? LeftDrawerContent
	{
		get
		{
			return GetValue(LeftDrawerContentProperty);
		}
		set
		{
			SetValue(LeftDrawerContentProperty, value);
		}
	}

	public DataTemplate? LeftDrawerContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(LeftDrawerContentTemplateProperty);
		}
		set
		{
			SetValue(LeftDrawerContentTemplateProperty, value);
		}
	}

	public DataTemplateSelector? LeftDrawerContentTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(LeftDrawerContentTemplateSelectorProperty);
		}
		set
		{
			SetValue(LeftDrawerContentTemplateSelectorProperty, value);
		}
	}

	public string? LeftDrawerContentStringFormat
	{
		get
		{
			return (string)GetValue(LeftDrawerContentStringFormatProperty);
		}
		set
		{
			SetValue(LeftDrawerContentStringFormatProperty, value);
		}
	}

	public Brush? LeftDrawerBackground
	{
		get
		{
			return (Brush)GetValue(LeftDrawerBackgroundProperty);
		}
		set
		{
			SetValue(LeftDrawerBackgroundProperty, value);
		}
	}

	public bool IsLeftDrawerOpen
	{
		get
		{
			return (bool)GetValue(IsLeftDrawerOpenProperty);
		}
		set
		{
			SetValue(IsLeftDrawerOpenProperty, value);
		}
	}

	public int LeftDrawerZIndex
	{
		get
		{
			return (int)GetValue(LeftDrawerZIndexProperty);
		}
		private set
		{
			SetValue(LeftDrawerZIndexPropertyKey, value);
		}
	}

	public bool LeftDrawerCloseOnClickAway
	{
		get
		{
			return (bool)GetValue(LeftDrawerCloseOnClickAwayProperty);
		}
		set
		{
			SetValue(LeftDrawerCloseOnClickAwayProperty, value);
		}
	}

	public CornerRadius? LeftDrawerCornerRadius
	{
		get
		{
			return (CornerRadius?)GetValue(LeftDrawerCornerRadiusProperty);
		}
		set
		{
			SetValue(LeftDrawerCornerRadiusProperty, value);
		}
	}

	public object? RightDrawerContent
	{
		get
		{
			return GetValue(RightDrawerContentProperty);
		}
		set
		{
			SetValue(RightDrawerContentProperty, value);
		}
	}

	public DataTemplate? RightDrawerContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(RightDrawerContentTemplateProperty);
		}
		set
		{
			SetValue(RightDrawerContentTemplateProperty, value);
		}
	}

	public DataTemplateSelector? RightDrawerContentTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(RightDrawerContentTemplateSelectorProperty);
		}
		set
		{
			SetValue(RightDrawerContentTemplateSelectorProperty, value);
		}
	}

	public string? RightDrawerContentStringFormat
	{
		get
		{
			return (string)GetValue(RightDrawerContentStringFormatProperty);
		}
		set
		{
			SetValue(RightDrawerContentStringFormatProperty, value);
		}
	}

	public Brush? RightDrawerBackground
	{
		get
		{
			return (Brush)GetValue(RightDrawerBackgroundProperty);
		}
		set
		{
			SetValue(RightDrawerBackgroundProperty, value);
		}
	}

	public bool IsRightDrawerOpen
	{
		get
		{
			return (bool)GetValue(IsRightDrawerOpenProperty);
		}
		set
		{
			SetValue(IsRightDrawerOpenProperty, value);
		}
	}

	public int RightDrawerZIndex
	{
		get
		{
			return (int)GetValue(RightDrawerZIndexProperty);
		}
		private set
		{
			SetValue(RightDrawerZIndexPropertyKey, value);
		}
	}

	public bool RightDrawerCloseOnClickAway
	{
		get
		{
			return (bool)GetValue(RightDrawerCloseOnClickAwayProperty);
		}
		set
		{
			SetValue(RightDrawerCloseOnClickAwayProperty, value);
		}
	}

	public CornerRadius? RightDrawerCornerRadius
	{
		get
		{
			return (CornerRadius?)GetValue(RightDrawerCornerRadiusProperty);
		}
		set
		{
			SetValue(RightDrawerCornerRadiusProperty, value);
		}
	}

	public object? BottomDrawerContent
	{
		get
		{
			return GetValue(BottomDrawerContentProperty);
		}
		set
		{
			SetValue(BottomDrawerContentProperty, value);
		}
	}

	public DataTemplate? BottomDrawerContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(BottomDrawerContentTemplateProperty);
		}
		set
		{
			SetValue(BottomDrawerContentTemplateProperty, value);
		}
	}

	public DataTemplateSelector? BottomDrawerContentTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(BottomDrawerContentTemplateSelectorProperty);
		}
		set
		{
			SetValue(BottomDrawerContentTemplateSelectorProperty, value);
		}
	}

	public string? BottomDrawerContentStringFormat
	{
		get
		{
			return (string)GetValue(BottomDrawerContentStringFormatProperty);
		}
		set
		{
			SetValue(BottomDrawerContentStringFormatProperty, value);
		}
	}

	public Brush? BottomDrawerBackground
	{
		get
		{
			return (Brush)GetValue(BottomDrawerBackgroundProperty);
		}
		set
		{
			SetValue(BottomDrawerBackgroundProperty, value);
		}
	}

	public bool IsBottomDrawerOpen
	{
		get
		{
			return (bool)GetValue(IsBottomDrawerOpenProperty);
		}
		set
		{
			SetValue(IsBottomDrawerOpenProperty, value);
		}
	}

	public int BottomDrawerZIndex
	{
		get
		{
			return (int)GetValue(BottomDrawerZIndexProperty);
		}
		private set
		{
			SetValue(BottomDrawerZIndexPropertyKey, value);
		}
	}

	public bool BottomDrawerCloseOnClickAway
	{
		get
		{
			return (bool)GetValue(BottomDrawerCloseOnClickAwayProperty);
		}
		set
		{
			SetValue(BottomDrawerCloseOnClickAwayProperty, value);
		}
	}

	public CornerRadius? BottomDrawerCornerRadius
	{
		get
		{
			return (CornerRadius?)GetValue(BottomDrawerCornerRadiusProperty);
		}
		set
		{
			SetValue(BottomDrawerCornerRadiusProperty, value);
		}
	}

	public event EventHandler<DrawerOpenedEventArgs> DrawerOpened
	{
		add
		{
			AddHandler(DrawerOpenedEvent, value);
		}
		remove
		{
			RemoveHandler(DrawerOpenedEvent, value);
		}
	}

	public event EventHandler<DrawerClosingEventArgs> DrawerClosing
	{
		add
		{
			AddHandler(DrawerClosingEvent, value);
		}
		remove
		{
			RemoveHandler(DrawerClosingEvent, value);
		}
	}

	static DrawerHost()
	{
		OpenDrawerCommand = new RoutedCommand();
		CloseDrawerCommand = new RoutedCommand();
		OverlayBackgroundProperty = DependencyProperty.Register("OverlayBackground", typeof(Brush), typeof(DrawerHost), new PropertyMetadata((object)null));
		OpenModeProperty = DependencyProperty.Register("OpenMode", typeof(DrawerHostOpenMode), typeof(DrawerHost), new PropertyMetadata(DrawerHostOpenMode.Default));
		TopDrawerContentProperty = DependencyProperty.Register("TopDrawerContent", typeof(object), typeof(DrawerHost), new PropertyMetadata((object)null));
		TopDrawerContentTemplateProperty = DependencyProperty.Register("TopDrawerContentTemplate", typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata((object)null));
		TopDrawerContentTemplateSelectorProperty = DependencyProperty.Register("TopDrawerContentTemplateSelector", typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata((object)null));
		TopDrawerContentStringFormatProperty = DependencyProperty.Register("TopDrawerContentStringFormat", typeof(string), typeof(DrawerHost), new PropertyMetadata((object)null));
		TopDrawerBackgroundProperty = DependencyProperty.Register("TopDrawerBackground", typeof(Brush), typeof(DrawerHost), new PropertyMetadata((object)null));
		IsTopDrawerOpenProperty = DependencyProperty.Register("IsTopDrawerOpen", typeof(bool), typeof(DrawerHost), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsTopDrawerOpenPropertyChangedCallback));
		TopDrawerZIndexPropertyKey = DependencyProperty.RegisterReadOnly("TopDrawerZIndex", typeof(int), typeof(DrawerHost), new PropertyMetadata(4));
		TopDrawerZIndexProperty = TopDrawerZIndexPropertyKey.DependencyProperty;
		TopDrawerCloseOnClickAwayProperty = DependencyProperty.Register("TopDrawerCloseOnClickAway", typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));
		TopDrawerCornerRadiusProperty = DependencyProperty.Register("TopDrawerCornerRadius", typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));
		LeftDrawerContentProperty = DependencyProperty.Register("LeftDrawerContent", typeof(object), typeof(DrawerHost), new PropertyMetadata((object)null));
		LeftDrawerContentTemplateProperty = DependencyProperty.Register("LeftDrawerContentTemplate", typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata((object)null));
		LeftDrawerContentTemplateSelectorProperty = DependencyProperty.Register("LeftDrawerContentTemplateSelector", typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata((object)null));
		LeftDrawerContentStringFormatProperty = DependencyProperty.Register("LeftDrawerContentStringFormat", typeof(string), typeof(DrawerHost), new PropertyMetadata((object)null));
		LeftDrawerBackgroundProperty = DependencyProperty.Register("LeftDrawerBackground", typeof(Brush), typeof(DrawerHost), new PropertyMetadata((object)null));
		IsLeftDrawerOpenProperty = DependencyProperty.Register("IsLeftDrawerOpen", typeof(bool), typeof(DrawerHost), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsLeftDrawerOpenPropertyChangedCallback));
		LeftDrawerZIndexPropertyKey = DependencyProperty.RegisterReadOnly("LeftDrawerZIndex", typeof(int), typeof(DrawerHost), new PropertyMetadata(2));
		LeftDrawerZIndexProperty = LeftDrawerZIndexPropertyKey.DependencyProperty;
		LeftDrawerCloseOnClickAwayProperty = DependencyProperty.Register("LeftDrawerCloseOnClickAway", typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));
		LeftDrawerCornerRadiusProperty = DependencyProperty.Register("LeftDrawerCornerRadius", typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));
		RightDrawerContentProperty = DependencyProperty.Register("RightDrawerContent", typeof(object), typeof(DrawerHost), new PropertyMetadata((object)null));
		RightDrawerContentTemplateProperty = DependencyProperty.Register("RightDrawerContentTemplate", typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata((object)null));
		RightDrawerContentTemplateSelectorProperty = DependencyProperty.Register("RightDrawerContentTemplateSelector", typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata((object)null));
		RightDrawerContentStringFormatProperty = DependencyProperty.Register("RightDrawerContentStringFormat", typeof(string), typeof(DrawerHost), new PropertyMetadata((object)null));
		RightDrawerBackgroundProperty = DependencyProperty.Register("RightDrawerBackground", typeof(Brush), typeof(DrawerHost), new PropertyMetadata((object)null));
		IsRightDrawerOpenProperty = DependencyProperty.Register("IsRightDrawerOpen", typeof(bool), typeof(DrawerHost), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsRightDrawerOpenPropertyChangedCallback));
		RightDrawerZIndexPropertyKey = DependencyProperty.RegisterReadOnly("RightDrawerZIndex", typeof(int), typeof(DrawerHost), new PropertyMetadata(1));
		RightDrawerZIndexProperty = RightDrawerZIndexPropertyKey.DependencyProperty;
		RightDrawerCloseOnClickAwayProperty = DependencyProperty.Register("RightDrawerCloseOnClickAway", typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));
		RightDrawerCornerRadiusProperty = DependencyProperty.Register("RightDrawerCornerRadius", typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));
		BottomDrawerContentProperty = DependencyProperty.Register("BottomDrawerContent", typeof(object), typeof(DrawerHost), new PropertyMetadata((object)null));
		BottomDrawerContentTemplateProperty = DependencyProperty.Register("BottomDrawerContentTemplate", typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata((object)null));
		BottomDrawerContentTemplateSelectorProperty = DependencyProperty.Register("BottomDrawerContentTemplateSelector", typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata((object)null));
		BottomDrawerContentStringFormatProperty = DependencyProperty.Register("BottomDrawerContentStringFormat", typeof(string), typeof(DrawerHost), new PropertyMetadata((object)null));
		BottomDrawerBackgroundProperty = DependencyProperty.Register("BottomDrawerBackground", typeof(Brush), typeof(DrawerHost), new PropertyMetadata((object)null));
		IsBottomDrawerOpenProperty = DependencyProperty.Register("IsBottomDrawerOpen", typeof(bool), typeof(DrawerHost), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsBottomDrawerOpenPropertyChangedCallback));
		BottomDrawerZIndexPropertyKey = DependencyProperty.RegisterReadOnly("BottomDrawerZIndex", typeof(int), typeof(DrawerHost), new PropertyMetadata(3));
		BottomDrawerZIndexProperty = BottomDrawerZIndexPropertyKey.DependencyProperty;
		BottomDrawerCloseOnClickAwayProperty = DependencyProperty.Register("BottomDrawerCloseOnClickAway", typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));
		BottomDrawerCornerRadiusProperty = DependencyProperty.Register("BottomDrawerCornerRadius", typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));
		DrawerOpenedEvent = EventManager.RegisterRoutedEvent("DrawerOpened", RoutingStrategy.Bubble, typeof(EventHandler<DrawerOpenedEventArgs>), typeof(DrawerHost));
		DrawerClosingEvent = EventManager.RegisterRoutedEvent("DrawerClosing", RoutingStrategy.Bubble, typeof(EventHandler<DrawerClosingEventArgs>), typeof(DrawerHost));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DrawerHost), new FrameworkPropertyMetadata(typeof(DrawerHost)));
	}

	public DrawerHost()
	{
		CommandBindings.Add(new CommandBinding(OpenDrawerCommand, OpenDrawerHandler));
		CommandBindings.Add(new CommandBinding(CloseDrawerCommand, CloseDrawerHandler));
	}

	protected void OnDrawerOpened(DrawerOpenedEventArgs eventArgs)
	{
		RaiseEvent(eventArgs);
	}

	protected void OnDrawerClosing(DrawerClosingEventArgs eventArgs)
	{
		RaiseEvent(eventArgs);
	}

	public override void OnApplyTemplate()
	{
		if (_templateContentCoverElement != null)
		{
			_templateContentCoverElement.PreviewMouseLeftButtonUp += TemplateContentCoverElementOnPreviewMouseLeftButtonUp;
		}
		WireDrawer(_leftDrawerElement, unwire: true);
		WireDrawer(_topDrawerElement, unwire: true);
		WireDrawer(_rightDrawerElement, unwire: true);
		WireDrawer(_bottomDrawerElement, unwire: true);
		base.OnApplyTemplate();
		_templateContentCoverElement = GetTemplateChild("PART_ContentCover") as FrameworkElement;
		if (_templateContentCoverElement != null)
		{
			_templateContentCoverElement.PreviewMouseLeftButtonUp += TemplateContentCoverElementOnPreviewMouseLeftButtonUp;
		}
		_leftDrawerElement = WireDrawer(GetTemplateChild("PART_LeftDrawer") as FrameworkElement, unwire: false);
		_topDrawerElement = WireDrawer(GetTemplateChild("PART_TopDrawer") as FrameworkElement, unwire: false);
		_rightDrawerElement = WireDrawer(GetTemplateChild("PART_RightDrawer") as FrameworkElement, unwire: false);
		_bottomDrawerElement = WireDrawer(GetTemplateChild("PART_BottomDrawer") as FrameworkElement, unwire: false);
		UpdateVisualStates(false);
	}

	private FrameworkElement? WireDrawer(FrameworkElement? drawerElement, bool unwire)
	{
		if (drawerElement == null)
		{
			return null;
		}
		if (unwire)
		{
			drawerElement.GotFocus -= DrawerElement_GotFocus;
			drawerElement.MouseDown -= DrawerElement_MouseDown;
			return drawerElement;
		}
		drawerElement.GotFocus += DrawerElement_GotFocus;
		drawerElement.MouseDown += DrawerElement_MouseDown;
		return drawerElement;
	}

	private void DrawerElement_MouseDown(object sender, MouseButtonEventArgs e)
	{
		ReactToFocus(sender);
	}

	private void DrawerElement_GotFocus(object sender, RoutedEventArgs e)
	{
		ReactToFocus(sender);
	}

	private void ReactToFocus(object sender)
	{
		if (sender == _leftDrawerElement)
		{
			PrepareZIndexes(LeftDrawerZIndexPropertyKey);
		}
		else if (sender == _topDrawerElement)
		{
			PrepareZIndexes(TopDrawerZIndexPropertyKey);
		}
		else if (sender == _rightDrawerElement)
		{
			PrepareZIndexes(RightDrawerZIndexPropertyKey);
		}
		else if (sender == _bottomDrawerElement)
		{
			PrepareZIndexes(BottomDrawerZIndexPropertyKey);
		}
	}

	private void TemplateContentCoverElementOnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs mouseButtonEventArgs)
	{
		if (LeftDrawerCloseOnClickAway)
		{
			SetCurrentValue(IsLeftDrawerOpenProperty, false);
		}
		if (RightDrawerCloseOnClickAway)
		{
			SetCurrentValue(IsRightDrawerOpenProperty, false);
		}
		if (TopDrawerCloseOnClickAway)
		{
			SetCurrentValue(IsTopDrawerOpenProperty, false);
		}
		if (BottomDrawerCloseOnClickAway)
		{
			SetCurrentValue(IsBottomDrawerOpenProperty, false);
		}
	}

	private void UpdateVisualStates(bool? useTransitions = null)
	{
		bool flag = IsTopDrawerOpen || IsLeftDrawerOpen || IsBottomDrawerOpen || IsRightDrawerOpen;
		VisualStateManager.GoToState(this, (!flag) ? "AllClosed" : "AnyOpen", useTransitions ?? (!TransitionAssist.GetDisableTransitions(this)));
		VisualStateManager.GoToState(this, IsLeftDrawerOpen ? "LeftDrawerOpen" : "LeftDrawerClosed", useTransitions ?? (!TransitionAssist.GetDisableTransitions(this)));
		VisualStateManager.GoToState(this, IsTopDrawerOpen ? "TopDrawerOpen" : "TopDrawerClosed", useTransitions ?? (!TransitionAssist.GetDisableTransitions(this)));
		VisualStateManager.GoToState(this, IsRightDrawerOpen ? "RightDrawerOpen" : "RightDrawerClosed", useTransitions ?? (!TransitionAssist.GetDisableTransitions(this)));
		VisualStateManager.GoToState(this, IsBottomDrawerOpen ? "BottomDrawerOpen" : "BottomDrawerClosed", useTransitions ?? (!TransitionAssist.GetDisableTransitions(this)));
	}

	private static void IsTopDrawerOpenPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		IsDrawerOpenPropertyChanged(dependencyObject, dependencyPropertyChangedEventArgs, Dock.Top);
	}

	private static void IsLeftDrawerOpenPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		IsDrawerOpenPropertyChanged(dependencyObject, dependencyPropertyChangedEventArgs, Dock.Left);
	}

	private static void IsRightDrawerOpenPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		IsDrawerOpenPropertyChanged(dependencyObject, dependencyPropertyChangedEventArgs, Dock.Right);
	}

	private static void IsBottomDrawerOpenPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		IsDrawerOpenPropertyChanged(dependencyObject, dependencyPropertyChangedEventArgs, Dock.Bottom);
	}

	private static void IsDrawerOpenPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs, Dock dock)
	{
		DrawerHost drawerHost = (DrawerHost)dependencyObject;
		if (!(bool)dependencyPropertyChangedEventArgs.NewValue)
		{
			DrawerClosingEventArgs e = new DrawerClosingEventArgs(dock, DrawerClosingEvent);
			drawerHost.OnDrawerClosing(e);
			if (e.IsCancelled)
			{
				drawerHost.SetCurrentValue(dependencyPropertyChangedEventArgs.Property, dependencyPropertyChangedEventArgs.OldValue);
				return;
			}
		}
		if (!drawerHost._lockZIndexes && (bool)dependencyPropertyChangedEventArgs.NewValue)
		{
			drawerHost.PrepareZIndexes(drawerHost._zIndexPropertyLookup[dependencyPropertyChangedEventArgs.Property]);
		}
		drawerHost.UpdateVisualStates();
		if ((bool)dependencyPropertyChangedEventArgs.NewValue)
		{
			RaiseDrawerOpened(drawerHost, dock);
		}
	}

	private static void RaiseDrawerOpened(DrawerHost drawerHost, Dock dock)
	{
		DrawerOpenedEventArgs eventArgs = new DrawerOpenedEventArgs(dock, DrawerOpenedEvent);
		drawerHost.OnDrawerOpened(eventArgs);
	}

	private void PrepareZIndexes(DependencyPropertyKey zIndexDependencyPropertyKey)
	{
		foreach (var item in new DependencyPropertyKey[1] { zIndexDependencyPropertyKey }.Concat(from dpk in _zIndexPropertyLookup.Values.Except(new DependencyPropertyKey[1] { zIndexDependencyPropertyKey })
			orderby (int)GetValue(dpk.DependencyProperty) descending
			select dpk).Reverse().Select((DependencyPropertyKey dpk, int idx) => new { dpk, idx }))
		{
			SetValue(item.dpk, item.idx);
		}
	}

	private void CloseDrawerHandler(object sender, ExecutedRoutedEventArgs executedRoutedEventArgs)
	{
		if (executedRoutedEventArgs.Handled)
		{
			return;
		}
		if (executedRoutedEventArgs.Parameter is Dock dock)
		{
			DrawerClosingEventArgs e = new DrawerClosingEventArgs(dock, DrawerClosingEvent);
			OnDrawerClosing(e);
			if (e.IsCancelled)
			{
				return;
			}
		}
		SetOpenFlag(executedRoutedEventArgs, value: false);
		executedRoutedEventArgs.Handled = true;
	}

	private void OpenDrawerHandler(object sender, ExecutedRoutedEventArgs executedRoutedEventArgs)
	{
		if (!executedRoutedEventArgs.Handled)
		{
			SetOpenFlag(executedRoutedEventArgs, value: true);
			executedRoutedEventArgs.Handled = true;
		}
	}

	private void SetOpenFlag(ExecutedRoutedEventArgs executedRoutedEventArgs, bool value)
	{
		object parameter = executedRoutedEventArgs.Parameter;
		if (parameter is Dock)
		{
			switch ((Dock)parameter)
			{
			case Dock.Left:
				SetCurrentValue(IsLeftDrawerOpenProperty, value);
				break;
			case Dock.Top:
				SetCurrentValue(IsTopDrawerOpenProperty, value);
				break;
			case Dock.Right:
				SetCurrentValue(IsRightDrawerOpenProperty, value);
				break;
			case Dock.Bottom:
				SetCurrentValue(IsBottomDrawerOpenProperty, value);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			return;
		}
		try
		{
			_lockZIndexes = true;
			SetCurrentValue(IsLeftDrawerOpenProperty, value);
			SetCurrentValue(IsTopDrawerOpenProperty, value);
			SetCurrentValue(IsRightDrawerOpenProperty, value);
			SetCurrentValue(IsBottomDrawerOpenProperty, value);
		}
		finally
		{
			_lockZIndexes = false;
		}
	}
}
