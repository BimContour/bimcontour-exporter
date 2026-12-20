using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

[TemplatePart(Name = "PaneClipRectangle", Type = typeof(RectangleGeometry))]
[TemplatePart(Name = "LightDismissLayer", Type = typeof(Rectangle))]
[TemplatePart(Name = "PART_ResizingThumb", Type = typeof(MetroThumb))]
[TemplateVisualState(Name = "Closed                 ", GroupName = "DisplayModeStates")]
[TemplateVisualState(Name = "ClosedCompactLeft      ", GroupName = "DisplayModeStates")]
[TemplateVisualState(Name = "ClosedCompactRight     ", GroupName = "DisplayModeStates")]
[TemplateVisualState(Name = "OpenOverlayLeft        ", GroupName = "DisplayModeStates")]
[TemplateVisualState(Name = "OpenOverlayRight       ", GroupName = "DisplayModeStates")]
[TemplateVisualState(Name = "OpenInlineLeft         ", GroupName = "DisplayModeStates")]
[TemplateVisualState(Name = "OpenInlineRight        ", GroupName = "DisplayModeStates")]
[TemplateVisualState(Name = "OpenCompactOverlayLeft ", GroupName = "DisplayModeStates")]
[TemplateVisualState(Name = "OpenCompactOverlayRight", GroupName = "DisplayModeStates")]
[ContentProperty("Content")]
[StyleTypedProperty(Property = "ResizeThumbStyle", StyleTargetType = typeof(MetroThumb))]
internal class SplitView : Control
{
	private Rectangle lightDismissLayer;

	private RectangleGeometry paneClipRectangle;

	private MetroThumb resizingThumb;

	public static readonly DependencyProperty CompactPaneLengthProperty = DependencyProperty.Register("CompactPaneLength", typeof(double), typeof(SplitView), new PropertyMetadata(0.0, OnCompactPaneLengthPropertyChangedCallback));

	public static readonly DependencyProperty ContentProperty = DependencyProperty.Register("Content", typeof(UIElement), typeof(SplitView), new PropertyMetadata(null));

	public static readonly DependencyProperty DisplayModeProperty = DependencyProperty.Register("DisplayMode", typeof(SplitViewDisplayMode), typeof(SplitView), new PropertyMetadata(SplitViewDisplayMode.Overlay, OnDisplayModePropertyChangedCallback));

	public static readonly DependencyProperty IsPaneOpenProperty = DependencyProperty.Register("IsPaneOpen", typeof(bool), typeof(SplitView), new PropertyMetadata(BooleanBoxes.FalseBox, OnIsPaneOpenChanged));

	public static readonly DependencyProperty OverlayBrushProperty = DependencyProperty.Register("OverlayBrush", typeof(Brush), typeof(SplitView), new PropertyMetadata(Brushes.Transparent));

	public static readonly DependencyProperty OpenPaneLengthProperty = DependencyProperty.Register("OpenPaneLength", typeof(double), typeof(SplitView), new PropertyMetadata(0.0, OnOpenPaneLengthPropertyChangedCallback, OnOpenPaneLengthCoerceValueCallback));

	public static readonly DependencyProperty MinimumOpenPaneLengthProperty = DependencyProperty.Register("MinimumOpenPaneLength", typeof(double), typeof(SplitView), new PropertyMetadata(100.0, MinimumOpenPaneLengthPropertyChangedCallback));

	public static readonly DependencyProperty MaximumOpenPaneLengthProperty = DependencyProperty.Register("MaximumOpenPaneLength", typeof(double), typeof(SplitView), new PropertyMetadata(500.0, OnMaximumOpenPaneLengthPropertyChangedCallback));

	public static readonly DependencyProperty CanResizeOpenPaneProperty = DependencyProperty.Register("CanResizeOpenPane", typeof(bool), typeof(SplitView), new PropertyMetadata(BooleanBoxes.FalseBox, OnCanResizeOpenPanePropertyChangedCallback));

	public static readonly DependencyProperty ResizeThumbStyleProperty = DependencyProperty.Register("ResizeThumbStyle", typeof(Style), typeof(SplitView), new PropertyMetadata(null));

	public static readonly DependencyProperty PaneProperty = DependencyProperty.Register("Pane", typeof(UIElement), typeof(SplitView), new PropertyMetadata(null, UpdateLogicalChild));

	public static readonly DependencyProperty PaneBackgroundProperty = DependencyProperty.Register("PaneBackground", typeof(Brush), typeof(SplitView), new PropertyMetadata(null));

	public static readonly DependencyProperty PaneForegroundProperty = DependencyProperty.Register("PaneForeground", typeof(Brush), typeof(SplitView), new PropertyMetadata(null));

	public static readonly DependencyProperty PanePlacementProperty = DependencyProperty.Register("PanePlacement", typeof(SplitViewPanePlacement), typeof(SplitView), new PropertyMetadata(SplitViewPanePlacement.Left, OnPanePlacementPropertyChangedCallback));

	public static readonly DependencyProperty TemplateSettingsProperty = DependencyProperty.Register("TemplateSettings", typeof(SplitViewTemplateSettings), typeof(SplitView), new PropertyMetadata(null));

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

	public UIElement Content
	{
		get
		{
			return (UIElement)GetValue(ContentProperty);
		}
		set
		{
			SetValue(ContentProperty, value);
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

	public Brush OverlayBrush
	{
		get
		{
			return (Brush)GetValue(OverlayBrushProperty);
		}
		set
		{
			SetValue(OverlayBrushProperty, value);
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

	public UIElement Pane
	{
		get
		{
			return (UIElement)GetValue(PaneProperty);
		}
		set
		{
			SetValue(PaneProperty, value);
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

	public SplitViewTemplateSettings TemplateSettings
	{
		get
		{
			return (SplitViewTemplateSettings)GetValue(TemplateSettingsProperty);
		}
		private set
		{
			SetValue(TemplateSettingsProperty, value);
		}
	}

	protected override IEnumerator LogicalChildren
	{
		get
		{
			ArrayList arrayList = new ArrayList();
			if (Pane != null)
			{
				arrayList.Add(Pane);
			}
			if (Content != null)
			{
				arrayList.Add(Content);
			}
			return arrayList.GetEnumerator();
		}
	}

	public event EventHandler PaneClosed;

	public event EventHandler<SplitViewPaneClosingEventArgs> PaneClosing;

	private static void OnCompactPaneLengthPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.NewValue is double && dependencyObject is SplitView splitView)
		{
			splitView.CoerceValue(OpenPaneLengthProperty);
			splitView.TemplateSettings?.Update();
			splitView.ChangeVisualState(animated: true, reset: true);
		}
	}

	private static void OnDisplayModePropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.NewValue is SplitViewDisplayMode && dependencyObject is SplitView splitView)
		{
			splitView.CoerceValue(OpenPaneLengthProperty);
			splitView.ChangeVisualState(animated: true, reset: false);
		}
	}

	private static void OnIsPaneOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SplitView splitView = d as SplitView;
		bool flag = (bool)e.NewValue;
		bool flag2 = (bool)e.OldValue;
		if (splitView != null && flag != flag2)
		{
			if (flag)
			{
				splitView.ChangeVisualState(animated: true, reset: false);
			}
			else
			{
				splitView.OnIsPaneOpenChanged();
			}
		}
	}

	private static object OnOpenPaneLengthCoerceValueCallback(DependencyObject dependencyObject, object inputValue)
	{
		if (dependencyObject is SplitView { ActualWidth: >0.0 } splitView && inputValue is double num)
		{
			double num2 = ((splitView.DisplayMode == SplitViewDisplayMode.CompactInline || splitView.DisplayMode == SplitViewDisplayMode.CompactOverlay) ? Math.Max(splitView.CompactPaneLength, splitView.MinimumOpenPaneLength) : Math.Max(0.0, splitView.MinimumOpenPaneLength));
			if (num2 < 0.0)
			{
				num2 = 0.0;
			}
			double num3 = Math.Min(splitView.ActualWidth, splitView.MaximumOpenPaneLength);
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

	private static void OnOpenPaneLengthPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != e.OldValue && dependencyObject is SplitView { TemplateSettings: var templateSettings } splitView)
		{
			templateSettings?.Update();
			splitView.ChangeVisualState(animated: true, reset: true);
		}
	}

	private static void MinimumOpenPaneLengthPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.NewValue is double && dependencyObject is SplitView splitView)
		{
			splitView.CoerceValue(OpenPaneLengthProperty);
			splitView.TemplateSettings?.Update();
			splitView.ChangeVisualState(animated: true, reset: true);
		}
	}

	private static void OnMaximumOpenPaneLengthPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.NewValue is double && dependencyObject is SplitView splitView)
		{
			splitView.CoerceValue(OpenPaneLengthProperty);
			splitView.TemplateSettings?.Update();
			splitView.ChangeVisualState(animated: true, reset: true);
		}
	}

	private static void OnCanResizeOpenPanePropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.NewValue is bool && dependencyObject is SplitView splitView)
		{
			splitView.CoerceValue(OpenPaneLengthProperty);
		}
	}

	private static void OnPanePlacementPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && e.NewValue is SplitViewPanePlacement && dependencyObject is SplitView splitView)
		{
			splitView.CoerceValue(OpenPaneLengthProperty);
			splitView.ChangeVisualState(animated: true, reset: false);
		}
	}

	public SplitView()
	{
		DefaultStyleKey = typeof(SplitView);
		TemplateSettings = new SplitViewTemplateSettings(this);
		DataContextChanged += SplitViewDataContextChanged;
	}

	private void SplitViewDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (Pane is FrameworkElement frameworkElement)
		{
			frameworkElement.DataContext = DataContext;
		}
	}

	public override void OnApplyTemplate()
	{
		if (lightDismissLayer != null)
		{
			lightDismissLayer.MouseDown -= OnLightDismiss;
		}
		if (resizingThumb != null)
		{
			resizingThumb.DragDelta -= ResizingThumb_DragDelta;
		}
		base.OnApplyTemplate();
		paneClipRectangle = GetTemplateChild("PaneClipRectangle") as RectangleGeometry;
		lightDismissLayer = GetTemplateChild("LightDismissLayer") as Rectangle;
		if (lightDismissLayer != null)
		{
			lightDismissLayer.MouseDown += OnLightDismiss;
		}
		resizingThumb = GetTemplateChild("PART_ResizingThumb") as MetroThumb;
		if (resizingThumb != null)
		{
			resizingThumb.DragDelta += ResizingThumb_DragDelta;
		}
		this.ExecuteWhenLoaded(() =>
		{
			TemplateSettings.Update();
			ChangeVisualState(animated: false, reset: false);
		});
	}

	private void ResizingThumb_DragDelta(object sender, DragDeltaEventArgs e)
	{
		SetCurrentValue(OpenPaneLengthProperty, (PanePlacement == SplitViewPanePlacement.Left) ? (OpenPaneLength + e.HorizontalChange) : (OpenPaneLength - e.HorizontalChange));
	}

	private static void UpdateLogicalChild(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (dependencyObject is SplitView splitView)
		{
			if (e.OldValue is FrameworkElement child)
			{
				splitView.RemoveLogicalChild(child);
			}
			if (e.NewValue is FrameworkElement frameworkElement)
			{
				splitView.AddLogicalChild(frameworkElement);
				frameworkElement.DataContext = splitView.DataContext;
			}
		}
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo info)
	{
		base.OnRenderSizeChanged(info);
		if (IsPaneOpen)
		{
			CoerceValue(OpenPaneLengthProperty);
		}
		if (paneClipRectangle != null)
		{
			paneClipRectangle.Rect = new Rect(0.0, 0.0, OpenPaneLength, ActualHeight);
		}
	}

	protected virtual void ChangeVisualState(bool animated, bool reset)
	{
		if (paneClipRectangle != null)
		{
			paneClipRectangle.Rect = new Rect(0.0, 0.0, OpenPaneLength, ActualHeight);
		}
		string empty = string.Empty;
		if (IsPaneOpen)
		{
			empty += "Open";
			SplitViewDisplayMode displayMode = DisplayMode;
			empty = ((displayMode != SplitViewDisplayMode.CompactInline) ? (empty + DisplayMode) : (empty + "Inline"));
			empty += PanePlacement;
		}
		else
		{
			empty += "Closed";
			if (DisplayMode == SplitViewDisplayMode.CompactInline || DisplayMode == SplitViewDisplayMode.CompactOverlay)
			{
				empty += "Compact";
				empty += PanePlacement;
			}
		}
		if (reset)
		{
			VisualStateManager.GoToState(this, "None", animated);
		}
		VisualStateManager.GoToState(this, empty, animated);
	}

	protected void OnIsPaneOpenChanged()
	{
		bool flag = false;
		if (PaneClosing != null)
		{
			SplitViewPaneClosingEventArgs e = new SplitViewPaneClosingEventArgs();
			Delegate[] invocationList = PaneClosing.GetInvocationList();
			foreach (Delegate obj in invocationList)
			{
				if (obj is EventHandler<SplitViewPaneClosingEventArgs> eventHandler)
				{
					eventHandler(this, e);
					if (e.Cancel)
					{
						flag = true;
						break;
					}
				}
			}
		}
		if (!flag)
		{
			ChangeVisualState(animated: true, reset: false);
			PaneClosed?.Invoke(this, EventArgs.Empty);
		}
		else
		{
			SetCurrentValue(IsPaneOpenProperty, BooleanBoxes.FalseBox);
		}
	}

	private void OnLightDismiss(object sender, MouseButtonEventArgs e)
	{
		SetCurrentValue(IsPaneOpenProperty, BooleanBoxes.FalseBox);
	}
}
