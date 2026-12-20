using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace MahApps.Metro.Controls.Dialogs;

internal partial class InputDialog : BaseMetroDialog
{
	private CancellationTokenRegistration cancellationTokenRegistration;

	public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(InputDialog), new PropertyMetadata((object)null));

	public static readonly DependencyProperty InputProperty = DependencyProperty.Register("Input", typeof(string), typeof(InputDialog), new PropertyMetadata((object)null));

	public static readonly DependencyProperty AffirmativeButtonTextProperty = DependencyProperty.Register("AffirmativeButtonText", typeof(string), typeof(InputDialog), new PropertyMetadata("OK"));

	public static readonly DependencyProperty NegativeButtonTextProperty = DependencyProperty.Register("NegativeButtonText", typeof(string), typeof(InputDialog), new PropertyMetadata("Cancel"));

	public string Message
	{
		get
		{
			return (string)GetValue(MessageProperty);
		}
		set
		{
			SetValue(MessageProperty, value);
		}
	}

	public string Input
	{
		get
		{
			return (string)GetValue(InputProperty);
		}
		set
		{
			SetValue(InputProperty, value);
		}
	}

	public string AffirmativeButtonText
	{
		get
		{
			return (string)GetValue(AffirmativeButtonTextProperty);
		}
		set
		{
			SetValue(AffirmativeButtonTextProperty, value);
		}
	}

	public string NegativeButtonText
	{
		get
		{
			return (string)GetValue(NegativeButtonTextProperty);
		}
		set
		{
			SetValue(NegativeButtonTextProperty, value);
		}
	}

	internal InputDialog()
		: this(null)
	{
	}

	internal InputDialog(MetroWindow parentWindow)
		: this(parentWindow, null)
	{
	}

	internal InputDialog(MetroWindow parentWindow, MetroDialogSettings settings)
		: base(parentWindow, settings)
	{
		InitializeComponent();
	}

	internal Task<string> WaitForButtonPressAsync()
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			Focus();
			PART_TextBox.Focus();
		}));
		TaskCompletionSource<string> tcs = new TaskCompletionSource<string>();
		RoutedEventHandler negativeHandler = null;
		KeyEventHandler negativeKeyHandler = null;
		RoutedEventHandler affirmativeHandler = null;
		KeyEventHandler affirmativeKeyHandler = null;
		KeyEventHandler escapeKeyHandler = null;
		Action cleanUpHandlers = () =>
		{
			PART_TextBox.KeyDown -= affirmativeKeyHandler;
			KeyDown -= escapeKeyHandler;
			PART_NegativeButton.Click -= negativeHandler;
			PART_AffirmativeButton.Click -= affirmativeHandler;
			PART_NegativeButton.KeyDown -= negativeKeyHandler;
			PART_AffirmativeButton.KeyDown -= affirmativeKeyHandler;
			cancellationTokenRegistration.Dispose();
		};
		cancellationTokenRegistration = DialogSettings.CancellationToken.Register(() =>
		{
			this.BeginInvoke(() =>
			{
				cleanUpHandlers();
				tcs.TrySetResult(null);
			});
		});
		escapeKeyHandler = (object sender, KeyEventArgs e) =>
		{
			if (e.Key == Key.Escape || (e.Key == Key.System && e.SystemKey == Key.F4))
			{
				cleanUpHandlers();
				tcs.TrySetResult(null);
			}
		};
		negativeKeyHandler = (object sender, KeyEventArgs e) =>
		{
			if (e.Key == Key.Return)
			{
				cleanUpHandlers();
				tcs.TrySetResult(null);
			}
		};
		affirmativeKeyHandler = (object sender, KeyEventArgs e) =>
		{
			if (e.Key == Key.Return)
			{
				cleanUpHandlers();
				tcs.TrySetResult(Input);
			}
		};
		negativeHandler = (object sender, RoutedEventArgs e) =>
		{
			cleanUpHandlers();
			tcs.TrySetResult(null);
			e.Handled = true;
		};
		affirmativeHandler = (object sender, RoutedEventArgs e) =>
		{
			cleanUpHandlers();
			tcs.TrySetResult(Input);
			e.Handled = true;
		};
		PART_NegativeButton.KeyDown += negativeKeyHandler;
		PART_AffirmativeButton.KeyDown += affirmativeKeyHandler;
		PART_TextBox.KeyDown += affirmativeKeyHandler;
		KeyDown += escapeKeyHandler;
		PART_NegativeButton.Click += negativeHandler;
		PART_AffirmativeButton.Click += affirmativeHandler;
		return tcs.Task;
	}

	protected override void OnLoaded()
	{
		AffirmativeButtonText = DialogSettings.AffirmativeButtonText;
		NegativeButtonText = DialogSettings.NegativeButtonText;
		MetroDialogColorScheme colorScheme = DialogSettings.ColorScheme;
		if (colorScheme == MetroDialogColorScheme.Accented)
		{
			PART_NegativeButton.SetResourceReference(FrameworkElement.StyleProperty, "MahApps.Styles.Button.Dialogs.AccentHighlight");
			PART_TextBox.SetResourceReference(Control.ForegroundProperty, "MahApps.Brushes.ThemeForeground");
			PART_TextBox.SetResourceReference(ControlsHelper.FocusBorderBrushProperty, "MahApps.Brushes.TextBox.Border.Focus");
		}
	}

}
