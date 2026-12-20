using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ControlzEx;

[TemplatePart(Name = "PART_BadgeContainer", Type = typeof(UIElement))]
internal class BadgedEx : ContentControl
{
	public const string BadgeContainerPartName = "PART_BadgeContainer";

	[CLSCompliant(false)]
	protected FrameworkElement _badgeContainer;

	public static readonly DependencyProperty BadgeProperty;

	public static readonly DependencyProperty BadgeFontFamilyProperty;

	public static readonly DependencyProperty BadgeFontStyleProperty;

	public static readonly DependencyProperty BadgeFontWeightProperty;

	public static readonly DependencyProperty BadgeFontStretchProperty;

	public static readonly DependencyProperty BadgeFontSizeProperty;

	public static readonly DependencyProperty BadgeBackgroundProperty;

	public static readonly DependencyProperty BadgeForegroundProperty;

	public static readonly DependencyProperty BadgeBorderBrushProperty;

	public static readonly DependencyProperty BadgeBorderThicknessProperty;

	public static readonly DependencyProperty BadgePlacementModeProperty;

	public static readonly DependencyProperty BadgeMarginProperty;

	public static readonly DependencyProperty BadgeTemplateProperty;

	public static readonly DependencyProperty BadgeTemplateSelectorProperty;

	public static readonly DependencyProperty BadgeStringFormatProperty;

	public static readonly RoutedEvent BadgeChangedEvent;

	private static readonly DependencyPropertyKey IsBadgeSetPropertyKey;

	public static readonly DependencyProperty IsBadgeSetProperty;

	public object Badge
	{
		get
		{
			return GetValue(BadgeProperty);
		}
		set
		{
			SetValue(BadgeProperty, value);
		}
	}

	[Bindable(true)]
	[Localizability(LocalizationCategory.Font)]
	public FontFamily BadgeFontFamily
	{
		get
		{
			return (FontFamily)GetValue(BadgeFontFamilyProperty);
		}
		set
		{
			SetValue(BadgeFontFamilyProperty, value);
		}
	}

	[Bindable(true)]
	public FontStyle BadgeFontStyle
	{
		get
		{
			return (FontStyle)GetValue(BadgeFontStyleProperty);
		}
		set
		{
			SetValue(BadgeFontStyleProperty, value);
		}
	}

	[Bindable(true)]
	public FontWeight BadgeFontWeight
	{
		get
		{
			return (FontWeight)GetValue(BadgeFontWeightProperty);
		}
		set
		{
			SetValue(BadgeFontWeightProperty, value);
		}
	}

	[Bindable(true)]
	public FontStretch BadgeFontStretch
	{
		get
		{
			return (FontStretch)GetValue(BadgeFontStretchProperty);
		}
		set
		{
			SetValue(BadgeFontStretchProperty, value);
		}
	}

	[TypeConverter(typeof(FontSizeConverter))]
	[Localizability(LocalizationCategory.None)]
	public double BadgeFontSize
	{
		get
		{
			return (double)GetValue(BadgeFontSizeProperty);
		}
		set
		{
			SetValue(BadgeFontSizeProperty, value);
		}
	}

	public Brush BadgeBackground
	{
		get
		{
			return (Brush)GetValue(BadgeBackgroundProperty);
		}
		set
		{
			SetValue(BadgeBackgroundProperty, value);
		}
	}

	public Brush BadgeForeground
	{
		get
		{
			return (Brush)GetValue(BadgeForegroundProperty);
		}
		set
		{
			SetValue(BadgeForegroundProperty, value);
		}
	}

	public Brush BadgeBorderBrush
	{
		get
		{
			return (Brush)GetValue(BadgeBorderBrushProperty);
		}
		set
		{
			SetValue(BadgeBorderBrushProperty, value);
		}
	}

	public Thickness BadgeBorderThickness
	{
		get
		{
			return (Thickness)GetValue(BadgeBorderThicknessProperty);
		}
		set
		{
			SetValue(BadgeBorderThicknessProperty, value);
		}
	}

	public BadgePlacementMode BadgePlacementMode
	{
		get
		{
			return (BadgePlacementMode)GetValue(BadgePlacementModeProperty);
		}
		set
		{
			SetValue(BadgePlacementModeProperty, value);
		}
	}

	public Thickness BadgeMargin
	{
		get
		{
			return (Thickness)GetValue(BadgeMarginProperty);
		}
		set
		{
			SetValue(BadgeMarginProperty, value);
		}
	}

	public DataTemplate BadgeTemplate
	{
		get
		{
			return (DataTemplate)GetValue(BadgeTemplateProperty);
		}
		set
		{
			SetValue(BadgeTemplateProperty, value);
		}
	}

	public DataTemplateSelector BadgeTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(BadgeTemplateSelectorProperty);
		}
		set
		{
			SetValue(BadgeTemplateSelectorProperty, value);
		}
	}

	public string BadgeStringFormat
	{
		get
		{
			return (string)GetValue(BadgeStringFormatProperty);
		}
		set
		{
			SetValue(BadgeStringFormatProperty, value);
		}
	}

	public bool IsBadgeSet
	{
		get
		{
			return (bool)GetValue(IsBadgeSetProperty);
		}
		private set
		{
			SetValue(IsBadgeSetPropertyKey, value);
		}
	}

	public event RoutedPropertyChangedEventHandler<object> BadgeChanged
	{
		add
		{
			AddHandler(BadgeChangedEvent, value);
		}
		remove
		{
			RemoveHandler(BadgeChangedEvent, value);
		}
	}

	private static void OnBadgeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BadgedEx badgedEx = (BadgedEx)d;
		badgedEx.IsBadgeSet = !string.IsNullOrWhiteSpace(e.NewValue as string) || (e.NewValue != null && !(e.NewValue is string));
		RoutedPropertyChangedEventArgs<object> e2 = new RoutedPropertyChangedEventArgs<object>(e.OldValue, e.NewValue)
		{
			RoutedEvent = BadgeChangedEvent
		};
		badgedEx.RaiseEvent(e2);
	}

	static BadgedEx()
	{
		BadgeProperty = DependencyProperty.Register("Badge", typeof(object), typeof(BadgedEx), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsArrange, OnBadgeChanged));
		BadgeFontFamilyProperty = DependencyProperty.RegisterAttached("BadgeFontFamily", typeof(FontFamily), typeof(BadgedEx), new FrameworkPropertyMetadata(SystemFonts.MessageFontFamily, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));
		BadgeFontStyleProperty = DependencyProperty.RegisterAttached("BadgeFontStyle", typeof(FontStyle), typeof(BadgedEx), new FrameworkPropertyMetadata(SystemFonts.MessageFontStyle, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));
		BadgeFontWeightProperty = DependencyProperty.RegisterAttached("BadgeFontWeight", typeof(FontWeight), typeof(BadgedEx), new FrameworkPropertyMetadata(SystemFonts.MessageFontWeight, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));
		BadgeFontStretchProperty = DependencyProperty.RegisterAttached("BadgeFontStretch", typeof(FontStretch), typeof(BadgedEx), new FrameworkPropertyMetadata(FontStretches.Normal, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));
		BadgeFontSizeProperty = DependencyProperty.RegisterAttached("BadgeFontSize", typeof(double), typeof(BadgedEx), new FrameworkPropertyMetadata(SystemFonts.MessageFontSize, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));
		BadgeBackgroundProperty = DependencyProperty.Register("BadgeBackground", typeof(Brush), typeof(BadgedEx), new PropertyMetadata((object)null));
		BadgeForegroundProperty = DependencyProperty.Register("BadgeForeground", typeof(Brush), typeof(BadgedEx), new PropertyMetadata((object)null));
		BadgeBorderBrushProperty = DependencyProperty.Register("BadgeBorderBrush", typeof(Brush), typeof(BadgedEx), new PropertyMetadata((object)null));
		BadgeBorderThicknessProperty = DependencyProperty.Register("BadgeBorderThickness", typeof(Thickness), typeof(BadgedEx), new PropertyMetadata(default(Thickness)));
		BadgePlacementModeProperty = DependencyProperty.Register("BadgePlacementMode", typeof(BadgePlacementMode), typeof(BadgedEx), new PropertyMetadata(BadgePlacementMode.TopLeft));
		BadgeMarginProperty = DependencyProperty.Register("BadgeMargin", typeof(Thickness), typeof(BadgedEx), new PropertyMetadata(default(Thickness)));
		BadgeTemplateProperty = DependencyProperty.Register("BadgeTemplate", typeof(DataTemplate), typeof(BadgedEx), new PropertyMetadata(null));
		BadgeTemplateSelectorProperty = DependencyProperty.Register("BadgeTemplateSelector", typeof(DataTemplateSelector), typeof(BadgedEx), new PropertyMetadata(null));
		BadgeStringFormatProperty = DependencyProperty.Register("BadgeStringFormat", typeof(string), typeof(BadgedEx), new FrameworkPropertyMetadata((object)null));
		BadgeChangedEvent = EventManager.RegisterRoutedEvent("BadgeChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<object>), typeof(BadgedEx));
		IsBadgeSetPropertyKey = DependencyProperty.RegisterReadOnly("IsBadgeSet", typeof(bool), typeof(BadgedEx), new PropertyMetadata(false));
		IsBadgeSetProperty = IsBadgeSetPropertyKey.DependencyProperty;
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(BadgedEx), new FrameworkPropertyMetadata(typeof(BadgedEx)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_badgeContainer = GetTemplateChild("PART_BadgeContainer") as FrameworkElement;
	}

	protected override Size ArrangeOverride(Size arrangeBounds)
	{
		Size result = base.ArrangeOverride(arrangeBounds);
		if (_badgeContainer == null)
		{
			return result;
		}
		Size size = _badgeContainer.DesiredSize;
		if ((size.Width <= 0.0 || size.Height <= 0.0) && !double.IsNaN(_badgeContainer.ActualWidth) && !double.IsInfinity(_badgeContainer.ActualWidth) && !double.IsNaN(_badgeContainer.ActualHeight) && !double.IsInfinity(_badgeContainer.ActualHeight))
		{
			size = new Size(_badgeContainer.ActualWidth, _badgeContainer.ActualHeight);
		}
		double num = 0.0 - size.Width / 2.0;
		double num2 = 0.0 - size.Height / 2.0;
		_badgeContainer.Margin = new Thickness(0.0);
		_badgeContainer.Margin = new Thickness(num, num2, num, num2);
		return result;
	}
}
