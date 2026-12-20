using System;
using System.ComponentModel;
using System.Windows;
using Microsoft.Xaml.Behaviors;

namespace MahApps.Metro.Behaviors;

internal class StylizedBehaviors
{
	public static readonly DependencyProperty BehaviorsProperty = DependencyProperty.RegisterAttached("Behaviors", typeof(StylizedBehaviorCollection), typeof(StylizedBehaviors), new FrameworkPropertyMetadata(null, OnPropertyChanged));

	private static readonly DependencyProperty OriginalBehaviorProperty = DependencyProperty.RegisterAttached("OriginalBehavior", typeof(Behavior), typeof(StylizedBehaviors), new UIPropertyMetadata(null));

	[Category("MahApps.Metro")]
	public static StylizedBehaviorCollection GetBehaviors(DependencyObject uie)
	{
		return (StylizedBehaviorCollection)uie.GetValue(BehaviorsProperty);
	}

	public static void SetBehaviors(DependencyObject uie, StylizedBehaviorCollection value)
	{
		uie.SetValue(BehaviorsProperty, value);
	}

	private static void OnPropertyChanged(DependencyObject dpo, DependencyPropertyChangedEventArgs e)
	{
		if (!(dpo is FrameworkElement frameworkElement))
		{
			return;
		}
		StylizedBehaviorCollection stylizedBehaviorCollection = e.NewValue as StylizedBehaviorCollection;
		StylizedBehaviorCollection stylizedBehaviorCollection2 = e.OldValue as StylizedBehaviorCollection;
		if (stylizedBehaviorCollection == stylizedBehaviorCollection2)
		{
			return;
		}
		BehaviorCollection behaviors = Interaction.GetBehaviors(frameworkElement);
		frameworkElement.Unloaded -= FrameworkElementUnloaded;
		if (stylizedBehaviorCollection2 != null)
		{
			foreach (Behavior item in stylizedBehaviorCollection2)
			{
				int indexOf = GetIndexOf(behaviors, item);
				if (indexOf >= 0)
				{
					behaviors.RemoveAt(indexOf);
				}
			}
		}
		if (stylizedBehaviorCollection != null)
		{
			foreach (Behavior item2 in stylizedBehaviorCollection)
			{
				int indexOf2 = GetIndexOf(behaviors, item2);
				if (indexOf2 < 0)
				{
					Behavior behavior = (Behavior)item2.Clone();
					SetOriginalBehavior(behavior, item2);
					behaviors.Add(behavior);
				}
			}
		}
		if (behaviors.Count > 0)
		{
			frameworkElement.Unloaded += FrameworkElementUnloaded;
		}
		frameworkElement.Dispatcher.ShutdownStarted += Dispatcher_ShutdownStarted;
	}

	private static void Dispatcher_ShutdownStarted(object sender, EventArgs e)
	{
	}

	private static void FrameworkElementUnloaded(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement frameworkElement))
		{
			return;
		}
		BehaviorCollection behaviors = Interaction.GetBehaviors(frameworkElement);
		foreach (Behavior item in behaviors)
		{
			item.Detach();
		}
		frameworkElement.Loaded += FrameworkElementLoaded;
	}

	private static void FrameworkElementLoaded(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement frameworkElement))
		{
			return;
		}
		frameworkElement.Loaded -= FrameworkElementLoaded;
		BehaviorCollection behaviors = Interaction.GetBehaviors(frameworkElement);
		foreach (Behavior item in behaviors)
		{
			item.Attach(frameworkElement);
		}
	}

	private static int GetIndexOf(BehaviorCollection itemBehaviors, Behavior behavior)
	{
		int result = -1;
		Behavior originalBehavior = GetOriginalBehavior(behavior);
		for (int i = 0; i < itemBehaviors.Count; i++)
		{
			Behavior behavior2 = itemBehaviors[i];
			if (behavior2 == behavior || behavior2 == originalBehavior)
			{
				result = i;
				break;
			}
			Behavior originalBehavior2 = GetOriginalBehavior(behavior2);
			if (originalBehavior2 == behavior || originalBehavior2 == originalBehavior)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private static Behavior GetOriginalBehavior(DependencyObject obj)
	{
		return obj.GetValue(OriginalBehaviorProperty) as Behavior;
	}

	private static void SetOriginalBehavior(DependencyObject obj, Behavior value)
	{
		obj.SetValue(OriginalBehaviorProperty, value);
	}
}
