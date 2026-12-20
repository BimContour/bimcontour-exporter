using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls.Dialogs;

internal partial class LoginDialog : BaseMetroDialog
{
	private CancellationTokenRegistration cancellationTokenRegistration;

	public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(LoginDialog), new PropertyMetadata((object)null));

	public static readonly DependencyProperty UsernameProperty = DependencyProperty.Register("Username", typeof(string), typeof(LoginDialog), new PropertyMetadata((object)null));

	public static readonly DependencyProperty UsernameWatermarkProperty = DependencyProperty.Register("UsernameWatermark", typeof(string), typeof(LoginDialog), new PropertyMetadata((object)null));

	public static readonly DependencyProperty UsernameCharacterCasingProperty = DependencyProperty.Register("UsernameCharacterCasing", typeof(CharacterCasing), typeof(LoginDialog), new PropertyMetadata(CharacterCasing.Normal));

	public static readonly DependencyProperty PasswordProperty = DependencyProperty.Register("Password", typeof(string), typeof(LoginDialog), new PropertyMetadata((object)null));

	public static readonly DependencyProperty PasswordWatermarkProperty = DependencyProperty.Register("PasswordWatermark", typeof(string), typeof(LoginDialog), new PropertyMetadata((object)null));

	public static readonly DependencyProperty AffirmativeButtonTextProperty = DependencyProperty.Register("AffirmativeButtonText", typeof(string), typeof(LoginDialog), new PropertyMetadata("OK"));

	public static readonly DependencyProperty NegativeButtonTextProperty = DependencyProperty.Register("NegativeButtonText", typeof(string), typeof(LoginDialog), new PropertyMetadata("Cancel"));

	public static readonly DependencyProperty NegativeButtonButtonVisibilityProperty = DependencyProperty.Register("NegativeButtonButtonVisibility", typeof(Visibility), typeof(LoginDialog), new PropertyMetadata(Visibility.Collapsed));

	public static readonly DependencyProperty ShouldHideUsernameProperty = DependencyProperty.Register("ShouldHideUsername", typeof(bool), typeof(LoginDialog), new PropertyMetadata(BooleanBoxes.FalseBox));

	public static readonly DependencyProperty RememberCheckBoxVisibilityProperty = DependencyProperty.Register("RememberCheckBoxVisibility", typeof(Visibility), typeof(LoginDialog), new PropertyMetadata(Visibility.Collapsed));

	public static readonly DependencyProperty RememberCheckBoxTextProperty = DependencyProperty.Register("RememberCheckBoxText", typeof(string), typeof(LoginDialog), new PropertyMetadata("Remember"));

	public static readonly DependencyProperty RememberCheckBoxCheckedProperty = DependencyProperty.Register("RememberCheckBoxChecked", typeof(bool), typeof(LoginDialog), new PropertyMetadata(BooleanBoxes.FalseBox));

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

	public string Username
	{
		get
		{
			return (string)GetValue(UsernameProperty);
		}
		set
		{
			SetValue(UsernameProperty, value);
		}
	}

	public string UsernameWatermark
	{
		get
		{
			return (string)GetValue(UsernameWatermarkProperty);
		}
		set
		{
			SetValue(UsernameWatermarkProperty, value);
		}
	}

	public CharacterCasing UsernameCharacterCasing
	{
		get
		{
			return (CharacterCasing)GetValue(UsernameCharacterCasingProperty);
		}
		set
		{
			SetValue(UsernameCharacterCasingProperty, value);
		}
	}

	public string Password
	{
		get
		{
			return (string)GetValue(PasswordProperty);
		}
		set
		{
			SetValue(PasswordProperty, value);
		}
	}

	public string PasswordWatermark
	{
		get
		{
			return (string)GetValue(PasswordWatermarkProperty);
		}
		set
		{
			SetValue(PasswordWatermarkProperty, value);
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

	public Visibility NegativeButtonButtonVisibility
	{
		get
		{
			return (Visibility)GetValue(NegativeButtonButtonVisibilityProperty);
		}
		set
		{
			SetValue(NegativeButtonButtonVisibilityProperty, value);
		}
	}

	public bool ShouldHideUsername
	{
		get
		{
			return (bool)GetValue(ShouldHideUsernameProperty);
		}
		set
		{
			SetValue(ShouldHideUsernameProperty, BooleanBoxes.Box(value));
		}
	}

	public Visibility RememberCheckBoxVisibility
	{
		get
		{
			return (Visibility)GetValue(RememberCheckBoxVisibilityProperty);
		}
		set
		{
			SetValue(RememberCheckBoxVisibilityProperty, value);
		}
	}

	public string RememberCheckBoxText
	{
		get
		{
			return (string)GetValue(RememberCheckBoxTextProperty);
		}
		set
		{
			SetValue(RememberCheckBoxTextProperty, value);
		}
	}

	public bool RememberCheckBoxChecked
	{
		get
		{
			return (bool)GetValue(RememberCheckBoxCheckedProperty);
		}
		set
		{
			SetValue(RememberCheckBoxCheckedProperty, BooleanBoxes.Box(value));
		}
	}

	internal LoginDialog()
		: this(null)
	{
	}

	internal LoginDialog(MetroWindow parentWindow)
		: this(parentWindow, null)
	{
	}

	internal LoginDialog(MetroWindow parentWindow, LoginDialogSettings settings)
		: base(parentWindow, settings)
	{
		InitializeComponent();
		Username = settings.InitialUsername;
		Password = settings.InitialPassword;
		UsernameCharacterCasing = settings.UsernameCharacterCasing;
		UsernameWatermark = settings.UsernameWatermark;
		PasswordWatermark = settings.PasswordWatermark;
		NegativeButtonButtonVisibility = settings.NegativeButtonVisibility;
		ShouldHideUsername = settings.ShouldHideUsername;
		RememberCheckBoxVisibility = settings.RememberCheckBoxVisibility;
		RememberCheckBoxText = settings.RememberCheckBoxText;
		RememberCheckBoxChecked = settings.RememberCheckBoxChecked;
	}

	internal Task<LoginDialogData> WaitForButtonPressAsync()
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			Focus();
			if (string.IsNullOrEmpty(PART_TextBox.Text) && !ShouldHideUsername)
			{
				PART_TextBox.Focus();
			}
			else
			{
				PART_TextBox2.Focus();
			}
		}));
		TaskCompletionSource<LoginDialogData> tcs = new TaskCompletionSource<LoginDialogData>();
		RoutedEventHandler negativeHandler = null;
		KeyEventHandler negativeKeyHandler = null;
		RoutedEventHandler affirmativeHandler = null;
		KeyEventHandler affirmativeKeyHandler = null;
		KeyEventHandler escapeKeyHandler = null;
		Action cleanUpHandlers = () =>
		{
			PART_TextBox.KeyDown -= affirmativeKeyHandler;
			PART_TextBox2.KeyDown -= affirmativeKeyHandler;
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
				tcs.TrySetResult(new LoginDialogData
				{
					Username = Username,
					SecurePassword = PART_TextBox2.SecurePassword,
					ShouldRemember = RememberCheckBoxChecked
				});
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
			tcs.TrySetResult(new LoginDialogData
			{
				Username = Username,
				SecurePassword = PART_TextBox2.SecurePassword,
				ShouldRemember = RememberCheckBoxChecked
			});
			e.Handled = true;
		};
		PART_NegativeButton.KeyDown += negativeKeyHandler;
		PART_AffirmativeButton.KeyDown += affirmativeKeyHandler;
		PART_TextBox.KeyDown += affirmativeKeyHandler;
		PART_TextBox2.KeyDown += affirmativeKeyHandler;
		KeyDown += escapeKeyHandler;
		PART_NegativeButton.Click += negativeHandler;
		PART_AffirmativeButton.Click += affirmativeHandler;
		return tcs.Task;
	}

	protected override void OnLoaded()
	{
		if (DialogSettings is LoginDialogSettings { EnablePasswordPreview: not false } && FindResource("MahApps.Styles.PasswordBox.Win8") is Style style)
		{
			PART_TextBox2.Style = style;
			PART_TextBox2.ApplyTemplate();
		}
		AffirmativeButtonText = DialogSettings.AffirmativeButtonText;
		NegativeButtonText = DialogSettings.NegativeButtonText;
		MetroDialogColorScheme colorScheme = DialogSettings.ColorScheme;
		if (colorScheme == MetroDialogColorScheme.Accented)
		{
			PART_NegativeButton.SetResourceReference(FrameworkElement.StyleProperty, "MahApps.Styles.Button.Dialogs.AccentHighlight");
			PART_TextBox.SetResourceReference(Control.ForegroundProperty, "MahApps.Brushes.ThemeForeground");
			PART_TextBox2.SetResourceReference(Control.ForegroundProperty, "MahApps.Brushes.ThemeForeground");
		}
	}

}
