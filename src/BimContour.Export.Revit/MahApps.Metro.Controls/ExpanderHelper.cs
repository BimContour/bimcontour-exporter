#define TRACE
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace MahApps.Metro.Controls;

internal static class ExpanderHelper
{
	public static readonly DependencyProperty HeaderUpStyleProperty = DependencyProperty.RegisterAttached("HeaderUpStyle", typeof(Style), typeof(ExpanderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty HeaderDownStyleProperty = DependencyProperty.RegisterAttached("HeaderDownStyle", typeof(Style), typeof(ExpanderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty HeaderLeftStyleProperty = DependencyProperty.RegisterAttached("HeaderLeftStyle", typeof(Style), typeof(ExpanderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty HeaderRightStyleProperty = DependencyProperty.RegisterAttached("HeaderRightStyle", typeof(Style), typeof(ExpanderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty ExpandStoryboardProperty = DependencyProperty.RegisterAttached("ExpandStoryboard", typeof(Storyboard), typeof(ExpanderHelper), new FrameworkPropertyMetadata(null, OnExpandStoryboardPropertyChangedCallback));

	public static readonly DependencyProperty CollapseStoryboardProperty = DependencyProperty.RegisterAttached("CollapseStoryboard", typeof(Storyboard), typeof(ExpanderHelper), new FrameworkPropertyMetadata(null, OnCollapseStoryboardPropertyChangedCallback));

	internal static readonly DependencyProperty ExpandSiteControlProperty = DependencyProperty.RegisterAttached("ExpandSiteControl", typeof(FrameworkElement), typeof(ExpanderHelper), new PropertyMetadata((object)null));

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Expander))]
	public static Style GetHeaderUpStyle(UIElement element)
	{
		return (Style)element.GetValue(HeaderUpStyleProperty);
	}

	public static void SetHeaderUpStyle(UIElement element, Style value)
	{
		element.SetValue(HeaderUpStyleProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Expander))]
	public static Style GetHeaderDownStyle(UIElement element)
	{
		return (Style)element.GetValue(HeaderDownStyleProperty);
	}

	public static void SetHeaderDownStyle(UIElement element, Style value)
	{
		element.SetValue(HeaderDownStyleProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Expander))]
	public static Style GetHeaderLeftStyle(UIElement element)
	{
		return (Style)element.GetValue(HeaderLeftStyleProperty);
	}

	public static void SetHeaderLeftStyle(UIElement element, Style value)
	{
		element.SetValue(HeaderLeftStyleProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Expander))]
	public static Style GetHeaderRightStyle(UIElement element)
	{
		return (Style)element.GetValue(HeaderRightStyleProperty);
	}

	public static void SetHeaderRightStyle(UIElement element, Style value)
	{
		element.SetValue(HeaderRightStyleProperty, value);
	}

	private static void OnExpandStoryboardPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue == e.NewValue)
		{
			return;
		}
		Expander expander = dependencyObject as Expander;
		if (expander == null)
		{
			return;
		}
		expander.Expanded -= Expander_Expanded;
		expander.ExecuteWhenLoaded(() =>
		{
			if (expander.IsExpanded)
			{
				FrameworkElement expandSite = GetExpandSite(expander);
				if (expandSite != null)
				{
					expandSite.SetCurrentValue(UIElement.OpacityProperty, 1.0);
					expandSite.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Visible);
				}
			}
		});
		if (e.NewValue is Storyboard)
		{
			expander.Expanded += Expander_Expanded;
		}
	}

	private static void Expander_Expanded(object sender, RoutedEventArgs e)
	{
		if (!(e.OriginalSource is Expander expander) || !object.Equals(sender, e.OriginalSource))
		{
			return;
		}
		FrameworkElement expandSite = GetExpandSite(expander);
		if (expandSite == null)
		{
			return;
		}
		Storyboard expandStoryboard = GetExpandStoryboard(expander);
		if (expandStoryboard == null)
		{
			expandSite.SetCurrentValue(UIElement.OpacityProperty, 1.0);
			return;
		}
		try
		{
			expandStoryboard.Begin(expandSite);
		}
		catch (Exception arg)
		{
			Trace.TraceError($"The storyboard {expandStoryboard} could not be applied: {arg}");
		}
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Expander))]
	public static Storyboard GetExpandStoryboard(UIElement element)
	{
		return (Storyboard)element.GetValue(ExpandStoryboardProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Expander))]
	public static void SetExpandStoryboard(UIElement element, Storyboard value)
	{
		element.SetValue(ExpandStoryboardProperty, value);
	}

	private static void OnCollapseStoryboardPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue == e.NewValue)
		{
			return;
		}
		Expander expander = dependencyObject as Expander;
		if (expander == null)
		{
			return;
		}
		expander.Collapsed -= Expander_Collapsed;
		expander.ExecuteWhenLoaded(() =>
		{
			if (!expander.IsExpanded)
			{
				FrameworkElement expandSite = GetExpandSite(expander);
				if (expandSite != null)
				{
					expandSite.SetCurrentValue(UIElement.OpacityProperty, 0.0);
					expandSite.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Collapsed);
				}
			}
		});
		if (e.NewValue is Storyboard)
		{
			expander.Collapsed += Expander_Collapsed;
		}
	}

	private static void Expander_Collapsed(object sender, RoutedEventArgs e)
	{
		if (!(e.OriginalSource is Expander expander) || !object.Equals(sender, e.OriginalSource))
		{
			return;
		}
		FrameworkElement expandSite = GetExpandSite(expander);
		if (expandSite == null)
		{
			return;
		}
		Storyboard collapseStoryboard = GetCollapseStoryboard(expander);
		if (collapseStoryboard == null)
		{
			expandSite.SetCurrentValue(UIElement.OpacityProperty, 0.0);
			return;
		}
		try
		{
			collapseStoryboard.Begin(expandSite);
		}
		catch (Exception arg)
		{
			Trace.TraceError($"The storyboard {collapseStoryboard} could not be applied: {arg}");
		}
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Expander))]
	public static Storyboard GetCollapseStoryboard(UIElement element)
	{
		return (Storyboard)element.GetValue(CollapseStoryboardProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Expander))]
	public static void SetCollapseStoryboard(UIElement element, Storyboard value)
	{
		element.SetValue(CollapseStoryboardProperty, value);
	}

	internal static FrameworkElement GetExpandSite(Expander expander)
	{
		if (expander == null)
		{
			return null;
		}
		FrameworkElement frameworkElement = GetExpandSiteControl(expander);
		if (frameworkElement == null)
		{
			expander.ApplyTemplate();
			frameworkElement = expander.Template?.FindName("ExpandSite", expander) as FrameworkElement;
			SetExpandSiteControl(expander, frameworkElement);
		}
		return frameworkElement;
	}

	internal static FrameworkElement GetExpandSiteControl(UIElement element)
	{
		return (FrameworkElement)element.GetValue(ExpandSiteControlProperty);
	}

	internal static void SetExpandSiteControl(UIElement element, FrameworkElement value)
	{
		element.SetValue(ExpandSiteControlProperty, value);
	}
}
