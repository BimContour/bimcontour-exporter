using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace MaterialDesignThemes.Wpf;

internal static class ShadowAssist
{
	private class ShadowLocalInfo
	{
		public double StandardOpacity { get; }

		public ShadowLocalInfo(double standardOpacity)
		{
			StandardOpacity = standardOpacity;
		}
	}

	private static readonly DependencyPropertyKey LocalInfoPropertyKey = DependencyProperty.RegisterAttachedReadOnly("LocalInfo", typeof(ShadowLocalInfo), typeof(ShadowAssist), new PropertyMetadata((object)null));

	public static readonly DependencyProperty DarkenProperty = DependencyProperty.RegisterAttached("Darken", typeof(bool), typeof(ShadowAssist), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender, DarkenPropertyChangedCallback));

	public static readonly DependencyProperty CacheModeProperty = DependencyProperty.RegisterAttached("CacheMode", typeof(CacheMode), typeof(ShadowAssist), new FrameworkPropertyMetadata(new BitmapCache
	{
		EnableClearType = true,
		SnapsToDevicePixels = true
	}, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty ShadowAnimationDurationProperty = DependencyProperty.RegisterAttached("ShadowAnimationDuration", typeof(TimeSpan), typeof(ShadowAssist), new FrameworkPropertyMetadata(new TimeSpan(0, 0, 0, 0, 180), FrameworkPropertyMetadataOptions.Inherits));

	private static void SetLocalInfo(DependencyObject element, ShadowLocalInfo? value)
	{
		element.SetValue(LocalInfoPropertyKey, value);
	}

	private static ShadowLocalInfo? GetLocalInfo(DependencyObject element)
	{
		return (ShadowLocalInfo)element.GetValue(LocalInfoPropertyKey.DependencyProperty);
	}

	private static void DarkenPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		if (!((dependencyObject as UIElement)?.Effect is DropShadowEffect dropShadowEffect))
		{
			return;
		}
		double? to;
		if ((bool)dependencyPropertyChangedEventArgs.NewValue)
		{
			dropShadowEffect.BeginAnimation(DropShadowEffect.OpacityProperty, null);
			SetLocalInfo(dependencyObject, new ShadowLocalInfo(dropShadowEffect.Opacity));
			to = 1.0;
		}
		else
		{
			ShadowLocalInfo localInfo = GetLocalInfo(dependencyObject);
			if (localInfo == null)
			{
				return;
			}
			to = localInfo.StandardOpacity;
		}
		TimeSpan shadowAnimationDuration = GetShadowAnimationDuration(dependencyObject);
		DoubleAnimation animation = new DoubleAnimation
		{
			To = to,
			Duration = new Duration(shadowAnimationDuration),
			FillBehavior = FillBehavior.HoldEnd,
			EasingFunction = new CubicEase(),
			AccelerationRatio = 0.4,
			DecelerationRatio = 0.2
		};
		dropShadowEffect.BeginAnimation(DropShadowEffect.OpacityProperty, animation);
	}

	public static void SetDarken(DependencyObject element, bool value)
	{
		element.SetValue(DarkenProperty, value);
	}

	public static bool GetDarken(DependencyObject element)
	{
		return (bool)element.GetValue(DarkenProperty);
	}

	public static void SetCacheMode(DependencyObject element, CacheMode value)
	{
		element.SetValue(CacheModeProperty, value);
	}

	public static CacheMode GetCacheMode(DependencyObject element)
	{
		return (CacheMode)element.GetValue(CacheModeProperty);
	}

	public static TimeSpan GetShadowAnimationDuration(DependencyObject element)
	{
		return (TimeSpan)element.GetValue(ShadowAnimationDurationProperty);
	}

	public static void SetShadowAnimationDuration(DependencyObject element, TimeSpan value)
	{
		element.SetValue(ShadowAnimationDurationProperty, value);
	}
}
