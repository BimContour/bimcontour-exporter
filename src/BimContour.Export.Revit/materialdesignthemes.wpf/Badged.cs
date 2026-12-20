using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MaterialDesignThemes.Wpf;

[TemplatePart(Name = "PART_BadgeContainer", Type = typeof(UIElement))]
internal class Badged : ContentControl
{
	public const string BadgeContainerPartName = "PART_BadgeContainer";

	protected FrameworkElement? _badgeContainer;

	private static readonly CornerRadius DefaultCornerRadius;

	public static readonly DependencyProperty BadgeProperty;

	public static readonly DependencyProperty BadgeBackgroundProperty;

	public static readonly DependencyProperty BadgeForegroundProperty;

	public static readonly DependencyProperty BadgePlacementModeProperty;

	public static readonly RoutedEvent BadgeChangedEvent;

	private static readonly DependencyPropertyKey IsBadgeSetPropertyKey;

	public static readonly DependencyProperty IsBadgeSetProperty;

	public static readonly DependencyProperty BadgeChangedStoryboardProperty;

	public static readonly DependencyProperty BadgeColorZoneModeProperty;

	public static readonly DependencyProperty CornerRadiusProperty;

	public object? Badge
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

	public Brush? BadgeBackground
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

	public Brush? BadgeForeground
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

	public Storyboard? BadgeChangedStoryboard
	{
		get
		{
			return (Storyboard)GetValue(BadgeChangedStoryboardProperty);
		}
		set
		{
			SetValue(BadgeChangedStoryboardProperty, value);
		}
	}

	public ColorZoneMode BadgeColorZoneMode
	{
		get
		{
			return (ColorZoneMode)GetValue(BadgeColorZoneModeProperty);
		}
		set
		{
			SetValue(BadgeColorZoneModeProperty, value);
		}
	}

	public CornerRadius CornerRadius
	{
		get
		{
			return (CornerRadius)GetValue(CornerRadiusProperty);
		}
		set
		{
			SetValue(CornerRadiusProperty, value);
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
		Badged badged = (Badged)d;
		badged.IsBadgeSet = !string.IsNullOrWhiteSpace(e.NewValue as string) || (e.NewValue != null && !(e.NewValue is string));
		RoutedPropertyChangedEventArgs<object> e2 = new RoutedPropertyChangedEventArgs<object>(e.OldValue, e.NewValue)
		{
			RoutedEvent = BadgeChangedEvent
		};
		badged.RaiseEvent(e2);
	}

	static Badged()
	{
		DefaultCornerRadius = new CornerRadius(9.0);
		BadgeProperty = DependencyProperty.Register("Badge", typeof(object), typeof(Badged), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsArrange, OnBadgeChanged));
		BadgeBackgroundProperty = DependencyProperty.Register("BadgeBackground", typeof(Brush), typeof(Badged), new PropertyMetadata((object)null));
		BadgeForegroundProperty = DependencyProperty.Register("BadgeForeground", typeof(Brush), typeof(Badged), new PropertyMetadata((object)null));
		BadgePlacementModeProperty = DependencyProperty.Register("BadgePlacementMode", typeof(BadgePlacementMode), typeof(Badged), new PropertyMetadata(BadgePlacementMode.TopLeft));
		BadgeChangedEvent = EventManager.RegisterRoutedEvent("BadgeChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<object>), typeof(Badged));
		IsBadgeSetPropertyKey = DependencyProperty.RegisterReadOnly("IsBadgeSet", typeof(bool), typeof(Badged), new PropertyMetadata(false));
		IsBadgeSetProperty = IsBadgeSetPropertyKey.DependencyProperty;
		BadgeChangedStoryboardProperty = DependencyProperty.Register("BadgeChangedStoryboard", typeof(Storyboard), typeof(Badged), new PropertyMetadata((object)null));
		BadgeColorZoneModeProperty = DependencyProperty.Register("BadgeColorZoneMode", typeof(ColorZoneMode), typeof(Badged), new PropertyMetadata(ColorZoneMode.Standard));
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(Badged), new PropertyMetadata(DefaultCornerRadius));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Badged), new FrameworkPropertyMetadata(typeof(Badged)));
	}

	public override void OnApplyTemplate()
	{
		BadgeChanged -= OnBadgeChanged;
		base.OnApplyTemplate();
		_badgeContainer = GetTemplateChild("PART_BadgeContainer") as FrameworkElement;
		BadgeChanged += OnBadgeChanged;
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

	private void OnBadgeChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (_badgeContainer != null && BadgeChangedStoryboard != null)
		{
			_badgeContainer.BeginStoryboard(BadgeChangedStoryboard);
		}
	}
}
