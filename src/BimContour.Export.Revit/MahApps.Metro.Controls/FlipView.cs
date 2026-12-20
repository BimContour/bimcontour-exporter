using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

[TemplatePart(Name = "PART_Presenter", Type = typeof(TransitioningContentControl))]
[TemplatePart(Name = "PART_BackButton", Type = typeof(Button))]
[TemplatePart(Name = "PART_ForwardButton", Type = typeof(Button))]
[TemplatePart(Name = "PART_UpButton", Type = typeof(Button))]
[TemplatePart(Name = "PART_DownButton", Type = typeof(Button))]
[TemplatePart(Name = "PART_BannerGrid", Type = typeof(Grid))]
[TemplatePart(Name = "PART_BannerLabel", Type = typeof(Label))]
[TemplatePart(Name = "PART_Index", Type = typeof(ListBox))]
[StyleTypedProperty(Property = "NavigationButtonStyle", StyleTargetType = typeof(Button))]
[StyleTypedProperty(Property = "IndexItemContainerStyle", StyleTargetType = typeof(ListBoxItem))]
internal class FlipView : Selector
{
	public static readonly DependencyProperty MouseHoverBorderBrushProperty;

	public static readonly DependencyProperty MouseHoverBorderEnabledProperty;

	public static readonly DependencyProperty MouseHoverBorderThicknessProperty;

	public static readonly DependencyProperty ShowIndexProperty;

	public static readonly DependencyProperty IndexItemContainerStyleProperty;

	public static readonly DependencyProperty IndexPlacementProperty;

	public static readonly DependencyProperty IndexHorizontalAlignmentProperty;

	public static readonly DependencyProperty IndexVerticalAlignmentProperty;

	public static readonly DependencyProperty CircularNavigationProperty;

	public static readonly DependencyProperty NavigationButtonsPositionProperty;

	public static readonly DependencyProperty OrientationProperty;

	public static readonly DependencyProperty LeftTransitionProperty;

	public static readonly DependencyProperty RightTransitionProperty;

	public static readonly DependencyProperty UpTransitionProperty;

	public static readonly DependencyProperty DownTransitionProperty;

	public static readonly DependencyProperty IsBannerEnabledProperty;

	public static readonly DependencyProperty IsNavigationEnabledProperty;

	public static readonly DependencyProperty BannerTextProperty;

	public static readonly DependencyProperty BannerBackgroundProperty;

	public static readonly DependencyProperty BannerTextTemplateProperty;

	public static readonly DependencyProperty BannerTextTemplateSelectorProperty;

	public static readonly DependencyProperty BannerTextStringFormatProperty;

	public static readonly DependencyProperty BannerForegroundProperty;

	public static readonly DependencyProperty BannerOpacityProperty;

	public static readonly DependencyProperty NavigationButtonStyleProperty;

	public static readonly DependencyProperty ButtonBackContentProperty;

	public static readonly DependencyProperty ButtonBackContentTemplateProperty;

	public static readonly DependencyProperty ButtonBackContentStringFormatProperty;

	public static readonly DependencyProperty ButtonForwardContentProperty;

	public static readonly DependencyProperty ButtonForwardContentTemplateProperty;

	public static readonly DependencyProperty ButtonForwardContentStringFormatProperty;

	public static readonly DependencyProperty ButtonUpContentProperty;

	public static readonly DependencyProperty ButtonUpContentTemplateProperty;

	public static readonly DependencyProperty ButtonUpContentStringFormatProperty;

	public static readonly DependencyProperty ButtonDownContentProperty;

	public static readonly DependencyProperty ButtonDownContentTemplateProperty;

	public static readonly DependencyProperty ButtonDownContentStringFormatProperty;

	private const string PART_BackButton = "PART_BackButton";

	private const string PART_BannerGrid = "PART_BannerGrid";

	private const string PART_BannerLabel = "PART_BannerLabel";

	private const string PART_DownButton = "PART_DownButton";

	private const string PART_ForwardButton = "PART_ForwardButton";

	private const string PART_Presenter = "PART_Presenter";

	private const string PART_UpButton = "PART_UpButton";

	private const string PART_Index = "PART_Index";

	private bool loaded;

	private bool allowSelectedIndexChangedCallback = true;

	private Grid bannerGrid;

	private Label bannerLabel;

	private ListBox indexListBox;

	private Button backButton;

	private Button forwardButton;

	private Button downButton;

	private Button upButton;

	private Storyboard hideBannerStoryboard;

	private Storyboard hideControlStoryboard;

	private EventHandler hideControlStoryboardCompletedHandler;

	private TransitioningContentControl presenter;

	private Storyboard showBannerStoryboard;

	private Storyboard showControlStoryboard;

	private object savedBannerText;

	public Brush MouseHoverBorderBrush
	{
		get
		{
			return (Brush)GetValue(MouseHoverBorderBrushProperty);
		}
		set
		{
			SetValue(MouseHoverBorderBrushProperty, value);
		}
	}

	public bool MouseHoverBorderEnabled
	{
		get
		{
			return (bool)GetValue(MouseHoverBorderEnabledProperty);
		}
		set
		{
			SetValue(MouseHoverBorderEnabledProperty, BooleanBoxes.Box(value));
		}
	}

	public Thickness MouseHoverBorderThickness
	{
		get
		{
			return (Thickness)GetValue(MouseHoverBorderThicknessProperty);
		}
		set
		{
			SetValue(MouseHoverBorderThicknessProperty, value);
		}
	}

	public bool ShowIndex
	{
		get
		{
			return (bool)GetValue(ShowIndexProperty);
		}
		set
		{
			SetValue(ShowIndexProperty, BooleanBoxes.Box(value));
		}
	}

	public Style IndexItemContainerStyle
	{
		get
		{
			return (Style)GetValue(IndexItemContainerStyleProperty);
		}
		set
		{
			SetValue(IndexItemContainerStyleProperty, value);
		}
	}

	public NavigationIndexPlacement IndexPlacement
	{
		get
		{
			return (NavigationIndexPlacement)GetValue(IndexPlacementProperty);
		}
		set
		{
			SetValue(IndexPlacementProperty, value);
		}
	}

	public HorizontalAlignment IndexHorizontalAlignment
	{
		get
		{
			return (HorizontalAlignment)GetValue(IndexHorizontalAlignmentProperty);
		}
		set
		{
			SetValue(IndexHorizontalAlignmentProperty, value);
		}
	}

	public VerticalAlignment IndexVerticalAlignment
	{
		get
		{
			return (VerticalAlignment)GetValue(IndexVerticalAlignmentProperty);
		}
		set
		{
			SetValue(IndexVerticalAlignmentProperty, value);
		}
	}

	public bool CircularNavigation
	{
		get
		{
			return (bool)GetValue(CircularNavigationProperty);
		}
		set
		{
			SetValue(CircularNavigationProperty, BooleanBoxes.Box(value));
		}
	}

	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue(NavigationButtonsPosition.Inside)]
	public NavigationButtonsPosition NavigationButtonsPosition
	{
		get
		{
			return (NavigationButtonsPosition)GetValue(NavigationButtonsPositionProperty);
		}
		set
		{
			SetValue(NavigationButtonsPositionProperty, value);
		}
	}

	public Orientation Orientation
	{
		get
		{
			return (Orientation)GetValue(OrientationProperty);
		}
		set
		{
			SetValue(OrientationProperty, value);
		}
	}

	public TransitionType LeftTransition
	{
		get
		{
			return (TransitionType)GetValue(LeftTransitionProperty);
		}
		set
		{
			SetValue(LeftTransitionProperty, value);
		}
	}

	public TransitionType RightTransition
	{
		get
		{
			return (TransitionType)GetValue(RightTransitionProperty);
		}
		set
		{
			SetValue(RightTransitionProperty, value);
		}
	}

	public TransitionType UpTransition
	{
		get
		{
			return (TransitionType)GetValue(UpTransitionProperty);
		}
		set
		{
			SetValue(UpTransitionProperty, value);
		}
	}

	public TransitionType DownTransition
	{
		get
		{
			return (TransitionType)GetValue(DownTransitionProperty);
		}
		set
		{
			SetValue(DownTransitionProperty, value);
		}
	}

	public bool IsBannerEnabled
	{
		get
		{
			return (bool)GetValue(IsBannerEnabledProperty);
		}
		set
		{
			SetValue(IsBannerEnabledProperty, BooleanBoxes.Box(value));
		}
	}

	public bool IsNavigationEnabled
	{
		get
		{
			return (bool)GetValue(IsNavigationEnabledProperty);
		}
		set
		{
			SetValue(IsNavigationEnabledProperty, BooleanBoxes.Box(value));
		}
	}

	public object BannerText
	{
		get
		{
			return GetValue(BannerTextProperty);
		}
		set
		{
			SetValue(BannerTextProperty, value);
		}
	}

	public DataTemplate BannerTextTemplate
	{
		get
		{
			return (DataTemplate)GetValue(BannerTextTemplateProperty);
		}
		set
		{
			SetValue(BannerTextTemplateProperty, value);
		}
	}

	[Bindable(true)]
	[Category("MahApps.Metro")]
	public DataTemplateSelector BannerTextTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(BannerTextTemplateSelectorProperty);
		}
		set
		{
			SetValue(BannerTextTemplateSelectorProperty, value);
		}
	}

	[Bindable(true)]
	[Category("MahApps.Metro")]
	public string BannerTextStringFormat
	{
		get
		{
			return (string)GetValue(BannerTextStringFormatProperty);
		}
		set
		{
			SetValue(BannerTextStringFormatProperty, value);
		}
	}

	public Brush BannerBackground
	{
		get
		{
			return (Brush)GetValue(BannerBackgroundProperty);
		}
		set
		{
			SetValue(BannerBackgroundProperty, value);
		}
	}

	public Brush BannerForeground
	{
		get
		{
			return (Brush)GetValue(BannerForegroundProperty);
		}
		set
		{
			SetValue(BannerForegroundProperty, value);
		}
	}

	public double BannerOpacity
	{
		get
		{
			return (double)GetValue(BannerOpacityProperty);
		}
		set
		{
			SetValue(BannerOpacityProperty, value);
		}
	}

	public Style NavigationButtonStyle
	{
		get
		{
			return (Style)GetValue(NavigationButtonStyleProperty);
		}
		set
		{
			SetValue(NavigationButtonStyleProperty, value);
		}
	}

	[Category("MahApps.Metro")]
	public object ButtonBackContent
	{
		get
		{
			return GetValue(ButtonBackContentProperty);
		}
		set
		{
			SetValue(ButtonBackContentProperty, value);
		}
	}

	public DataTemplate ButtonBackContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(ButtonBackContentTemplateProperty);
		}
		set
		{
			SetValue(ButtonBackContentTemplateProperty, value);
		}
	}

	[Bindable(true)]
	[Category("MahApps.Metro")]
	public string ButtonBackContentStringFormat
	{
		get
		{
			return (string)GetValue(ButtonBackContentStringFormatProperty);
		}
		set
		{
			SetValue(ButtonBackContentStringFormatProperty, value);
		}
	}

	[Category("MahApps.Metro")]
	public object ButtonForwardContent
	{
		get
		{
			return GetValue(ButtonForwardContentProperty);
		}
		set
		{
			SetValue(ButtonForwardContentProperty, value);
		}
	}

	public DataTemplate ButtonForwardContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(ButtonForwardContentTemplateProperty);
		}
		set
		{
			SetValue(ButtonForwardContentTemplateProperty, value);
		}
	}

	[Bindable(true)]
	[Category("MahApps.Metro")]
	public string ButtonForwardContentStringFormat
	{
		get
		{
			return (string)GetValue(ButtonForwardContentStringFormatProperty);
		}
		set
		{
			SetValue(ButtonForwardContentStringFormatProperty, value);
		}
	}

	[Category("MahApps.Metro")]
	public object ButtonUpContent
	{
		get
		{
			return GetValue(ButtonUpContentProperty);
		}
		set
		{
			SetValue(ButtonUpContentProperty, value);
		}
	}

	public DataTemplate ButtonUpContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(ButtonUpContentTemplateProperty);
		}
		set
		{
			SetValue(ButtonUpContentTemplateProperty, value);
		}
	}

	[Bindable(true)]
	[Category("MahApps.Metro")]
	public string ButtonUpContentStringFormat
	{
		get
		{
			return (string)GetValue(ButtonUpContentStringFormatProperty);
		}
		set
		{
			SetValue(ButtonUpContentStringFormatProperty, value);
		}
	}

	[Category("MahApps.Metro")]
	public object ButtonDownContent
	{
		get
		{
			return GetValue(ButtonDownContentProperty);
		}
		set
		{
			SetValue(ButtonDownContentProperty, value);
		}
	}

	public DataTemplate ButtonDownContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(ButtonDownContentTemplateProperty);
		}
		set
		{
			SetValue(ButtonDownContentTemplateProperty, value);
		}
	}

	[Bindable(true)]
	[Category("MahApps.Metro")]
	public string ButtonDownContentStringFormat
	{
		get
		{
			return (string)GetValue(ButtonDownContentStringFormatProperty);
		}
		set
		{
			SetValue(ButtonDownContentStringFormatProperty, value);
		}
	}

	private static void OnIsBannerEnabledPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FlipView flipView = (FlipView)d;
		if (flipView.IsLoaded)
		{
			CheckFlipViewBannerVisibility();
			return;
		}
		flipView.ExecuteWhenLoaded(() =>
		{
			flipView.ApplyTemplate();
			CheckFlipViewBannerVisibility();
		});
		void CheckFlipViewBannerVisibility()
		{
			if ((bool)e.NewValue)
			{
				flipView.ShowBanner();
			}
			else
			{
				flipView.HideBanner();
			}
		}
	}

	static FlipView()
	{
		MouseHoverBorderBrushProperty = DependencyProperty.Register("MouseHoverBorderBrush", typeof(Brush), typeof(FlipView), new PropertyMetadata(Brushes.LightGray));
		MouseHoverBorderEnabledProperty = DependencyProperty.Register("MouseHoverBorderEnabled", typeof(bool), typeof(FlipView), new PropertyMetadata(BooleanBoxes.TrueBox));
		MouseHoverBorderThicknessProperty = DependencyProperty.Register("MouseHoverBorderThickness", typeof(Thickness), typeof(FlipView), new PropertyMetadata(new Thickness(4.0)));
		ShowIndexProperty = DependencyProperty.Register("ShowIndex", typeof(bool), typeof(FlipView), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));
		IndexItemContainerStyleProperty = DependencyProperty.Register("IndexItemContainerStyle", typeof(Style), typeof(FlipView), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));
		IndexPlacementProperty = DependencyProperty.Register("IndexPlacement", typeof(NavigationIndexPlacement), typeof(FlipView), new FrameworkPropertyMetadata(NavigationIndexPlacement.Bottom, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));
		IndexHorizontalAlignmentProperty = DependencyProperty.Register("IndexHorizontalAlignment", typeof(HorizontalAlignment), typeof(FlipView), new FrameworkPropertyMetadata(HorizontalAlignment.Center, FrameworkPropertyMetadataOptions.AffectsArrange));
		IndexVerticalAlignmentProperty = DependencyProperty.Register("IndexVerticalAlignment", typeof(VerticalAlignment), typeof(FlipView), new FrameworkPropertyMetadata(VerticalAlignment.Center, FrameworkPropertyMetadataOptions.AffectsArrange));
		CircularNavigationProperty = DependencyProperty.Register("CircularNavigation", typeof(bool), typeof(FlipView), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, FrameworkPropertyMetadataOptions.AffectsRender, (DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((FlipView)d).DetectControlButtonsStatus();
		}));
		NavigationButtonsPositionProperty = DependencyProperty.Register("NavigationButtonsPosition", typeof(NavigationButtonsPosition), typeof(FlipView), new FrameworkPropertyMetadata(NavigationButtonsPosition.Inside, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange, (DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((FlipView)d).DetectControlButtonsStatus();
		}));
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(FlipView), new PropertyMetadata(Orientation.Horizontal, (DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((FlipView)d).DetectControlButtonsStatus();
		}));
		LeftTransitionProperty = DependencyProperty.Register("LeftTransition", typeof(TransitionType), typeof(FlipView), new PropertyMetadata(TransitionType.LeftReplace));
		RightTransitionProperty = DependencyProperty.Register("RightTransition", typeof(TransitionType), typeof(FlipView), new PropertyMetadata(TransitionType.RightReplace));
		UpTransitionProperty = DependencyProperty.Register("UpTransition", typeof(TransitionType), typeof(FlipView), new PropertyMetadata(TransitionType.Up));
		DownTransitionProperty = DependencyProperty.Register("DownTransition", typeof(TransitionType), typeof(FlipView), new PropertyMetadata(TransitionType.Down));
		IsBannerEnabledProperty = DependencyProperty.Register("IsBannerEnabled", typeof(bool), typeof(FlipView), new UIPropertyMetadata(BooleanBoxes.TrueBox, OnIsBannerEnabledPropertyChangedCallback));
		IsNavigationEnabledProperty = DependencyProperty.Register("IsNavigationEnabled", typeof(bool), typeof(FlipView), new PropertyMetadata(BooleanBoxes.TrueBox, (DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((FlipView)d).DetectControlButtonsStatus();
		}));
		BannerTextProperty = DependencyProperty.Register("BannerText", typeof(object), typeof(FlipView), new FrameworkPropertyMetadata("Banner", FrameworkPropertyMetadataOptions.AffectsRender, (DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((FlipView)d).ExecuteWhenLoaded(() =>
			{
				((FlipView)d).ChangeBannerText(e.NewValue);
			});
		}));
		BannerBackgroundProperty = DependencyProperty.Register("BannerBackground", typeof(Brush), typeof(FlipView), new FrameworkPropertyMetadata(null));
		BannerTextTemplateProperty = DependencyProperty.Register("BannerTextTemplate", typeof(DataTemplate), typeof(FlipView));
		BannerTextTemplateSelectorProperty = DependencyProperty.Register("BannerTextTemplateSelector", typeof(DataTemplateSelector), typeof(FlipView), new FrameworkPropertyMetadata((object)null));
		BannerTextStringFormatProperty = DependencyProperty.Register("BannerTextStringFormat", typeof(string), typeof(FlipView), new FrameworkPropertyMetadata((object)null));
		BannerForegroundProperty = DependencyProperty.Register("BannerForeground", typeof(Brush), typeof(FlipView), new FrameworkPropertyMetadata(SystemColors.ControlTextBrush));
		BannerOpacityProperty = DependencyProperty.Register("BannerOpacity", typeof(double), typeof(FlipView), new UIPropertyMetadata(1.0));
		NavigationButtonStyleProperty = DependencyProperty.Register("NavigationButtonStyle", typeof(Style), typeof(FlipView), new PropertyMetadata(null));
		ButtonBackContentProperty = DependencyProperty.Register("ButtonBackContent", typeof(object), typeof(FlipView), new FrameworkPropertyMetadata(null));
		ButtonBackContentTemplateProperty = DependencyProperty.Register("ButtonBackContentTemplate", typeof(DataTemplate), typeof(FlipView));
		ButtonBackContentStringFormatProperty = DependencyProperty.Register("ButtonBackContentStringFormat", typeof(string), typeof(FlipView), new FrameworkPropertyMetadata((object)null));
		ButtonForwardContentProperty = DependencyProperty.Register("ButtonForwardContent", typeof(object), typeof(FlipView), new FrameworkPropertyMetadata(null));
		ButtonForwardContentTemplateProperty = DependencyProperty.Register("ButtonForwardContentTemplate", typeof(DataTemplate), typeof(FlipView));
		ButtonForwardContentStringFormatProperty = DependencyProperty.Register("ButtonForwardContentStringFormat", typeof(string), typeof(FlipView), new FrameworkPropertyMetadata((object)null));
		ButtonUpContentProperty = DependencyProperty.Register("ButtonUpContent", typeof(object), typeof(FlipView), new FrameworkPropertyMetadata(null));
		ButtonUpContentTemplateProperty = DependencyProperty.Register("ButtonUpContentTemplate", typeof(DataTemplate), typeof(FlipView));
		ButtonUpContentStringFormatProperty = DependencyProperty.Register("ButtonUpContentStringFormat", typeof(string), typeof(FlipView), new FrameworkPropertyMetadata((object)null));
		ButtonDownContentProperty = DependencyProperty.Register("ButtonDownContent", typeof(object), typeof(FlipView), new FrameworkPropertyMetadata(null));
		ButtonDownContentTemplateProperty = DependencyProperty.Register("ButtonDownContentTemplate", typeof(DataTemplate), typeof(FlipView));
		ButtonDownContentStringFormatProperty = DependencyProperty.Register("ButtonDownContentStringFormat", typeof(string), typeof(FlipView), new FrameworkPropertyMetadata((object)null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FlipView), new FrameworkPropertyMetadata(typeof(FlipView)));
		PropertyMetadata previousSelectedIndexPropertyMetadata = Selector.SelectedIndexProperty.GetMetadata(typeof(FlipView));
		Selector.SelectedIndexProperty.OverrideMetadata(typeof(FlipView), new FrameworkPropertyMetadata
		{
			CoerceValueCallback = (DependencyObject d, object value) =>
			{
				if (previousSelectedIndexPropertyMetadata.CoerceValueCallback != null)
				{
					Delegate[] invocationList = previousSelectedIndexPropertyMetadata.CoerceValueCallback.GetInvocationList();
					foreach (Delegate obj in invocationList)
					{
						value = ((CoerceValueCallback)obj)(d, value);
					}
				}
				return CoerceSelectedIndexProperty(d, value);
			}
		});
	}

	public FlipView()
	{
		Loaded += FlipViewLoaded;
	}

	private static object CoerceSelectedIndexProperty(DependencyObject d, object value)
	{
		if (d is FlipView { allowSelectedIndexChangedCallback: not false } flipView)
		{
			flipView.ComputeTransition(flipView.SelectedIndex, (value as int?) ?? flipView.SelectedIndex);
		}
		return value;
	}

	public void GoBack()
	{
		allowSelectedIndexChangedCallback = false;
		try
		{
			presenter.Transition = ((Orientation == Orientation.Horizontal) ? RightTransition : UpTransition);
			if (SelectedIndex > 0)
			{
				SelectedIndex--;
			}
			else if (CircularNavigation)
			{
				SelectedIndex = Items.Count - 1;
			}
		}
		finally
		{
			allowSelectedIndexChangedCallback = true;
		}
	}

	public void GoForward()
	{
		allowSelectedIndexChangedCallback = false;
		try
		{
			presenter.Transition = ((Orientation == Orientation.Horizontal) ? LeftTransition : DownTransition);
			if (SelectedIndex < Items.Count - 1)
			{
				SelectedIndex++;
			}
			else if (CircularNavigation)
			{
				SelectedIndex = 0;
			}
		}
		finally
		{
			allowSelectedIndexChangedCallback = true;
		}
	}

	public void ShowControlButtons()
	{
		this.ExecuteWhenLoaded(() =>
		{
			DetectControlButtonsStatus();
		});
	}

	public void HideControlButtons()
	{
		this.ExecuteWhenLoaded(() =>
		{
			DetectControlButtonsStatus(Visibility.Hidden);
		});
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		showBannerStoryboard = ((Storyboard)Template.Resources["ShowBannerStoryboard"]).Clone();
		hideBannerStoryboard = ((Storyboard)Template.Resources["HideBannerStoryboard"]).Clone();
		showControlStoryboard = ((Storyboard)Template.Resources["ShowControlStoryboard"]).Clone();
		hideControlStoryboard = ((Storyboard)Template.Resources["HideControlStoryboard"]).Clone();
		presenter = GetTemplateChild("PART_Presenter") as TransitioningContentControl;
		if (indexListBox != null)
		{
			indexListBox.SelectionChanged -= OnIndexListBoxSelectionChanged;
		}
		if (forwardButton != null)
		{
			forwardButton.Click -= NextButtonClick;
		}
		if (backButton != null)
		{
			backButton.Click -= PrevButtonClick;
		}
		if (upButton != null)
		{
			upButton.Click -= PrevButtonClick;
		}
		if (downButton != null)
		{
			downButton.Click -= NextButtonClick;
		}
		indexListBox = GetTemplateChild("PART_Index") as ListBox;
		forwardButton = GetTemplateChild("PART_ForwardButton") as Button;
		backButton = GetTemplateChild("PART_BackButton") as Button;
		upButton = GetTemplateChild("PART_UpButton") as Button;
		downButton = GetTemplateChild("PART_DownButton") as Button;
		bannerGrid = GetTemplateChild("PART_BannerGrid") as Grid;
		bannerLabel = GetTemplateChild("PART_BannerLabel") as Label;
		if (forwardButton != null)
		{
			forwardButton.Click += NextButtonClick;
		}
		if (backButton != null)
		{
			backButton.Click += PrevButtonClick;
		}
		if (upButton != null)
		{
			upButton.Click += PrevButtonClick;
		}
		if (downButton != null)
		{
			downButton.Click += NextButtonClick;
		}
		if (bannerLabel != null)
		{
			bannerLabel.Opacity = (IsBannerEnabled ? 1.0 : 0.0);
		}
		this.ExecuteWhenLoaded(() =>
		{
			if (indexListBox != null)
			{
				indexListBox.SelectionChanged += OnIndexListBoxSelectionChanged;
			}
		});
	}

	private void OnIndexListBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.OriginalSource == indexListBox)
		{
			e.Handled = true;
		}
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return new FlipViewItem
		{
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is FlipViewItem;
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnItemsChanged(e);
		DetectControlButtonsStatus();
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		base.OnKeyDown(e);
		bool flag = Orientation == Orientation.Horizontal;
		bool flag2 = Orientation == Orientation.Vertical;
		bool flag3 = (((e.Key == Key.Left) & flag) && backButton != null && backButton.Visibility == Visibility.Visible && backButton.IsEnabled) || (((e.Key == Key.Up) & flag2) && upButton != null && upButton.Visibility == Visibility.Visible && upButton.IsEnabled);
		bool flag4 = (((e.Key == Key.Right) & flag) && forwardButton != null && forwardButton.Visibility == Visibility.Visible && forwardButton.IsEnabled) || (((e.Key == Key.Down) & flag2) && downButton != null && downButton.Visibility == Visibility.Visible && downButton.IsEnabled);
		if (flag3)
		{
			GoBack();
			e.Handled = true;
			Focus();
		}
		else if (flag4)
		{
			GoForward();
			e.Handled = true;
			Focus();
		}
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		base.OnMouseDown(e);
		Focus();
	}

	protected override void OnSelectionChanged(SelectionChangedEventArgs e)
	{
		base.OnSelectionChanged(e);
		FlipViewItem flipViewItem = e.RemovedItems?.OfType<FlipViewItem>().FirstOrDefault();
		if (flipViewItem == null)
		{
			savedBannerText = BannerText;
		}
		FlipViewItem flipViewItem2 = e.AddedItems?.OfType<FlipViewItem>().FirstOrDefault();
		SetCurrentValue(BannerTextProperty, (flipViewItem2 == null) ? savedBannerText : flipViewItem2.BannerText);
		DetectControlButtonsStatus();
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		if (element != item)
		{
			element.SetValue(FrameworkElement.DataContextProperty, item);
		}
		base.PrepareContainerForItemOverride(element, item);
	}

	private void ApplyToNavigationButtons(Action<Button> prevButtonApply, Action<Button> nextButtonApply, Action<Button> inactiveButtonsApply)
	{
		if (prevButtonApply == null)
		{
			throw new ArgumentNullException("prevButtonApply");
		}
		if (nextButtonApply == null)
		{
			throw new ArgumentNullException("nextButtonApply");
		}
		if (inactiveButtonsApply == null)
		{
			throw new ArgumentNullException("inactiveButtonsApply");
		}
		GetNavigationButtons(out var prevButton, out var nextButton, out var inactiveButtons);
		foreach (Button item in inactiveButtons.Where((Button b) => b != null))
		{
			inactiveButtonsApply(item);
		}
		if (prevButton != null)
		{
			prevButtonApply(prevButton);
		}
		if (nextButton != null)
		{
			nextButtonApply(nextButton);
		}
	}

	private void ChangeBannerText(object value = null)
	{
		if (IsBannerEnabled)
		{
			object newValue = value ?? BannerText;
			if (newValue == null || hideControlStoryboard == null)
			{
				return;
			}
			if (hideControlStoryboardCompletedHandler != null)
			{
				hideControlStoryboard.Completed -= hideControlStoryboardCompletedHandler;
			}
			hideControlStoryboardCompletedHandler = (object sender, EventArgs e) =>
			{
				try
				{
					hideControlStoryboard.Completed -= hideControlStoryboardCompletedHandler;
					bannerLabel.Content = newValue;
					bannerLabel.BeginStoryboard(showControlStoryboard, HandoffBehavior.SnapshotAndReplace);
				}
				catch (Exception)
				{
				}
			};
			hideControlStoryboard.Completed += hideControlStoryboardCompletedHandler;
			bannerLabel.BeginStoryboard(hideControlStoryboard, HandoffBehavior.SnapshotAndReplace);
		}
		else
		{
			this.ExecuteWhenLoaded(() =>
			{
				bannerLabel.Content = value ?? BannerText;
			});
		}
	}

	private void ComputeTransition(int fromIndex, int toIndex)
	{
		if (presenter != null)
		{
			if (fromIndex < toIndex)
			{
				presenter.Transition = ((Orientation == Orientation.Horizontal) ? LeftTransition : DownTransition);
			}
			else if (fromIndex > toIndex)
			{
				presenter.Transition = ((Orientation == Orientation.Horizontal) ? RightTransition : UpTransition);
			}
			else
			{
				presenter.Transition = TransitionType.Default;
			}
		}
	}

	private void DetectControlButtonsStatus(Visibility activeButtonsVisibility = Visibility.Visible)
	{
		if (!IsNavigationEnabled)
		{
			activeButtonsVisibility = Visibility.Hidden;
		}
		ApplyToNavigationButtons((Button prev) =>
		{
			prev.Visibility = ((!CircularNavigation && (Items.Count <= 0 || SelectedIndex <= 0)) ? Visibility.Hidden : activeButtonsVisibility);
		}, (Button next) =>
		{
			next.Visibility = ((!CircularNavigation && (Items.Count <= 0 || SelectedIndex >= Items.Count - 1)) ? Visibility.Hidden : activeButtonsVisibility);
		}, (Button inactive) =>
		{
			inactive.Visibility = Visibility.Hidden;
		});
	}

	private void FlipViewLoaded(object sender, RoutedEventArgs e)
	{
		if (backButton == null || forwardButton == null || upButton == null || downButton == null)
		{
			ApplyTemplate();
		}
		if (!loaded)
		{
			Unloaded += FlipViewUnloaded;
			if (SelectedIndex < 0)
			{
				SelectedIndex = 0;
			}
			DetectControlButtonsStatus();
			ShowBanner();
			loaded = true;
		}
	}

	private void FlipViewUnloaded(object sender, RoutedEventArgs e)
	{
		Unloaded -= FlipViewUnloaded;
		if (hideControlStoryboard != null && hideControlStoryboardCompletedHandler != null)
		{
			hideControlStoryboard.Completed -= hideControlStoryboardCompletedHandler;
		}
		loaded = false;
	}

	private void GetNavigationButtons(out Button prevButton, out Button nextButton, out IEnumerable<Button> inactiveButtons)
	{
		if (Orientation == Orientation.Horizontal)
		{
			prevButton = backButton;
			nextButton = forwardButton;
			inactiveButtons = new Button[2] { upButton, downButton };
		}
		else
		{
			prevButton = upButton;
			nextButton = downButton;
			inactiveButtons = new Button[2] { backButton, forwardButton };
		}
	}

	private void HideBanner()
	{
		if (ActualHeight > 0.0)
		{
			bannerLabel?.BeginStoryboard(hideControlStoryboard);
			bannerGrid?.BeginStoryboard(hideBannerStoryboard);
		}
	}

	private void NextButtonClick(object sender, RoutedEventArgs e)
	{
		GoForward();
	}

	private void PrevButtonClick(object sender, RoutedEventArgs e)
	{
		GoBack();
	}

	private void ShowBanner()
	{
		if (IsBannerEnabled)
		{
			ChangeBannerText(BannerText);
			bannerGrid?.BeginStoryboard(showBannerStoryboard);
		}
	}
}
