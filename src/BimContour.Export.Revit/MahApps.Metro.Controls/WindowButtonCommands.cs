using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using ControlzEx.Native;
using ControlzEx.Theming;

namespace MahApps.Metro.Controls;

[TemplatePart(Name = "PART_Min", Type = typeof(Button))]
[TemplatePart(Name = "PART_Max", Type = typeof(Button))]
[TemplatePart(Name = "PART_Close", Type = typeof(Button))]
[StyleTypedProperty(Property = "LightMinButtonStyle", StyleTargetType = typeof(Button))]
[StyleTypedProperty(Property = "LightMaxButtonStyle", StyleTargetType = typeof(Button))]
[StyleTypedProperty(Property = "LightCloseButtonStyle", StyleTargetType = typeof(Button))]
[StyleTypedProperty(Property = "DarkMinButtonStyle", StyleTargetType = typeof(Button))]
[StyleTypedProperty(Property = "DarkMaxButtonStyle", StyleTargetType = typeof(Button))]
[StyleTypedProperty(Property = "DarkCloseButtonStyle", StyleTargetType = typeof(Button))]
internal class WindowButtonCommands : ContentControl
{
	public delegate void ClosingWindowEventHandler(object sender, ClosingWindowEventHandlerArgs args);

	public static readonly DependencyProperty LightMinButtonStyleProperty;

	public static readonly DependencyProperty LightMaxButtonStyleProperty;

	public static readonly DependencyProperty LightCloseButtonStyleProperty;

	public static readonly DependencyProperty DarkMinButtonStyleProperty;

	public static readonly DependencyProperty DarkMaxButtonStyleProperty;

	public static readonly DependencyProperty DarkCloseButtonStyleProperty;

	public static readonly DependencyProperty ThemeProperty;

	public static readonly DependencyProperty MinimizeProperty;

	public static readonly DependencyProperty MaximizeProperty;

	public static readonly DependencyProperty CloseProperty;

	public static readonly DependencyProperty RestoreProperty;

	internal static readonly DependencyPropertyKey ParentWindowPropertyKey;

	public static readonly DependencyProperty ParentWindowProperty;

	private SafeLibraryHandle user32;

	public Style LightMinButtonStyle
	{
		get
		{
			return (Style)GetValue(LightMinButtonStyleProperty);
		}
		set
		{
			SetValue(LightMinButtonStyleProperty, value);
		}
	}

	public Style LightMaxButtonStyle
	{
		get
		{
			return (Style)GetValue(LightMaxButtonStyleProperty);
		}
		set
		{
			SetValue(LightMaxButtonStyleProperty, value);
		}
	}

	public Style LightCloseButtonStyle
	{
		get
		{
			return (Style)GetValue(LightCloseButtonStyleProperty);
		}
		set
		{
			SetValue(LightCloseButtonStyleProperty, value);
		}
	}

	public Style DarkMinButtonStyle
	{
		get
		{
			return (Style)GetValue(DarkMinButtonStyleProperty);
		}
		set
		{
			SetValue(DarkMinButtonStyleProperty, value);
		}
	}

	public Style DarkMaxButtonStyle
	{
		get
		{
			return (Style)GetValue(DarkMaxButtonStyleProperty);
		}
		set
		{
			SetValue(DarkMaxButtonStyleProperty, value);
		}
	}

	public Style DarkCloseButtonStyle
	{
		get
		{
			return (Style)GetValue(DarkCloseButtonStyleProperty);
		}
		set
		{
			SetValue(DarkCloseButtonStyleProperty, value);
		}
	}

	public string Theme
	{
		get
		{
			return (string)GetValue(ThemeProperty);
		}
		set
		{
			SetValue(ThemeProperty, value);
		}
	}

	public string Minimize
	{
		get
		{
			return (string)GetValue(MinimizeProperty);
		}
		set
		{
			SetValue(MinimizeProperty, value);
		}
	}

	public string Maximize
	{
		get
		{
			return (string)GetValue(MaximizeProperty);
		}
		set
		{
			SetValue(MaximizeProperty, value);
		}
	}

	public string Close
	{
		get
		{
			return (string)GetValue(CloseProperty);
		}
		set
		{
			SetValue(CloseProperty, value);
		}
	}

	public string Restore
	{
		get
		{
			return (string)GetValue(RestoreProperty);
		}
		set
		{
			SetValue(RestoreProperty, value);
		}
	}

	public Window ParentWindow
	{
		get
		{
			return (Window)GetValue(ParentWindowProperty);
		}
		protected set
		{
			SetValue(ParentWindowPropertyKey, value);
		}
	}

	public event ClosingWindowEventHandler ClosingWindow;

	static WindowButtonCommands()
	{
		LightMinButtonStyleProperty = DependencyProperty.Register("LightMinButtonStyle", typeof(Style), typeof(WindowButtonCommands), new PropertyMetadata(null));
		LightMaxButtonStyleProperty = DependencyProperty.Register("LightMaxButtonStyle", typeof(Style), typeof(WindowButtonCommands), new PropertyMetadata(null));
		LightCloseButtonStyleProperty = DependencyProperty.Register("LightCloseButtonStyle", typeof(Style), typeof(WindowButtonCommands), new PropertyMetadata(null));
		DarkMinButtonStyleProperty = DependencyProperty.Register("DarkMinButtonStyle", typeof(Style), typeof(WindowButtonCommands), new PropertyMetadata(null));
		DarkMaxButtonStyleProperty = DependencyProperty.Register("DarkMaxButtonStyle", typeof(Style), typeof(WindowButtonCommands), new PropertyMetadata(null));
		DarkCloseButtonStyleProperty = DependencyProperty.Register("DarkCloseButtonStyle", typeof(Style), typeof(WindowButtonCommands), new PropertyMetadata(null));
		ThemeProperty = DependencyProperty.Register("Theme", typeof(string), typeof(WindowButtonCommands), new PropertyMetadata(ThemeManager.BaseColorLight));
		MinimizeProperty = DependencyProperty.Register("Minimize", typeof(string), typeof(WindowButtonCommands), new PropertyMetadata(null));
		MaximizeProperty = DependencyProperty.Register("Maximize", typeof(string), typeof(WindowButtonCommands), new PropertyMetadata(null));
		CloseProperty = DependencyProperty.Register("Close", typeof(string), typeof(WindowButtonCommands), new PropertyMetadata(null));
		RestoreProperty = DependencyProperty.Register("Restore", typeof(string), typeof(WindowButtonCommands), new PropertyMetadata(null));
		ParentWindowPropertyKey = DependencyProperty.RegisterReadOnly("ParentWindow", typeof(Window), typeof(WindowButtonCommands), new PropertyMetadata(null));
		ParentWindowProperty = ParentWindowPropertyKey.DependencyProperty;
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(WindowButtonCommands), new FrameworkPropertyMetadata(typeof(WindowButtonCommands)));
	}

	public WindowButtonCommands()
	{
		CommandBindings.Add(new CommandBinding(SystemCommands.MinimizeWindowCommand, MinimizeWindow));
		CommandBindings.Add(new CommandBinding(SystemCommands.MaximizeWindowCommand, MaximizeWindow));
		CommandBindings.Add(new CommandBinding(SystemCommands.RestoreWindowCommand, RestoreWindow));
		CommandBindings.Add(new CommandBinding(SystemCommands.CloseWindowCommand, CloseWindow));
		this.BeginInvoke(() =>
		{
			if (ParentWindow == null)
			{
				Window value = this.TryFindParent<Window>();
				SetValue(ParentWindowPropertyKey, value);
			}
			if (string.IsNullOrWhiteSpace(Minimize))
			{
				SetCurrentValue(MinimizeProperty, GetCaption(900));
			}
			if (string.IsNullOrWhiteSpace(Maximize))
			{
				SetCurrentValue(MaximizeProperty, GetCaption(901));
			}
			if (string.IsNullOrWhiteSpace(Close))
			{
				SetCurrentValue(CloseProperty, GetCaption(905));
			}
			if (string.IsNullOrWhiteSpace(Restore))
			{
				SetCurrentValue(RestoreProperty, GetCaption(903));
			}
		}, DispatcherPriority.Loaded);
	}

	private void MinimizeWindow(object sender, ExecutedRoutedEventArgs e)
	{
		if (ParentWindow != null)
		{
			SystemCommands.MinimizeWindow(ParentWindow);
		}
	}

	private void MaximizeWindow(object sender, ExecutedRoutedEventArgs e)
	{
		if (ParentWindow != null)
		{
			SystemCommands.MaximizeWindow(ParentWindow);
		}
	}

	private void RestoreWindow(object sender, ExecutedRoutedEventArgs e)
	{
		if (ParentWindow != null)
		{
			SystemCommands.RestoreWindow(ParentWindow);
		}
	}

	private void CloseWindow(object sender, ExecutedRoutedEventArgs e)
	{
		if (ParentWindow != null)
		{
			ClosingWindowEventHandlerArgs closingWindowEventHandlerArgs = new ClosingWindowEventHandlerArgs();
			ClosingWindow?.Invoke(this, closingWindowEventHandlerArgs);
			if (!closingWindowEventHandlerArgs.Cancelled)
			{
				SystemCommands.CloseWindow(ParentWindow);
			}
		}
	}

	private string GetCaption(int id)
	{
		if (user32 == null)
		{
			user32 = UnsafeNativeMethods.LoadLibrary(Environment.SystemDirectory + "\\User32.dll");
		}
		StringBuilder stringBuilder = new StringBuilder(256);
		UnsafeNativeMethods.LoadString(user32, (uint)id, stringBuilder, stringBuilder.Capacity);
		return stringBuilder.ToString().Replace("&", "");
	}
}
