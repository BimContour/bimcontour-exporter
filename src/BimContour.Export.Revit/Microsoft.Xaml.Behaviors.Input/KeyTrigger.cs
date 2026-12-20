using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Microsoft.Xaml.Behaviors.Input;

internal class KeyTrigger : EventTriggerBase<UIElement>
{
	public static readonly DependencyProperty KeyProperty = DependencyProperty.Register("Key", typeof(Key), typeof(KeyTrigger));

	public static readonly DependencyProperty ModifiersProperty = DependencyProperty.Register("Modifiers", typeof(ModifierKeys), typeof(KeyTrigger));

	public static readonly DependencyProperty ActiveOnFocusProperty = DependencyProperty.Register("ActiveOnFocus", typeof(bool), typeof(KeyTrigger));

	public static readonly DependencyProperty FiredOnProperty = DependencyProperty.Register("FiredOn", typeof(KeyTriggerFiredOn), typeof(KeyTrigger));

	private UIElement targetElement;

	public Key Key
	{
		get
		{
			return (Key)GetValue(KeyProperty);
		}
		set
		{
			SetValue(KeyProperty, value);
		}
	}

	public ModifierKeys Modifiers
	{
		get
		{
			return (ModifierKeys)GetValue(ModifiersProperty);
		}
		set
		{
			SetValue(ModifiersProperty, value);
		}
	}

	public bool ActiveOnFocus
	{
		get
		{
			return (bool)GetValue(ActiveOnFocusProperty);
		}
		set
		{
			SetValue(ActiveOnFocusProperty, value);
		}
	}

	public KeyTriggerFiredOn FiredOn
	{
		get
		{
			return (KeyTriggerFiredOn)GetValue(FiredOnProperty);
		}
		set
		{
			SetValue(FiredOnProperty, value);
		}
	}

	protected override string GetEventName()
	{
		return "Loaded";
	}

	private void OnKeyPress(object sender, KeyEventArgs e)
	{
		bool flag = e.Key == Key;
		if (e.Key == Key.System)
		{
			flag = e.SystemKey == Key;
		}
		bool flag2 = GetActualModifiers() == Modifiers;
		if (flag & flag2)
		{
			InvokeActions(e);
		}
	}

	private static ModifierKeys GetActualModifiers()
	{
		ModifierKeys modifierKeys = ModifierKeys.None;
		if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
		{
			modifierKeys |= ModifierKeys.Control;
		}
		if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift))
		{
			modifierKeys |= ModifierKeys.Shift;
		}
		if (Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt) || Keyboard.IsKeyDown(Key.System))
		{
			modifierKeys |= ModifierKeys.Alt;
		}
		return modifierKeys;
	}

	protected override void OnEvent(EventArgs eventArgs)
	{
		if (ActiveOnFocus)
		{
			targetElement = Source;
		}
		else
		{
			targetElement = GetRoot(Source);
		}
		if (FiredOn == KeyTriggerFiredOn.KeyDown)
		{
			targetElement.KeyDown += OnKeyPress;
		}
		else
		{
			targetElement.KeyUp += OnKeyPress;
		}
		UnregisterLoaded(Source as FrameworkElement);
	}

	protected override void OnDetaching()
	{
		if (targetElement != null)
		{
			if (FiredOn == KeyTriggerFiredOn.KeyDown)
			{
				targetElement.KeyDown -= OnKeyPress;
			}
			else
			{
				targetElement.KeyUp -= OnKeyPress;
			}
		}
		base.OnDetaching();
	}

	private static UIElement GetRoot(DependencyObject current)
	{
		UIElement result = null;
		while (current != null)
		{
			result = current as UIElement;
			current = VisualTreeHelper.GetParent(current);
		}
		return result;
	}
}
