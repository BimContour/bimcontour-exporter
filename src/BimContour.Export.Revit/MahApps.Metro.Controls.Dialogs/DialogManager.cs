using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ControlzEx.Theming;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls.Dialogs;

internal static class DialogManager
{
	public static event EventHandler<DialogStateChangedEventArgs> DialogOpened;

	public static event EventHandler<DialogStateChangedEventArgs> DialogClosed;

	public static Task<LoginDialogData> ShowLoginAsync(this MetroWindow window, string title, string message, LoginDialogSettings settings = null)
	{
		window.Dispatcher.VerifyAccess();
		settings = settings ?? new LoginDialogSettings();
		return HandleOverlayOnShow(settings, window).ContinueWith((Task z) => window.Dispatcher.Invoke(() =>
		{
			LoginDialog dialog = new LoginDialog(window, settings)
			{
				Title = title,
				Message = message
			};
			SetDialogFontSizes(settings, dialog);
			SizeChangedEventHandler sizeHandler = SetupAndOpenDialog(window, dialog);
			dialog.SizeChangedHandler = sizeHandler;
			return dialog.WaitForLoadAsync().ContinueWith((Task x) =>
			{
				if (DialogOpened != null)
				{
					window.Dispatcher.BeginInvoke((Action)(() =>
					{
						DialogOpened(window, new DialogStateChangedEventArgs());
					}));
				}
				return dialog.WaitForButtonPressAsync().ContinueWith((Task<LoginDialogData> y) =>
				{
					dialog.OnClose();
					if (DialogClosed != null)
					{
						window.Dispatcher.BeginInvoke((Action)(() =>
						{
							DialogClosed(window, new DialogStateChangedEventArgs());
						}));
					}
					Task task = window.Dispatcher.Invoke(() => dialog.WaitForCloseAsync());
					return task.ContinueWith((Task a) => window.Dispatcher.Invoke(() =>
					{
						window.SizeChanged -= sizeHandler;
						window.RemoveDialog(dialog);
						return HandleOverlayOnHide(settings, window);
					}).ContinueWith((Task task2) => y).Unwrap());
				}).Unwrap();
			}).Unwrap()
				.Unwrap();
		})).Unwrap();
	}

	public static Task<string> ShowInputAsync(this MetroWindow window, string title, string message, MetroDialogSettings settings = null)
	{
		window.Dispatcher.VerifyAccess();
		settings = settings ?? window.MetroDialogOptions;
		return HandleOverlayOnShow(settings, window).ContinueWith((Task z) => window.Dispatcher.Invoke(() =>
		{
			InputDialog dialog = new InputDialog(window, settings)
			{
				Title = title,
				Message = message,
				Input = settings.DefaultText
			};
			SetDialogFontSizes(settings, dialog);
			SizeChangedEventHandler sizeHandler = SetupAndOpenDialog(window, dialog);
			dialog.SizeChangedHandler = sizeHandler;
			return dialog.WaitForLoadAsync().ContinueWith((Task x) =>
			{
				if (DialogOpened != null)
				{
					window.Dispatcher.BeginInvoke((Action)(() =>
					{
						DialogOpened(window, new DialogStateChangedEventArgs());
					}));
				}
				return dialog.WaitForButtonPressAsync().ContinueWith((Task<string> y) =>
				{
					dialog.OnClose();
					if (DialogClosed != null)
					{
						window.Dispatcher.BeginInvoke((Action)(() =>
						{
							DialogClosed(window, new DialogStateChangedEventArgs());
						}));
					}
					Task task = window.Dispatcher.Invoke(() => dialog.WaitForCloseAsync());
					return task.ContinueWith((Task a) => window.Dispatcher.Invoke(() =>
					{
						window.SizeChanged -= sizeHandler;
						window.RemoveDialog(dialog);
						return HandleOverlayOnHide(settings, window);
					}).ContinueWith((Task task2) => y).Unwrap());
				}).Unwrap();
			}).Unwrap()
				.Unwrap();
		})).Unwrap();
	}

	public static Task<MessageDialogResult> ShowMessageAsync(this MetroWindow window, string title, string message, MessageDialogStyle style = MessageDialogStyle.Affirmative, MetroDialogSettings settings = null)
	{
		window.Dispatcher.VerifyAccess();
		settings = settings ?? window.MetroDialogOptions;
		return HandleOverlayOnShow(settings, window).ContinueWith((Task z) => window.Dispatcher.Invoke(() =>
		{
			MessageDialog dialog = new MessageDialog(window, settings)
			{
				Message = message,
				Title = title,
				ButtonStyle = style
			};
			SetDialogFontSizes(settings, dialog);
			SizeChangedEventHandler sizeHandler = SetupAndOpenDialog(window, dialog);
			dialog.SizeChangedHandler = sizeHandler;
			return dialog.WaitForLoadAsync().ContinueWith((Task x) =>
			{
				if (DialogOpened != null)
				{
					window.Dispatcher.BeginInvoke((Action)(() =>
					{
						DialogOpened(window, new DialogStateChangedEventArgs());
					}));
				}
				return dialog.WaitForButtonPressAsync().ContinueWith((Task<MessageDialogResult> y) =>
				{
					dialog.OnClose();
					if (DialogClosed != null)
					{
						window.Dispatcher.BeginInvoke((Action)(() =>
						{
							DialogClosed(window, new DialogStateChangedEventArgs());
						}));
					}
					Task task = window.Dispatcher.Invoke(() => dialog.WaitForCloseAsync());
					return task.ContinueWith((Task a) => window.Dispatcher.Invoke(() =>
					{
						window.SizeChanged -= sizeHandler;
						window.RemoveDialog(dialog);
						return HandleOverlayOnHide(settings, window);
					}).ContinueWith((Task task2) => y).Unwrap());
				}).Unwrap();
			}).Unwrap()
				.Unwrap();
		})).Unwrap();
	}

	public static Task<ProgressDialogController> ShowProgressAsync(this MetroWindow window, string title, string message, bool isCancelable = false, MetroDialogSettings settings = null)
	{
		window.Dispatcher.VerifyAccess();
		settings = settings ?? window.MetroDialogOptions;
		return HandleOverlayOnShow(settings, window).ContinueWith((Task z) => window.Dispatcher.Invoke(() =>
		{
			ProgressDialog dialog = new ProgressDialog(window, settings)
			{
				Title = title,
				Message = message,
				IsCancelable = isCancelable
			};
			SetDialogFontSizes(settings, dialog);
			SizeChangedEventHandler sizeHandler = SetupAndOpenDialog(window, dialog);
			dialog.SizeChangedHandler = sizeHandler;
			return dialog.WaitForLoadAsync().ContinueWith((Task x) =>
			{
				if (DialogOpened != null)
				{
					window.Dispatcher.BeginInvoke((Action)(() =>
					{
						DialogOpened(window, new DialogStateChangedEventArgs());
					}));
				}
				return new ProgressDialogController(dialog, () =>
				{
					dialog.OnClose();
					if (DialogClosed != null)
					{
						window.Dispatcher.BeginInvoke((Action)(() =>
						{
							DialogClosed(window, new DialogStateChangedEventArgs());
						}));
					}
					Task task = window.Dispatcher.Invoke(() => dialog.WaitForCloseAsync());
					return task.ContinueWith((Task a) => window.Dispatcher.Invoke(() =>
					{
						window.SizeChanged -= sizeHandler;
						window.RemoveDialog(dialog);
						return HandleOverlayOnHide(settings, window);
					})).Unwrap();
				});
			});
		})).Unwrap();
	}

	private static Task HandleOverlayOnHide(MetroDialogSettings settings, MetroWindow window)
	{
		Task task = null;
		if (!window.metroActiveDialogContainer.Children.OfType<BaseMetroDialog>().Any())
		{
			task = ((settings == null || settings.AnimateHide) ? window.HideOverlayAsync() : Task.Factory.StartNew(() =>
			{
				window.Dispatcher.Invoke(window.HideOverlay);
			}));
		}
		else
		{
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			taskCompletionSource.SetResult(null);
			task = taskCompletionSource.Task;
		}
		task.ContinueWith((Task task2) =>
		{
			window.Invoke(() =>
			{
				if (window.metroActiveDialogContainer.Children.Count == 0)
				{
					window.SetValue(MetroWindow.IsCloseButtonEnabledWithDialogPropertyKey, BooleanBoxes.TrueBox);
					window.RestoreFocus();
				}
				else
				{
					MetroDialogSettings metroDialogSettings = window.metroActiveDialogContainer.Children.OfType<BaseMetroDialog>().LastOrDefault()?.DialogSettings;
					bool value = window.ShowDialogsOverTitleBar || metroDialogSettings == null || metroDialogSettings.OwnerCanCloseWithDialog;
					window.SetValue(MetroWindow.IsCloseButtonEnabledWithDialogPropertyKey, BooleanBoxes.Box(value));
				}
			});
		});
		return task;
	}

	private static Task HandleOverlayOnShow(MetroDialogSettings settings, MetroWindow window)
	{
		return Task.Factory.StartNew(() =>
		{
			window.Invoke(() =>
			{
				bool value = window.ShowDialogsOverTitleBar || settings == null || settings.OwnerCanCloseWithDialog;
				window.SetValue(MetroWindow.IsCloseButtonEnabledWithDialogPropertyKey, BooleanBoxes.Box(value));
			});
		}).ContinueWith((Task task) => window.Invoke(() =>
		{
			if (!window.metroActiveDialogContainer.Children.OfType<BaseMetroDialog>().Any())
			{
				if (settings != null && !settings.AnimateShow)
				{
					return Task.Factory.StartNew(() =>
					{
						window.Dispatcher.Invoke(window.ShowOverlay);
					});
				}
				return window.ShowOverlayAsync();
			}
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			taskCompletionSource.SetResult(null);
			return taskCompletionSource.Task;
		})).Unwrap();
	}

	public static Task ShowMetroDialogAsync(this MetroWindow window, BaseMetroDialog dialog, MetroDialogSettings settings = null)
	{
		if (window == null)
		{
			throw new ArgumentNullException("window");
		}
		window.Dispatcher.VerifyAccess();
		if (dialog == null)
		{
			throw new ArgumentNullException("dialog");
		}
		if (window.metroActiveDialogContainer.Children.Contains(dialog) || window.metroInactiveDialogContainer.Children.Contains(dialog))
		{
			throw new InvalidOperationException("The provided dialog is already visible in the specified window.");
		}
		settings = settings ?? dialog.DialogSettings ?? window.MetroDialogOptions;
		return HandleOverlayOnShow(settings, window).ContinueWith((Task z) => window.Dispatcher.Invoke(() =>
		{
			SetDialogFontSizes(settings, dialog);
			SizeChangedEventHandler sizeChangedHandler = SetupAndOpenDialog(window, dialog);
			dialog.SizeChangedHandler = sizeChangedHandler;
			return dialog.WaitForLoadAsync().ContinueWith((Task x) =>
			{
				dialog.OnShown();
				if (DialogOpened != null)
				{
					window.Dispatcher.BeginInvoke((Action)(() =>
					{
						DialogOpened(window, new DialogStateChangedEventArgs());
					}));
				}
			});
		})).Unwrap();
	}

	public static Task<TDialog> ShowMetroDialogAsync<TDialog>(this MetroWindow window, MetroDialogSettings settings = null) where TDialog : BaseMetroDialog
	{
		if (window == null)
		{
			throw new ArgumentNullException("window");
		}
		window.Dispatcher.VerifyAccess();
		TDialog dialog = (TDialog)Activator.CreateInstance(typeof(TDialog), window, settings);
		return HandleOverlayOnShow(dialog.DialogSettings, window).ContinueWith((Task z) => window.Dispatcher.Invoke(() =>
		{
			SetDialogFontSizes(dialog.DialogSettings, dialog);
			SizeChangedEventHandler sizeChangedHandler = SetupAndOpenDialog(window, dialog);
			dialog.SizeChangedHandler = sizeChangedHandler;
			return dialog.WaitForLoadAsync().ContinueWith((Task x) =>
			{
				dialog.OnShown();
				if (DialogOpened != null)
				{
					window.Dispatcher.BeginInvoke((Action)(() =>
					{
						DialogOpened(window, new DialogStateChangedEventArgs());
					}));
				}
			}).ContinueWith((Task x) => dialog);
		})).Unwrap();
	}

	public static Task HideMetroDialogAsync(this MetroWindow window, BaseMetroDialog dialog, MetroDialogSettings settings = null)
	{
		window.Dispatcher.VerifyAccess();
		if (!window.metroActiveDialogContainer.Children.Contains(dialog) && !window.metroInactiveDialogContainer.Children.Contains(dialog))
		{
			throw new InvalidOperationException("The provided dialog is not visible in the specified window.");
		}
		window.SizeChanged -= dialog.SizeChangedHandler;
		dialog.OnClose();
		Task task = window.Dispatcher.Invoke((Func<Task>)dialog.WaitForCloseAsync);
		return task.ContinueWith((Task a) =>
		{
			if (DialogClosed != null)
			{
				window.Dispatcher.BeginInvoke((Action)(() =>
				{
					DialogClosed(window, new DialogStateChangedEventArgs());
				}));
			}
			return window.Dispatcher.Invoke(() =>
			{
				window.RemoveDialog(dialog);
				settings = settings ?? dialog.DialogSettings ?? window.MetroDialogOptions;
				return HandleOverlayOnHide(settings, window);
			});
		}).Unwrap();
	}

	public static Task<TDialog> GetCurrentDialogAsync<TDialog>(this MetroWindow window) where TDialog : BaseMetroDialog
	{
		window.Dispatcher.VerifyAccess();
		TaskCompletionSource<TDialog> t = new TaskCompletionSource<TDialog>();
		window.Dispatcher.Invoke(() =>
		{
			Grid metroActiveDialogContainer = window.metroActiveDialogContainer;
			TDialog result = ((metroActiveDialogContainer != null) ? metroActiveDialogContainer.Children.OfType<TDialog>().LastOrDefault() : null);
			t.TrySetResult(result);
		});
		return t.Task;
	}

	private static SizeChangedEventHandler SetupAndOpenDialog(MetroWindow window, BaseMetroDialog dialog)
	{
		dialog.SetValue(Panel.ZIndexProperty, (int)window.overlayBox.GetValue(Panel.ZIndexProperty) + 1);
		bool fixedMinHeight = dialog.MinHeight > 0.0;
		bool fixedMaxHeight = dialog.MaxHeight != double.PositiveInfinity && dialog.MaxHeight > 0.0;
		CalculateMinAndMaxHeight();
		window.SizeChanged += OnWindowSizeChanged;
		window.AddDialog(dialog);
		dialog.OnShown();
		return OnWindowSizeChanged;
		void CalculateMinAndMaxHeight()
		{
			if (!fixedMinHeight)
			{
				dialog.SetCurrentValue(FrameworkElement.MinHeightProperty, window.ActualHeight / 4.0);
			}
			if (!fixedMaxHeight)
			{
				dialog.SetCurrentValue(FrameworkElement.MaxHeightProperty, window.ActualHeight);
			}
			else
			{
				dialog.SetCurrentValue(FrameworkElement.MinHeightProperty, Math.Min(dialog.MinHeight, dialog.MaxHeight));
			}
		}
		void OnWindowSizeChanged(object sender, SizeChangedEventArgs args)
		{
			CalculateMinAndMaxHeight();
		}
	}

	private static void AddDialog(this MetroWindow window, BaseMetroDialog dialog)
	{
		window.StoreFocus();
		BaseMetroDialog baseMetroDialog = window.metroActiveDialogContainer.Children.OfType<BaseMetroDialog>().SingleOrDefault();
		if (baseMetroDialog != null)
		{
			window.metroActiveDialogContainer.Children.Remove(baseMetroDialog);
			window.metroInactiveDialogContainer.Children.Add(baseMetroDialog);
		}
		window.metroActiveDialogContainer.Children.Add(dialog);
		window.SetValue(MetroWindow.IsAnyDialogOpenPropertyKey, BooleanBoxes.TrueBox);
	}

	private static void RemoveDialog(this MetroWindow window, BaseMetroDialog dialog)
	{
		if (window.metroActiveDialogContainer.Children.Contains(dialog))
		{
			window.metroActiveDialogContainer.Children.Remove(dialog);
			BaseMetroDialog baseMetroDialog = window.metroInactiveDialogContainer.Children.OfType<BaseMetroDialog>().LastOrDefault();
			if (baseMetroDialog != null)
			{
				window.metroInactiveDialogContainer.Children.Remove(baseMetroDialog);
				window.metroActiveDialogContainer.Children.Add(baseMetroDialog);
			}
		}
		else
		{
			window.metroInactiveDialogContainer.Children.Remove(dialog);
		}
		window.SetValue(MetroWindow.IsAnyDialogOpenPropertyKey, BooleanBoxes.Box(window.metroActiveDialogContainer.Children.Count > 0));
	}

	public static TDialog ShowDialogExternally<TDialog>(this TDialog dialog, Window windowOwner = null, Action<Window> handleExternalDialogWindow = null) where TDialog : BaseMetroDialog
	{
		MetroWindow metroWindow = SetupExternalDialogWindow(dialog, windowOwner);
		handleExternalDialogWindow?.Invoke(metroWindow);
		dialog.OnShown();
		metroWindow.Show();
		return dialog;
	}

	public static TDialog ShowModalDialogExternally<TDialog>(this TDialog dialog, Window windowOwner = null, Action<Window> handleExternalDialogWindow = null) where TDialog : BaseMetroDialog
	{
		MetroWindow metroWindow = SetupExternalDialogWindow(dialog, windowOwner);
		handleExternalDialogWindow?.Invoke(metroWindow);
		dialog.OnShown();
		metroWindow.ShowDialog();
		return dialog;
	}

	private static MetroWindow CreateExternalWindow(Window windowOwner = null)
	{
		MetroWindow metroWindow = new MetroWindow
		{
			ShowInTaskbar = false,
			ShowActivated = true,
			Topmost = true,
			ResizeMode = ResizeMode.NoResize,
			WindowStyle = WindowStyle.None,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			ShowTitleBar = false,
			ShowCloseButton = false,
			WindowTransitionsEnabled = false,
			Owner = windowOwner
		};
		if (Application.Current == null)
		{
			metroWindow.Resources.MergedDictionaries.Add(new ResourceDictionary
			{
				Source = new Uri("pack://application:,,,/MahApps.Metro;component/Styles/Controls.xaml", UriKind.RelativeOrAbsolute)
			});
			metroWindow.Resources.MergedDictionaries.Add(new ResourceDictionary
			{
				Source = new Uri("pack://application:,,,/MahApps.Metro;component/Styles/Fonts.xaml", UriKind.RelativeOrAbsolute)
			});
			if (windowOwner != null)
			{
				Theme theme = ThemeManager.Current.DetectTheme(windowOwner);
				if (theme != null)
				{
					ThemeManager.Current.ChangeTheme(metroWindow, theme);
				}
			}
		}
		return metroWindow;
	}

	private static MetroWindow SetupExternalDialogWindow(BaseMetroDialog dialog, Window windowOwner = null)
	{
		MetroWindow win = CreateExternalWindow(windowOwner ?? Application.Current?.MainWindow);
		win.BeginInvoke((MetroWindow x) =>
		{
			x.SetCurrentValue(Control.BorderThicknessProperty, new Thickness(0.0, x.BorderThickness.Top, 0.0, x.BorderThickness.Bottom));
			if (x != null)
			{
				x.SetCurrentValue(MetroWindow.ResizeBorderThicknessProperty, new Thickness(0.0, x.ResizeBorderThickness.Top, 0.0, x.ResizeBorderThickness.Bottom));
			}
		}, DispatcherPriority.Loaded);
		Size monitorWorkSize = win.Owner.GetMonitorWorkSize();
		if (monitorWorkSize != default(Size))
		{
			win.Width = monitorWorkSize.Width;
			win.MinHeight = monitorWorkSize.Height / 4.0;
			win.MaxHeight = monitorWorkSize.Height;
		}
		else
		{
			win.Width = SystemParameters.PrimaryScreenWidth;
			win.MinHeight = SystemParameters.PrimaryScreenHeight / 4.0;
			win.MaxHeight = SystemParameters.PrimaryScreenHeight;
		}
		dialog.ParentDialogWindow = win;
		win.Content = dialog;
		dialog.HandleThemeChange();
		EventHandler closedHandler = null;
		closedHandler = (object sender, EventArgs args) =>
		{
			win.Closed -= closedHandler;
			dialog.ParentDialogWindow = null;
			win.Content = null;
		};
		win.Closed += closedHandler;
		win.SizeToContent = SizeToContent.Height;
		return win;
	}

	private static MetroWindow CreateModalExternalWindow(MetroWindow windowOwner)
	{
		MetroWindow metroWindow = CreateExternalWindow(windowOwner);
		metroWindow.Topmost = false;
		metroWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
		if (windowOwner.WindowState != WindowState.Maximized)
		{
			metroWindow.Width = windowOwner.ActualWidth;
			metroWindow.MaxHeight = windowOwner.ActualHeight;
		}
		else
		{
			metroWindow.BeginInvoke((MetroWindow x) =>
			{
				x.SetCurrentValue(Control.BorderThicknessProperty, new Thickness(0.0, x.BorderThickness.Top, 0.0, x.BorderThickness.Bottom));
				if (x != null)
				{
					x.SetCurrentValue(MetroWindow.ResizeBorderThicknessProperty, new Thickness(0.0, x.ResizeBorderThickness.Top, 0.0, x.ResizeBorderThickness.Bottom));
				}
			}, DispatcherPriority.Loaded);
			Size monitorWorkSize = windowOwner.GetMonitorWorkSize();
			if (monitorWorkSize != default(Size))
			{
				metroWindow.Width = monitorWorkSize.Width;
				metroWindow.MaxHeight = monitorWorkSize.Height;
			}
			else
			{
				metroWindow.Width = windowOwner.ActualWidth;
				metroWindow.MaxHeight = windowOwner.ActualHeight;
			}
		}
		metroWindow.SizeToContent = SizeToContent.Height;
		return metroWindow;
	}

	public static LoginDialogData ShowModalLoginExternal(this MetroWindow window, string title, string message, LoginDialogSettings settings = null)
	{
		MetroWindow win = CreateModalExternalWindow(window);
		settings = settings ?? new LoginDialogSettings();
		LoginDialog loginDialog = new LoginDialog(win, settings)
		{
			Title = title,
			Message = message
		};
		SetDialogFontSizes(settings, loginDialog);
		win.Content = loginDialog;
		LoginDialogData result = null;
		loginDialog.WaitForButtonPressAsync().ContinueWith((Task<LoginDialogData> task) =>
		{
			result = task.Result;
			win.Invoke(win.Close);
		});
		HandleOverlayOnShow(settings, window);
		win.ShowDialog();
		HandleOverlayOnHide(settings, window);
		return result;
	}

	public static string ShowModalInputExternal(this MetroWindow window, string title, string message, MetroDialogSettings settings = null)
	{
		MetroWindow win = CreateModalExternalWindow(window);
		settings = settings ?? window.MetroDialogOptions;
		InputDialog inputDialog = new InputDialog(win, settings)
		{
			Message = message,
			Title = title,
			Input = settings.DefaultText
		};
		SetDialogFontSizes(settings, inputDialog);
		win.Content = inputDialog;
		string result = null;
		inputDialog.WaitForButtonPressAsync().ContinueWith((Task<string> task) =>
		{
			result = task.Result;
			win.Invoke(win.Close);
		});
		HandleOverlayOnShow(settings, window);
		win.ShowDialog();
		HandleOverlayOnHide(settings, window);
		return result;
	}

	public static MessageDialogResult ShowModalMessageExternal(this MetroWindow window, string title, string message, MessageDialogStyle style = MessageDialogStyle.Affirmative, MetroDialogSettings settings = null)
	{
		MetroWindow win = CreateModalExternalWindow(window);
		settings = settings ?? window.MetroDialogOptions;
		MessageDialog messageDialog = new MessageDialog(win, settings)
		{
			Message = message,
			Title = title,
			ButtonStyle = style
		};
		SetDialogFontSizes(settings, messageDialog);
		win.Content = messageDialog;
		MessageDialogResult result = MessageDialogResult.Affirmative;
		messageDialog.WaitForButtonPressAsync().ContinueWith((Task<MessageDialogResult> task) =>
		{
			result = task.Result;
			win.Invoke(win.Close);
		});
		HandleOverlayOnShow(settings, window);
		win.ShowDialog();
		HandleOverlayOnHide(settings, window);
		return result;
	}

	private static void SetDialogFontSizes(MetroDialogSettings settings, BaseMetroDialog dialog)
	{
		if (settings != null)
		{
			if (!double.IsNaN(settings.DialogTitleFontSize))
			{
				dialog.DialogTitleFontSize = settings.DialogTitleFontSize;
			}
			if (!double.IsNaN(settings.DialogMessageFontSize))
			{
				dialog.DialogMessageFontSize = settings.DialogMessageFontSize;
			}
			if (!double.IsNaN(settings.DialogButtonFontSize))
			{
				dialog.DialogButtonFontSize = settings.DialogButtonFontSize;
			}
		}
	}
}
