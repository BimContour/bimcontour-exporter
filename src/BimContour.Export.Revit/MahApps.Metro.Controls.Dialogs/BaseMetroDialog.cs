#define TRACE
using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using ControlzEx.Theming;
using MahApps.Metro.Automation.Peers;

namespace MahApps.Metro.Controls.Dialogs;

[TemplatePart(Name = "PART_Top", Type = typeof(ContentPresenter))]
[TemplatePart(Name = "PART_Content", Type = typeof(ContentPresenter))]
[TemplatePart(Name = "PART_Bottom", Type = typeof(ContentPresenter))]
internal abstract class BaseMetroDialog : ContentControl
{
	private const string PART_Top = "PART_Top";

	private const string PART_Content = "PART_Content";

	private const string PART_Bottom = "PART_Bottom";

	public static readonly DependencyProperty DialogContentMarginProperty;

	public static readonly DependencyProperty DialogContentWidthProperty;

	public static readonly DependencyProperty TitleProperty;

	public static readonly DependencyProperty DialogTopProperty;

	public static readonly DependencyProperty DialogBottomProperty;

	public static readonly DependencyProperty DialogTitleFontSizeProperty;

	public static readonly DependencyProperty DialogMessageFontSizeProperty;

	public static readonly DependencyProperty DialogButtonFontSizeProperty;

	public GridLength DialogContentMargin
	{
		get
		{
			return (GridLength)GetValue(DialogContentMarginProperty);
		}
		set
		{
			SetValue(DialogContentMarginProperty, value);
		}
	}

	public GridLength DialogContentWidth
	{
		get
		{
			return (GridLength)GetValue(DialogContentWidthProperty);
		}
		set
		{
			SetValue(DialogContentWidthProperty, value);
		}
	}

	public string Title
	{
		get
		{
			return (string)GetValue(TitleProperty);
		}
		set
		{
			SetValue(TitleProperty, value);
		}
	}

	public object DialogTop
	{
		get
		{
			return GetValue(DialogTopProperty);
		}
		set
		{
			SetValue(DialogTopProperty, value);
		}
	}

	public object DialogBottom
	{
		get
		{
			return GetValue(DialogBottomProperty);
		}
		set
		{
			SetValue(DialogBottomProperty, value);
		}
	}

	public double DialogTitleFontSize
	{
		get
		{
			return (double)GetValue(DialogTitleFontSizeProperty);
		}
		set
		{
			SetValue(DialogTitleFontSizeProperty, value);
		}
	}

	public double DialogMessageFontSize
	{
		get
		{
			return (double)GetValue(DialogMessageFontSizeProperty);
		}
		set
		{
			SetValue(DialogMessageFontSizeProperty, value);
		}
	}

	public double DialogButtonFontSize
	{
		get
		{
			return (double)GetValue(DialogButtonFontSizeProperty);
		}
		set
		{
			SetValue(DialogButtonFontSizeProperty, value);
		}
	}

	public MetroDialogSettings DialogSettings { get; private set; }

	internal SizeChangedEventHandler SizeChangedHandler { get; set; }

	protected override IEnumerator LogicalChildren
	{
		get
		{
			ArrayList arrayList = new ArrayList();
			if (DialogTop != null)
			{
				arrayList.Add(DialogTop);
			}
			if (Content != null)
			{
				arrayList.Add(Content);
			}
			if (DialogBottom != null)
			{
				arrayList.Add(DialogBottom);
			}
			return arrayList.GetEnumerator();
		}
	}

	protected internal Window ParentDialogWindow { get; internal set; }

	protected internal MetroWindow OwningWindow { get; internal set; }

	static BaseMetroDialog()
	{
		DialogContentMarginProperty = DependencyProperty.Register("DialogContentMargin", typeof(GridLength), typeof(BaseMetroDialog), new PropertyMetadata(new GridLength(25.0, GridUnitType.Star)));
		DialogContentWidthProperty = DependencyProperty.Register("DialogContentWidth", typeof(GridLength), typeof(BaseMetroDialog), new PropertyMetadata(new GridLength(50.0, GridUnitType.Star)));
		TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(BaseMetroDialog), new PropertyMetadata((object)null));
		DialogTopProperty = DependencyProperty.Register("DialogTop", typeof(object), typeof(BaseMetroDialog), new PropertyMetadata(null, UpdateLogicalChild));
		DialogBottomProperty = DependencyProperty.Register("DialogBottom", typeof(object), typeof(BaseMetroDialog), new PropertyMetadata(null, UpdateLogicalChild));
		DialogTitleFontSizeProperty = DependencyProperty.Register("DialogTitleFontSize", typeof(double), typeof(BaseMetroDialog), new PropertyMetadata(26.0));
		DialogMessageFontSizeProperty = DependencyProperty.Register("DialogMessageFontSize", typeof(double), typeof(BaseMetroDialog), new PropertyMetadata(15.0));
		DialogButtonFontSizeProperty = DependencyProperty.Register("DialogButtonFontSize", typeof(double), typeof(BaseMetroDialog), new PropertyMetadata(SystemFonts.MessageFontSize));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(BaseMetroDialog), new FrameworkPropertyMetadata(typeof(BaseMetroDialog)));
	}

	protected BaseMetroDialog(MetroWindow owningWindow, MetroDialogSettings settings)
	{
		Initialize(owningWindow, settings);
	}

	protected BaseMetroDialog()
		: this(null, new MetroDialogSettings())
	{
	}

	private static void UpdateLogicalChild(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (dependencyObject is BaseMetroDialog baseMetroDialog)
		{
			if (e.OldValue is FrameworkElement child)
			{
				baseMetroDialog.RemoveLogicalChild(child);
			}
			if (e.NewValue is FrameworkElement frameworkElement)
			{
				baseMetroDialog.AddLogicalChild(frameworkElement);
				frameworkElement.DataContext = baseMetroDialog.DataContext;
			}
		}
	}

	protected virtual MetroDialogSettings ConfigureSettings(MetroDialogSettings settings)
	{
		return settings;
	}

	private void Initialize(MetroWindow owningWindow, MetroDialogSettings settings)
	{
		OwningWindow = owningWindow;
		DialogSettings = ConfigureSettings(settings ?? owningWindow?.MetroDialogOptions ?? new MetroDialogSettings());
		if (DialogSettings?.CustomResourceDictionary != null)
		{
			Resources.MergedDictionaries.Add(DialogSettings.CustomResourceDictionary);
		}
		HandleThemeChange();
		DataContextChanged += BaseMetroDialogDataContextChanged;
		Loaded += BaseMetroDialogLoaded;
		Unloaded += BaseMetroDialogUnloaded;
	}

	private void BaseMetroDialogDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (DialogTop is FrameworkElement frameworkElement)
		{
			frameworkElement.DataContext = DataContext;
		}
		if (DialogBottom is FrameworkElement frameworkElement2)
		{
			frameworkElement2.DataContext = DataContext;
		}
	}

	private void BaseMetroDialogLoaded(object sender, RoutedEventArgs e)
	{
		ThemeManager.Current.ThemeChanged -= ThemeManagerIsThemeChanged;
		ThemeManager.Current.ThemeChanged += ThemeManagerIsThemeChanged;
		OnLoaded();
	}

	private void BaseMetroDialogUnloaded(object sender, RoutedEventArgs e)
	{
		ThemeManager.Current.ThemeChanged -= ThemeManagerIsThemeChanged;
	}

	private void ThemeManagerIsThemeChanged(object sender, ThemeChangedEventArgs e)
	{
		this.Invoke(HandleThemeChange);
	}

	private static object TryGetResource(Theme theme, string key)
	{
		return theme?.Resources[key];
	}

	internal void HandleThemeChange()
	{
		Theme theme = DetectTheme(this);
		if (DesignerProperties.GetIsInDesignMode(this) || theme == null)
		{
			return;
		}
		if (DialogSettings != null)
		{
			switch (DialogSettings.ColorScheme)
			{
			case MetroDialogColorScheme.Theme:
				ThemeManager.Current.ChangeTheme(this, Resources, theme);
				SetValue(Control.BackgroundProperty, TryGetResource(theme, "MahApps.Brushes.ThemeBackground"));
				SetValue(Control.ForegroundProperty, TryGetResource(theme, "MahApps.Brushes.ThemeForeground"));
				break;
			case MetroDialogColorScheme.Inverted:
				theme = ThemeManager.Current.GetInverseTheme(theme);
				if (theme == null)
				{
					throw new InvalidOperationException("The inverse dialog theme only works if the window theme abides the naming convention. See ThemeManager.GetInverseAppTheme for more infos");
				}
				ThemeManager.Current.ChangeTheme(this, Resources, theme);
				SetValue(Control.BackgroundProperty, TryGetResource(theme, "MahApps.Brushes.ThemeBackground"));
				SetValue(Control.ForegroundProperty, TryGetResource(theme, "MahApps.Brushes.ThemeForeground"));
				break;
			case MetroDialogColorScheme.Accented:
				ThemeManager.Current.ChangeTheme(this, Resources, theme);
				SetValue(Control.BackgroundProperty, TryGetResource(theme, "MahApps.Brushes.Highlight"));
				SetValue(Control.ForegroundProperty, TryGetResource(theme, "MahApps.Brushes.IdealForeground"));
				break;
			}
		}
		if (ParentDialogWindow != null)
		{
			ParentDialogWindow.SetValue(Control.BackgroundProperty, Background);
			object obj = TryGetResource(theme, "MahApps.Brushes.Accent");
			if (obj != null)
			{
				ParentDialogWindow.SetValue(MetroWindow.GlowBrushProperty, obj);
			}
		}
	}

	protected virtual void OnLoaded()
	{
	}

	private static Theme DetectTheme(BaseMetroDialog dialog)
	{
		if (dialog == null)
		{
			return null;
		}
		MetroWindow metroWindow = dialog.OwningWindow ?? dialog.TryFindParent<MetroWindow>();
		Theme theme = ((metroWindow != null) ? ThemeManager.Current.DetectTheme(metroWindow) : null);
		if (theme != null)
		{
			return theme;
		}
		if (Application.Current != null)
		{
			theme = ((Application.Current.MainWindow == null) ? ThemeManager.Current.DetectTheme(Application.Current) : ThemeManager.Current.DetectTheme(Application.Current.MainWindow));
			if (theme != null)
			{
				return theme;
			}
		}
		return null;
	}

	public Task WaitForLoadAsync()
	{
		Dispatcher.VerifyAccess();
		if (IsLoaded)
		{
			return new Task(() =>
			{
			});
		}
		if (!DialogSettings.AnimateShow)
		{
			Opacity = 1.0;
		}
		TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
		RoutedEventHandler handler = null;
		handler = (object sender, RoutedEventArgs args) =>
		{
			Loaded -= handler;
			Focus();
			tcs.TrySetResult(null);
		};
		Loaded += handler;
		return tcs.Task;
	}

	public Task RequestCloseAsync()
	{
		if (OnRequestClose())
		{
			if (ParentDialogWindow == null)
			{
				if (OwningWindow == null)
				{
					Trace.TraceWarning($"{this}: Can not request async closing, because the OwningWindow is already null. This can maybe happen if the dialog was closed manually.");
					return Task.Factory.StartNew(() =>
					{
					});
				}
				return OwningWindow.HideMetroDialogAsync(this);
			}
			return WaitForCloseAsync().ContinueWith((Task x) =>
			{
				ParentDialogWindow.Dispatcher.Invoke(() =>
				{
					ParentDialogWindow.Close();
				});
			});
		}
		return Task.Factory.StartNew(() =>
		{
		});
	}

	protected internal virtual void OnShown()
	{
	}

	protected internal virtual void OnClose()
	{
		ParentDialogWindow?.Close();
	}

	protected internal virtual bool OnRequestClose()
	{
		return true;
	}

	public Task WaitUntilUnloadedAsync()
	{
		TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
		Unloaded += (object s, RoutedEventArgs e) =>
		{
			tcs.TrySetResult(null);
		};
		return tcs.Task;
	}

	public Task WaitForCloseAsync()
	{
		TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
		if (DialogSettings.AnimateHide)
		{
			Storyboard closingStoryboard = TryFindResource("MahApps.Storyboard.Dialogs.Close") as Storyboard;
			if (closingStoryboard == null)
			{
				throw new InvalidOperationException("Unable to find the dialog closing storyboard. Did you forget to add BaseMetroDialog.xaml to your merged dictionaries?");
			}
			EventHandler handler = null;
			handler = (object sender, EventArgs args) =>
			{
				closingStoryboard.Completed -= handler;
				tcs.TrySetResult(null);
			};
			closingStoryboard = closingStoryboard.Clone();
			closingStoryboard.Completed += handler;
			closingStoryboard.Begin(this);
		}
		else
		{
			Opacity = 0.0;
			tcs.TrySetResult(null);
		}
		return tcs.Task;
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		return new MetroDialogAutomationPeer(this);
	}
}
