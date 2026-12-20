using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using ControlzEx;

namespace MahApps.Metro.Controls.Dialogs;

internal partial class MessageDialog : BaseMetroDialog
{
	private const string ACCENT_BUTTON_STYLE = "MahApps.Styles.Button.Dialogs.Accent";

	private const string ACCENT_HIGHLIGHT_BUTTON_STYLE = "MahApps.Styles.Button.Dialogs.AccentHighlight";

	private CancellationTokenRegistration cancellationTokenRegistration;

	public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(MessageDialog), new PropertyMetadata((object)null));

	public static readonly DependencyProperty AffirmativeButtonTextProperty = DependencyProperty.Register("AffirmativeButtonText", typeof(string), typeof(MessageDialog), new PropertyMetadata("OK"));

	public static readonly DependencyProperty NegativeButtonTextProperty = DependencyProperty.Register("NegativeButtonText", typeof(string), typeof(MessageDialog), new PropertyMetadata("Cancel"));

	public static readonly DependencyProperty FirstAuxiliaryButtonTextProperty = DependencyProperty.Register("FirstAuxiliaryButtonText", typeof(string), typeof(MessageDialog), new PropertyMetadata("Cancel"));

	public static readonly DependencyProperty SecondAuxiliaryButtonTextProperty = DependencyProperty.Register("SecondAuxiliaryButtonText", typeof(string), typeof(MessageDialog), new PropertyMetadata("Cancel"));

	public static readonly DependencyProperty ButtonStyleProperty = DependencyProperty.Register("ButtonStyle", typeof(MessageDialogStyle), typeof(MessageDialog), new PropertyMetadata(MessageDialogStyle.Affirmative, ButtonStylePropertyChangedCallback));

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

	public string FirstAuxiliaryButtonText
	{
		get
		{
			return (string)GetValue(FirstAuxiliaryButtonTextProperty);
		}
		set
		{
			SetValue(FirstAuxiliaryButtonTextProperty, value);
		}
	}

	public string SecondAuxiliaryButtonText
	{
		get
		{
			return (string)GetValue(SecondAuxiliaryButtonTextProperty);
		}
		set
		{
			SetValue(SecondAuxiliaryButtonTextProperty, value);
		}
	}

	public MessageDialogStyle ButtonStyle
	{
		get
		{
			return (MessageDialogStyle)GetValue(ButtonStyleProperty);
		}
		set
		{
			SetValue(ButtonStyleProperty, value);
		}
	}

	private static void ButtonStylePropertyChangedCallback(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		if (o is MessageDialog buttonState)
		{
			SetButtonState(buttonState);
		}
	}

	internal MessageDialog()
		: this(null)
	{
	}

	internal MessageDialog(MetroWindow parentWindow)
		: this(parentWindow, null)
	{
	}

	internal MessageDialog(MetroWindow parentWindow, MetroDialogSettings settings)
		: base(parentWindow, settings)
	{
		InitializeComponent();
		PART_MessageScrollViewer.Height = DialogSettings.MaximumBodyHeight;
	}

	internal Task<MessageDialogResult> WaitForButtonPressAsync()
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			Focus();
			MessageDialogResult messageDialogResult = DialogSettings.DefaultButtonFocus;
			if (!IsApplicable(messageDialogResult))
			{
				messageDialogResult = ((ButtonStyle == MessageDialogStyle.Affirmative) ? MessageDialogResult.Affirmative : MessageDialogResult.Negative);
			}
			switch (messageDialogResult)
			{
			case MessageDialogResult.Affirmative:
				PART_AffirmativeButton.SetResourceReference(FrameworkElement.StyleProperty, "MahApps.Styles.Button.Dialogs.Accent");
				KeyboardNavigationEx.Focus(PART_AffirmativeButton);
				break;
			case MessageDialogResult.Negative:
				PART_NegativeButton.SetResourceReference(FrameworkElement.StyleProperty, "MahApps.Styles.Button.Dialogs.Accent");
				KeyboardNavigationEx.Focus(PART_NegativeButton);
				break;
			case MessageDialogResult.FirstAuxiliary:
				PART_FirstAuxiliaryButton.SetResourceReference(FrameworkElement.StyleProperty, "MahApps.Styles.Button.Dialogs.Accent");
				KeyboardNavigationEx.Focus(PART_FirstAuxiliaryButton);
				break;
			case MessageDialogResult.SecondAuxiliary:
				PART_SecondAuxiliaryButton.SetResourceReference(FrameworkElement.StyleProperty, "MahApps.Styles.Button.Dialogs.Accent");
				KeyboardNavigationEx.Focus(PART_SecondAuxiliaryButton);
				break;
			}
		}));
		TaskCompletionSource<MessageDialogResult> tcs = new TaskCompletionSource<MessageDialogResult>();
		RoutedEventHandler negativeHandler = null;
		KeyEventHandler negativeKeyHandler = null;
		RoutedEventHandler affirmativeHandler = null;
		KeyEventHandler affirmativeKeyHandler = null;
		RoutedEventHandler firstAuxHandler = null;
		KeyEventHandler firstAuxKeyHandler = null;
		RoutedEventHandler secondAuxHandler = null;
		KeyEventHandler secondAuxKeyHandler = null;
		KeyEventHandler escapeKeyHandler = null;
		Action cleanUpHandlers = () =>
		{
			PART_NegativeButton.Click -= negativeHandler;
			PART_AffirmativeButton.Click -= affirmativeHandler;
			PART_FirstAuxiliaryButton.Click -= firstAuxHandler;
			PART_SecondAuxiliaryButton.Click -= secondAuxHandler;
			PART_NegativeButton.KeyDown -= negativeKeyHandler;
			PART_AffirmativeButton.KeyDown -= affirmativeKeyHandler;
			PART_FirstAuxiliaryButton.KeyDown -= firstAuxKeyHandler;
			PART_SecondAuxiliaryButton.KeyDown -= secondAuxKeyHandler;
			KeyDown -= escapeKeyHandler;
			cancellationTokenRegistration.Dispose();
		};
		cancellationTokenRegistration = DialogSettings.CancellationToken.Register(() =>
		{
			this.BeginInvoke(() =>
			{
				cleanUpHandlers();
				tcs.TrySetResult((ButtonStyle == MessageDialogStyle.Affirmative) ? MessageDialogResult.Affirmative : MessageDialogResult.Negative);
			});
		});
		negativeKeyHandler = (object sender, KeyEventArgs e) =>
		{
			if (e.Key == Key.Return)
			{
				cleanUpHandlers();
				tcs.TrySetResult(MessageDialogResult.Negative);
			}
		};
		affirmativeKeyHandler = (object sender, KeyEventArgs e) =>
		{
			if (e.Key == Key.Return)
			{
				cleanUpHandlers();
				tcs.TrySetResult(MessageDialogResult.Affirmative);
			}
		};
		firstAuxKeyHandler = (object sender, KeyEventArgs e) =>
		{
			if (e.Key == Key.Return)
			{
				cleanUpHandlers();
				tcs.TrySetResult(MessageDialogResult.FirstAuxiliary);
			}
		};
		secondAuxKeyHandler = (object sender, KeyEventArgs e) =>
		{
			if (e.Key == Key.Return)
			{
				cleanUpHandlers();
				tcs.TrySetResult(MessageDialogResult.SecondAuxiliary);
			}
		};
		negativeHandler = (object sender, RoutedEventArgs e) =>
		{
			cleanUpHandlers();
			tcs.TrySetResult(MessageDialogResult.Negative);
			e.Handled = true;
		};
		affirmativeHandler = (object sender, RoutedEventArgs e) =>
		{
			cleanUpHandlers();
			tcs.TrySetResult(MessageDialogResult.Affirmative);
			e.Handled = true;
		};
		firstAuxHandler = (object sender, RoutedEventArgs e) =>
		{
			cleanUpHandlers();
			tcs.TrySetResult(MessageDialogResult.FirstAuxiliary);
			e.Handled = true;
		};
		secondAuxHandler = (object sender, RoutedEventArgs e) =>
		{
			cleanUpHandlers();
			tcs.TrySetResult(MessageDialogResult.SecondAuxiliary);
			e.Handled = true;
		};
		escapeKeyHandler = (object sender, KeyEventArgs e) =>
		{
			if (e.Key == Key.Escape || (e.Key == Key.System && e.SystemKey == Key.F4))
			{
				cleanUpHandlers();
				tcs.TrySetResult((MessageDialogResult)(((int?)DialogSettings.DialogResultOnCancel) ?? ((ButtonStyle == MessageDialogStyle.Affirmative) ? 1 : 0)));
			}
			else if (e.Key == Key.Return)
			{
				cleanUpHandlers();
				tcs.TrySetResult(MessageDialogResult.Affirmative);
			}
		};
		PART_NegativeButton.KeyDown += negativeKeyHandler;
		PART_AffirmativeButton.KeyDown += affirmativeKeyHandler;
		PART_FirstAuxiliaryButton.KeyDown += firstAuxKeyHandler;
		PART_SecondAuxiliaryButton.KeyDown += secondAuxKeyHandler;
		PART_NegativeButton.Click += negativeHandler;
		PART_AffirmativeButton.Click += affirmativeHandler;
		PART_FirstAuxiliaryButton.Click += firstAuxHandler;
		PART_SecondAuxiliaryButton.Click += secondAuxHandler;
		KeyDown += escapeKeyHandler;
		return tcs.Task;
	}

	private static void SetButtonState(MessageDialog md)
	{
		if (md.PART_AffirmativeButton == null)
		{
			return;
		}
		switch (md.ButtonStyle)
		{
		case MessageDialogStyle.Affirmative:
			md.PART_AffirmativeButton.Visibility = Visibility.Visible;
			md.PART_NegativeButton.Visibility = Visibility.Collapsed;
			md.PART_FirstAuxiliaryButton.Visibility = Visibility.Collapsed;
			md.PART_SecondAuxiliaryButton.Visibility = Visibility.Collapsed;
			break;
		case MessageDialogStyle.AffirmativeAndNegative:
		case MessageDialogStyle.AffirmativeAndNegativeAndSingleAuxiliary:
		case MessageDialogStyle.AffirmativeAndNegativeAndDoubleAuxiliary:
			md.PART_AffirmativeButton.Visibility = Visibility.Visible;
			md.PART_NegativeButton.Visibility = Visibility.Visible;
			if (md.ButtonStyle == MessageDialogStyle.AffirmativeAndNegativeAndSingleAuxiliary || md.ButtonStyle == MessageDialogStyle.AffirmativeAndNegativeAndDoubleAuxiliary)
			{
				md.PART_FirstAuxiliaryButton.Visibility = Visibility.Visible;
			}
			if (md.ButtonStyle == MessageDialogStyle.AffirmativeAndNegativeAndDoubleAuxiliary)
			{
				md.PART_SecondAuxiliaryButton.Visibility = Visibility.Visible;
			}
			break;
		}
		md.AffirmativeButtonText = md.DialogSettings.AffirmativeButtonText;
		md.NegativeButtonText = md.DialogSettings.NegativeButtonText;
		md.FirstAuxiliaryButtonText = md.DialogSettings.FirstAuxiliaryButtonText;
		md.SecondAuxiliaryButtonText = md.DialogSettings.SecondAuxiliaryButtonText;
		MetroDialogColorScheme colorScheme = md.DialogSettings.ColorScheme;
		if (colorScheme == MetroDialogColorScheme.Accented)
		{
			md.PART_AffirmativeButton.SetResourceReference(FrameworkElement.StyleProperty, "MahApps.Styles.Button.Dialogs.AccentHighlight");
			md.PART_NegativeButton.SetResourceReference(FrameworkElement.StyleProperty, "MahApps.Styles.Button.Dialogs.AccentHighlight");
			md.PART_FirstAuxiliaryButton.SetResourceReference(FrameworkElement.StyleProperty, "MahApps.Styles.Button.Dialogs.AccentHighlight");
			md.PART_SecondAuxiliaryButton.SetResourceReference(FrameworkElement.StyleProperty, "MahApps.Styles.Button.Dialogs.AccentHighlight");
		}
	}

	protected override void OnLoaded()
	{
		SetButtonState(this);
	}

	private void OnKeyCopyExecuted(object sender, ExecutedRoutedEventArgs e)
	{
		Clipboard.SetDataObject(Message);
	}

	private bool IsApplicable(MessageDialogResult value)
	{
		return value switch
		{
			MessageDialogResult.Affirmative => PART_AffirmativeButton.IsVisible, 
			MessageDialogResult.Negative => PART_NegativeButton.IsVisible, 
			MessageDialogResult.FirstAuxiliary => PART_FirstAuxiliaryButton.IsVisible, 
			MessageDialogResult.SecondAuxiliary => PART_SecondAuxiliaryButton.IsVisible, 
			_ => false, 
		};
	}
}
