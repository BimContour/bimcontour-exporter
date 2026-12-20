using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace MaterialDesignThemes.Wpf;

[TemplatePart(Name = "PART_Popup", Type = typeof(Popup))]
[TemplatePart(Name = "PART_Popup", Type = typeof(ContentControl))]
[TemplatePart(Name = "PART_ContentCoverGrid", Type = typeof(Grid))]
[TemplateVisualState(GroupName = "PopupStates", Name = "Open")]
[TemplateVisualState(GroupName = "PopupStates", Name = "Closed")]
internal class DialogHost : ContentControl
{
	public const string PopupPartName = "PART_Popup";

	public const string PopupContentPartName = "PART_PopupContentElement";

	public const string ContentCoverGridName = "PART_ContentCoverGrid";

	public const string OpenStateName = "Open";

	public const string ClosedStateName = "Closed";

	public static readonly RoutedCommand OpenDialogCommand;

	public static readonly RoutedCommand CloseDialogCommand;

	private static readonly HashSet<WeakReference<DialogHost>> LoadedInstances;

	private DialogOpenedEventHandler? _asyncShowOpenedEventHandler;

	private DialogClosingEventHandler? _asyncShowClosingEventHandler;

	private DialogClosedEventHandler? _asyncShowClosedEventHandler;

	private TaskCompletionSource<object?>? _dialogTaskCompletionSource;

	private Popup? _popup;

	private ContentControl? _popupContentControl;

	private Grid? _contentCoverGrid;

	private DialogOpenedEventHandler? _attachedDialogOpenedEventHandler;

	private DialogClosingEventHandler? _attachedDialogClosingEventHandler;

	private DialogClosedEventHandler? _attachedDialogClosedEventHandler;

	private IInputElement? _restoreFocusDialogClose;

	private Action? _currentSnackbarMessageQueueUnPauseAction;

	public static readonly DependencyProperty IdentifierProperty;

	public static readonly DependencyProperty IsOpenProperty;

	public static readonly DependencyProperty PlacementProperty;

	public static readonly DependencyProperty CornerRadiusProperty;

	public static readonly DependencyProperty DialogContentProperty;

	public static readonly DependencyProperty DialogContentUniformCornerRadiusProperty;

	public static readonly DependencyProperty DialogContentTemplateProperty;

	public static readonly DependencyProperty DialogContentTemplateSelectorProperty;

	public static readonly DependencyProperty DialogContentStringFormatProperty;

	public static readonly DependencyProperty DialogMarginProperty;

	public static readonly DependencyProperty OpenDialogCommandDataContextSourceProperty;

	public static readonly DependencyProperty CloseOnClickAwayProperty;

	public static readonly DependencyProperty CloseOnClickAwayParameterProperty;

	public static readonly DependencyProperty SnackbarMessageQueueProperty;

	public static readonly DependencyProperty DialogThemeProperty;

	public static readonly DependencyProperty PopupStyleProperty;

	public static readonly DependencyProperty OverlayBackgroundProperty;

	public static readonly DependencyProperty DialogBackgroundProperty;

	public static readonly DependencyProperty RestoreFocusElementProperty;

	public static readonly DependencyProperty IsRestoreFocusDisabledProperty;

	public static readonly RoutedEvent DialogOpenedEvent;

	public static readonly DependencyProperty DialogOpenedAttachedProperty;

	public static readonly DependencyProperty DialogOpenedCallbackProperty;

	public static readonly RoutedEvent DialogClosingEvent;

	public static readonly DependencyProperty DialogClosingAttachedProperty;

	public static readonly DependencyProperty DialogClosingCallbackProperty;

	public static readonly RoutedEvent DialogClosedEvent;

	public static readonly DependencyProperty DialogClosedAttachedProperty;

	public static readonly DependencyProperty DialogClosedCallbackProperty;

	public object? Identifier
	{
		get
		{
			return GetValue(IdentifierProperty);
		}
		set
		{
			SetValue(IdentifierProperty, value);
		}
	}

	public DialogSession? CurrentSession { get; private set; }

	public bool IsOpen
	{
		get
		{
			return (bool)GetValue(IsOpenProperty);
		}
		set
		{
			SetValue(IsOpenProperty, value);
		}
	}

	public PlacementMode Placement
	{
		get
		{
			return (PlacementMode)GetValue(PlacementProperty);
		}
		set
		{
			SetValue(PlacementProperty, value);
		}
	}

	public CornerRadius CornerRadius
	{
		get
		{
			return (CornerRadius)GetValue(CornerRadiusProperty);
		}
		set
		{
			SetValue(CornerRadiusProperty, value);
		}
	}

	public object? DialogContent
	{
		get
		{
			return GetValue(DialogContentProperty);
		}
		set
		{
			SetValue(DialogContentProperty, value);
		}
	}

	public double DialogContentUniformCornerRadius
	{
		get
		{
			return (double)GetValue(DialogContentUniformCornerRadiusProperty);
		}
		set
		{
			SetValue(DialogContentUniformCornerRadiusProperty, value);
		}
	}

	public DataTemplate? DialogContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(DialogContentTemplateProperty);
		}
		set
		{
			SetValue(DialogContentTemplateProperty, value);
		}
	}

	public DataTemplateSelector? DialogContentTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(DialogContentTemplateSelectorProperty);
		}
		set
		{
			SetValue(DialogContentTemplateSelectorProperty, value);
		}
	}

	public string? DialogContentStringFormat
	{
		get
		{
			return (string)GetValue(DialogContentStringFormatProperty);
		}
		set
		{
			SetValue(DialogContentStringFormatProperty, value);
		}
	}

	public Thickness DialogMargin
	{
		get
		{
			return (Thickness)GetValue(DialogMarginProperty);
		}
		set
		{
			SetValue(DialogMarginProperty, value);
		}
	}

	public DialogHostOpenDialogCommandDataContextSource OpenDialogCommandDataContextSource
	{
		get
		{
			return (DialogHostOpenDialogCommandDataContextSource)GetValue(OpenDialogCommandDataContextSourceProperty);
		}
		set
		{
			SetValue(OpenDialogCommandDataContextSourceProperty, value);
		}
	}

	public bool CloseOnClickAway
	{
		get
		{
			return (bool)GetValue(CloseOnClickAwayProperty);
		}
		set
		{
			SetValue(CloseOnClickAwayProperty, value);
		}
	}

	public object? CloseOnClickAwayParameter
	{
		get
		{
			return GetValue(CloseOnClickAwayParameterProperty);
		}
		set
		{
			SetValue(CloseOnClickAwayParameterProperty, value);
		}
	}

	public SnackbarMessageQueue? SnackbarMessageQueue
	{
		get
		{
			return (SnackbarMessageQueue)GetValue(SnackbarMessageQueueProperty);
		}
		set
		{
			SetValue(SnackbarMessageQueueProperty, value);
		}
	}

	public BaseTheme DialogTheme
	{
		get
		{
			return (BaseTheme)GetValue(DialogThemeProperty);
		}
		set
		{
			SetValue(DialogThemeProperty, value);
		}
	}

	public Style? PopupStyle
	{
		get
		{
			return (Style)GetValue(PopupStyleProperty);
		}
		set
		{
			SetValue(PopupStyleProperty, value);
		}
	}

	public Brush? OverlayBackground
	{
		get
		{
			return (Brush)GetValue(OverlayBackgroundProperty);
		}
		set
		{
			SetValue(OverlayBackgroundProperty, value);
		}
	}

	public Brush? DialogBackground
	{
		get
		{
			return (Brush)GetValue(DialogBackgroundProperty);
		}
		set
		{
			SetValue(DialogBackgroundProperty, value);
		}
	}

	public bool IsRestoreFocusDisabled
	{
		get
		{
			return (bool)GetValue(IsRestoreFocusDisabledProperty);
		}
		set
		{
			SetValue(IsRestoreFocusDisabledProperty, value);
		}
	}

	public DialogOpenedEventHandler? DialogOpenedCallback
	{
		get
		{
			return (DialogOpenedEventHandler)GetValue(DialogOpenedCallbackProperty);
		}
		set
		{
			SetValue(DialogOpenedCallbackProperty, value);
		}
	}

	public DialogClosingEventHandler? DialogClosingCallback
	{
		get
		{
			return (DialogClosingEventHandler)GetValue(DialogClosingCallbackProperty);
		}
		set
		{
			SetValue(DialogClosingCallbackProperty, value);
		}
	}

	public DialogClosedEventHandler? DialogClosedCallback
	{
		get
		{
			return (DialogClosedEventHandler)GetValue(DialogClosedCallbackProperty);
		}
		set
		{
			SetValue(DialogClosedCallbackProperty, value);
		}
	}

	public event DialogOpenedEventHandler DialogOpened
	{
		add
		{
			AddHandler(DialogOpenedEvent, value);
		}
		remove
		{
			RemoveHandler(DialogOpenedEvent, value);
		}
	}

	public event DialogClosingEventHandler DialogClosing
	{
		add
		{
			AddHandler(DialogClosingEvent, value);
		}
		remove
		{
			RemoveHandler(DialogClosingEvent, value);
		}
	}

	public event DialogClosedEventHandler DialogClosed
	{
		add
		{
			AddHandler(DialogClosedEvent, value);
		}
		remove
		{
			RemoveHandler(DialogClosedEvent, value);
		}
	}

	static DialogHost()
	{
		OpenDialogCommand = new RoutedCommand();
		CloseDialogCommand = new RoutedCommand();
		LoadedInstances = new HashSet<WeakReference<DialogHost>>();
		IdentifierProperty = DependencyProperty.Register("Identifier", typeof(object), typeof(DialogHost), new PropertyMetadata((object)null));
		IsOpenProperty = DependencyProperty.Register("IsOpen", typeof(bool), typeof(DialogHost), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsOpenPropertyChangedCallback));
		PlacementProperty = DependencyProperty.Register("Placement", typeof(PlacementMode), typeof(DialogHost), new PropertyMetadata(PlacementMode.Center));
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(DialogHost), new PropertyMetadata(default(CornerRadius)));
		DialogContentProperty = DependencyProperty.Register("DialogContent", typeof(object), typeof(DialogHost), new PropertyMetadata((object)null));
		DialogContentUniformCornerRadiusProperty = DependencyProperty.Register("DialogContentUniformCornerRadius", typeof(double), typeof(DialogHost), new PropertyMetadata(4.0));
		DialogContentTemplateProperty = DependencyProperty.Register("DialogContentTemplate", typeof(DataTemplate), typeof(DialogHost), new PropertyMetadata((object)null));
		DialogContentTemplateSelectorProperty = DependencyProperty.Register("DialogContentTemplateSelector", typeof(DataTemplateSelector), typeof(DialogHost), new PropertyMetadata((object)null));
		DialogContentStringFormatProperty = DependencyProperty.Register("DialogContentStringFormat", typeof(string), typeof(DialogHost), new PropertyMetadata((object)null));
		DialogMarginProperty = DependencyProperty.Register("DialogMargin", typeof(Thickness), typeof(DialogHost), new PropertyMetadata(default(Thickness)));
		OpenDialogCommandDataContextSourceProperty = DependencyProperty.Register("OpenDialogCommandDataContextSource", typeof(DialogHostOpenDialogCommandDataContextSource), typeof(DialogHost), new PropertyMetadata(DialogHostOpenDialogCommandDataContextSource.SenderElement));
		CloseOnClickAwayProperty = DependencyProperty.Register("CloseOnClickAway", typeof(bool), typeof(DialogHost), new PropertyMetadata(false));
		CloseOnClickAwayParameterProperty = DependencyProperty.Register("CloseOnClickAwayParameter", typeof(object), typeof(DialogHost), new PropertyMetadata((object)null));
		SnackbarMessageQueueProperty = DependencyProperty.Register("SnackbarMessageQueue", typeof(SnackbarMessageQueue), typeof(DialogHost), new PropertyMetadata(null, SnackbarMessageQueuePropertyChangedCallback));
		DialogThemeProperty = DependencyProperty.Register("DialogTheme", typeof(BaseTheme), typeof(DialogHost), new PropertyMetadata(BaseTheme.Inherit));
		PopupStyleProperty = DependencyProperty.Register("PopupStyle", typeof(Style), typeof(DialogHost), new PropertyMetadata((object)null));
		OverlayBackgroundProperty = DependencyProperty.Register("OverlayBackground", typeof(Brush), typeof(DialogHost), new PropertyMetadata(Brushes.Black));
		DialogBackgroundProperty = DependencyProperty.Register("DialogBackground", typeof(Brush), typeof(DialogHost), new PropertyMetadata(null));
		RestoreFocusElementProperty = DependencyProperty.RegisterAttached("RestoreFocusElement", typeof(IInputElement), typeof(DialogHost), new PropertyMetadata((object)null));
		IsRestoreFocusDisabledProperty = DependencyProperty.Register("IsRestoreFocusDisabled", typeof(bool), typeof(DialogHost), new PropertyMetadata(false));
		DialogOpenedEvent = EventManager.RegisterRoutedEvent("DialogOpened", RoutingStrategy.Bubble, typeof(DialogOpenedEventHandler), typeof(DialogHost));
		DialogOpenedAttachedProperty = DependencyProperty.RegisterAttached("DialogOpenedAttached", typeof(DialogOpenedEventHandler), typeof(DialogHost), new PropertyMetadata((object)null));
		DialogOpenedCallbackProperty = DependencyProperty.Register("DialogOpenedCallback", typeof(DialogOpenedEventHandler), typeof(DialogHost), new PropertyMetadata((object)null));
		DialogClosingEvent = EventManager.RegisterRoutedEvent("DialogClosing", RoutingStrategy.Bubble, typeof(DialogClosingEventHandler), typeof(DialogHost));
		DialogClosingAttachedProperty = DependencyProperty.RegisterAttached("DialogClosingAttached", typeof(DialogClosingEventHandler), typeof(DialogHost), new PropertyMetadata((object)null));
		DialogClosingCallbackProperty = DependencyProperty.Register("DialogClosingCallback", typeof(DialogClosingEventHandler), typeof(DialogHost), new PropertyMetadata((object)null));
		DialogClosedEvent = EventManager.RegisterRoutedEvent("DialogClosed", RoutingStrategy.Bubble, typeof(DialogClosedEventHandler), typeof(DialogHost));
		DialogClosedAttachedProperty = DependencyProperty.RegisterAttached("DialogClosedAttached", typeof(DialogClosedEventHandler), typeof(DialogHost), new PropertyMetadata((object)null));
		DialogClosedCallbackProperty = DependencyProperty.Register("DialogClosedCallback", typeof(DialogClosedEventHandler), typeof(DialogHost), new PropertyMetadata((object)null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DialogHost), new FrameworkPropertyMetadata(typeof(DialogHost)));
	}

	public static Task<object?> Show(object content)
	{
		return Show(content, null, null);
	}

	public static Task<object?> Show(object content, DialogOpenedEventHandler openedEventHandler)
	{
		return Show(content, null, openedEventHandler, null);
	}

	public static Task<object?> Show(object content, DialogClosingEventHandler closingEventHandler)
	{
		return Show(content, null, null, closingEventHandler);
	}

	public static Task<object?> Show(object content, DialogOpenedEventHandler? openedEventHandler, DialogClosingEventHandler? closingEventHandler)
	{
		return Show(content, null, openedEventHandler, closingEventHandler);
	}

	public static Task<object?> Show(object content, DialogOpenedEventHandler? openedEventHandler, DialogClosingEventHandler? closingEventHandler, DialogClosedEventHandler? closedEventHandler)
	{
		return Show(content, null, openedEventHandler, closingEventHandler, closedEventHandler);
	}

	public static Task<object?> Show(object content, object dialogIdentifier)
	{
		return Show(content, dialogIdentifier, null, null);
	}

	public static Task<object?> Show(object content, object dialogIdentifier, DialogOpenedEventHandler openedEventHandler)
	{
		return Show(content, dialogIdentifier, openedEventHandler, null);
	}

	public static Task<object?> Show(object content, object dialogIdentifier, DialogClosingEventHandler closingEventHandler)
	{
		return Show(content, dialogIdentifier, null, closingEventHandler);
	}

	public static Task<object?> Show(object content, object? dialogIdentifier, DialogOpenedEventHandler? openedEventHandler, DialogClosingEventHandler? closingEventHandler)
	{
		return Show(content, dialogIdentifier, openedEventHandler, closingEventHandler, null);
	}

	public static async Task<object?> Show(object content, object? dialogIdentifier, DialogOpenedEventHandler? openedEventHandler, DialogClosingEventHandler? closingEventHandler, DialogClosedEventHandler? closedEventHandler)
	{
		if (content == null)
		{
			throw new ArgumentNullException("content");
		}
		return await GetInstance(dialogIdentifier).ShowInternal(content, openedEventHandler, closingEventHandler, closedEventHandler);
	}

	public static void Close(object? dialogIdentifier)
	{
		Close(dialogIdentifier, null);
	}

	public static void Close(object? dialogIdentifier, object? parameter)
	{
		DialogSession currentSession = GetInstance(dialogIdentifier).CurrentSession;
		if (currentSession != null)
		{
			currentSession.Close(parameter);
			return;
		}
		throw new InvalidOperationException("DialogHost is not open.");
	}

	public static DialogSession? GetDialogSession(object? dialogIdentifier)
	{
		return GetInstance(dialogIdentifier).CurrentSession;
	}

	public static bool IsDialogOpen(object? dialogIdentifier)
	{
		DialogSession? dialogSession = GetDialogSession(dialogIdentifier);
		if (dialogSession == null)
		{
			return false;
		}
		return !dialogSession.IsEnded;
	}

	private static DialogHost GetInstance(object? dialogIdentifier)
	{
		if (LoadedInstances.Count == 0)
		{
			throw new InvalidOperationException("No loaded DialogHost instances.");
		}
		List<DialogHost> list = new List<DialogHost>();
		foreach (WeakReference<DialogHost> item in LoadedInstances.ToList())
		{
			if (item.TryGetTarget(out var dialogInstance))
			{
				object obj = null;
				obj = ((!dialogInstance.CheckAccess()) ? dialogInstance.Dispatcher.Invoke(() => dialogInstance.Identifier) : dialogInstance.Identifier);
				if (object.Equals(dialogIdentifier, obj))
				{
					list.Add(dialogInstance);
				}
			}
			else
			{
				LoadedInstances.Remove(item);
			}
		}
		if (list.Count == 0)
		{
			throw new InvalidOperationException(string.Format("No loaded DialogHost have an {0} property matching {1} ('{2}') argument.", "Identifier", "dialogIdentifier", dialogIdentifier));
		}
		if (list.Count > 1)
		{
			throw new InvalidOperationException("Multiple viable DialogHosts. Specify a unique Identifier on each DialogHost, especially where multiple Windows are a concern.");
		}
		return list[0];
	}

	internal async Task<object?> ShowInternal(object content, DialogOpenedEventHandler? openedEventHandler, DialogClosingEventHandler? closingEventHandler, DialogClosedEventHandler? closedEventHandler)
	{
		if (IsOpen)
		{
			throw new InvalidOperationException("DialogHost is already open.");
		}
		_dialogTaskCompletionSource = new TaskCompletionSource<object>();
		AssertTargetableContent();
		if (content != null)
		{
			DialogContent = content;
		}
		_asyncShowOpenedEventHandler = openedEventHandler;
		_asyncShowClosingEventHandler = closingEventHandler;
		_asyncShowClosedEventHandler = closedEventHandler;
		SetCurrentValue(IsOpenProperty, true);
		object result = await _dialogTaskCompletionSource.Task;
		_asyncShowOpenedEventHandler = null;
		_asyncShowClosingEventHandler = null;
		_asyncShowClosedEventHandler = null;
		return result;
	}

	public DialogHost()
	{
		Loaded += OnLoaded;
		Unloaded += OnUnloaded;
		CommandBindings.Add(new CommandBinding(CloseDialogCommand, CloseDialogHandler, CloseDialogCanExecute));
		CommandBindings.Add(new CommandBinding(OpenDialogCommand, OpenDialogHandler));
	}

	private static void IsOpenPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		DialogHost dialogHost = (DialogHost)dependencyObject;
		if (dialogHost._popupContentControl != null)
		{
			ValidationAssist.SetSuppress(dialogHost._popupContentControl, !dialogHost.IsOpen);
		}
		VisualStateManager.GoToState(dialogHost, dialogHost.GetStateName(), !TransitionAssist.GetDisableTransitions(dialogHost));
		if (dialogHost.IsOpen)
		{
			dialogHost._currentSnackbarMessageQueueUnPauseAction = dialogHost.SnackbarMessageQueue?.Pause();
			dialogHost.CurrentSession = new DialogSession(dialogHost);
			Window window = Window.GetWindow(dialogHost);
			if (!dialogHost.IsRestoreFocusDisabled)
			{
				dialogHost._restoreFocusDialogClose = ((window != null) ? FocusManager.GetFocusedElement(window) : null);
				if (dialogHost._restoreFocusDialogClose is DependencyObject element)
				{
					IInputElement restoreFocusElement = GetRestoreFocusElement(element);
					if (restoreFocusElement != null)
					{
						dialogHost._restoreFocusDialogClose = restoreFocusElement;
					}
				}
			}
			DialogOpenedEventArgs eventArgs = new DialogOpenedEventArgs(dialogHost.CurrentSession, DialogOpenedEvent);
			dialogHost.OnDialogOpened(eventArgs);
			dialogHost._attachedDialogOpenedEventHandler?.Invoke(dialogHost, eventArgs);
			dialogHost.DialogOpenedCallback?.Invoke(dialogHost, eventArgs);
			dialogHost._asyncShowOpenedEventHandler?.Invoke(dialogHost, eventArgs);
			dialogHost.Dispatcher.BeginInvoke(DispatcherPriority.Background, (Action)(() =>
			{
				CommandManager.InvalidateRequerySuggested();
				UIElement child = dialogHost.FocusPopup();
				if (child != null)
				{
					Task.Delay(300).ContinueWith((Task t) => child.Dispatcher.BeginInvoke((Action)(() =>
					{
						child.InvalidateVisual();
					})));
				}
			}));
			return;
		}
		dialogHost._attachedDialogClosingEventHandler = null;
		if (dialogHost._currentSnackbarMessageQueueUnPauseAction != null)
		{
			dialogHost._currentSnackbarMessageQueueUnPauseAction();
			dialogHost._currentSnackbarMessageQueueUnPauseAction = null;
		}
		object result = null;
		DialogSession currentSession = dialogHost.CurrentSession;
		if (currentSession != null)
		{
			DialogClosedEventArgs eventArgs2 = new DialogClosedEventArgs(dialogHost.CurrentSession, DialogClosedEvent);
			dialogHost.OnDialogClosed(eventArgs2);
			dialogHost._attachedDialogClosedEventHandler?.Invoke(dialogHost, eventArgs2);
			dialogHost.DialogClosedCallback?.Invoke(dialogHost, eventArgs2);
			dialogHost._asyncShowClosedEventHandler?.Invoke(dialogHost, eventArgs2);
			dialogHost._attachedDialogClosedEventHandler = null;
			if (!currentSession.IsEnded)
			{
				currentSession.Close(currentSession.CloseParameter);
			}
			if (!currentSession.IsEnded)
			{
				throw new InvalidOperationException("Cannot cancel dialog closing after IsOpen property has been set to " + bool.FalseString);
			}
			result = currentSession.CloseParameter;
			dialogHost.CurrentSession = null;
		}
		dialogHost._dialogTaskCompletionSource?.TrySetResult(result);
		dialogHost.Dispatcher.InvokeAsync(() => dialogHost._restoreFocusDialogClose?.Focus(), DispatcherPriority.Input);
	}

	private static void SnackbarMessageQueuePropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		DialogHost dialogHost = (DialogHost)dependencyObject;
		if (dialogHost._currentSnackbarMessageQueueUnPauseAction != null)
		{
			dialogHost._currentSnackbarMessageQueueUnPauseAction();
			dialogHost._currentSnackbarMessageQueueUnPauseAction = null;
		}
		if (dialogHost.IsOpen)
		{
			dialogHost._currentSnackbarMessageQueueUnPauseAction = (dependencyPropertyChangedEventArgs.NewValue as SnackbarMessageQueue)?.Pause();
		}
	}

	public override void OnApplyTemplate()
	{
		if (_contentCoverGrid != null)
		{
			_contentCoverGrid.MouseLeftButtonUp -= ContentCoverGridOnMouseLeftButtonUp;
		}
		_popup = GetTemplateChild("PART_Popup") as Popup;
		_popupContentControl = GetTemplateChild("PART_PopupContentElement") as ContentControl;
		_contentCoverGrid = GetTemplateChild("PART_ContentCoverGrid") as Grid;
		if (_contentCoverGrid != null)
		{
			_contentCoverGrid.MouseLeftButtonUp += ContentCoverGridOnMouseLeftButtonUp;
		}
		VisualStateManager.GoToState(this, GetStateName(), useTransitions: false);
		base.OnApplyTemplate();
	}

	public static void SetRestoreFocusElement(DependencyObject element, IInputElement value)
	{
		element.SetValue(RestoreFocusElementProperty, value);
	}

	public static IInputElement GetRestoreFocusElement(DependencyObject element)
	{
		return (IInputElement)element.GetValue(RestoreFocusElementProperty);
	}

	public static void SetDialogOpenedAttached(DependencyObject element, DialogOpenedEventHandler value)
	{
		element.SetValue(DialogOpenedAttachedProperty, value);
	}

	public static DialogOpenedEventHandler GetDialogOpenedAttached(DependencyObject element)
	{
		return (DialogOpenedEventHandler)element.GetValue(DialogOpenedAttachedProperty);
	}

	protected void OnDialogOpened(DialogOpenedEventArgs eventArgs)
	{
		RaiseEvent(eventArgs);
	}

	public static void SetDialogClosingAttached(DependencyObject element, DialogClosingEventHandler value)
	{
		element.SetValue(DialogClosingAttachedProperty, value);
	}

	public static DialogClosingEventHandler GetDialogClosingAttached(DependencyObject element)
	{
		return (DialogClosingEventHandler)element.GetValue(DialogClosingAttachedProperty);
	}

	protected void OnDialogClosing(DialogClosingEventArgs eventArgs)
	{
		RaiseEvent(eventArgs);
	}

	public static void SetDialogClosedAttached(DependencyObject element, DialogClosedEventHandler value)
	{
		element.SetValue(DialogClosedAttachedProperty, value);
	}

	public static DialogClosedEventHandler GetDialogClosedAttached(DependencyObject element)
	{
		return (DialogClosedEventHandler)element.GetValue(DialogClosedAttachedProperty);
	}

	protected void OnDialogClosed(DialogClosedEventArgs eventArgs)
	{
		RaiseEvent(eventArgs);
	}

	internal void AssertTargetableContent()
	{
		if (BindingOperations.GetBindingExpression(this, DialogContentProperty) != null)
		{
			throw new InvalidOperationException("Content cannot be passed to a dialog via the OpenDialog if DialogContent already has a binding.");
		}
	}

	internal void InternalClose(object? parameter)
	{
		DialogSession dialogSession = CurrentSession ?? throw new InvalidOperationException("DialogHost does not have a current session");
		dialogSession.CloseParameter = parameter;
		dialogSession.IsEnded = true;
		DialogClosingEventArgs e = new DialogClosingEventArgs(dialogSession, DialogClosingEvent);
		OnDialogClosing(e);
		_attachedDialogClosingEventHandler?.Invoke(this, e);
		DialogClosingCallback?.Invoke(this, e);
		_asyncShowClosingEventHandler?.Invoke(this, e);
		if (e.IsCancelled)
		{
			dialogSession.IsEnded = false;
		}
		else
		{
			SetCurrentValue(IsOpenProperty, false);
		}
	}

	internal UIElement? FocusPopup()
	{
		UIElement uIElement = _popup?.Child ?? _popupContentControl;
		if (uIElement == null)
		{
			return null;
		}
		if (PresentationSource.FromVisual(uIElement) is HwndSource hwndSource)
		{
			SetFocus(hwndSource.Handle);
		}
		CommandManager.InvalidateRequerySuggested();
		UIElement uIElement2 = uIElement.VisualDepthFirstTraversal().OfType<UIElement>().FirstOrDefault((UIElement ui) => ui.Focusable);
		if (uIElement2 == null)
		{
			return null;
		}
		if (uIElement2.IsVisible)
		{
			MoveFocus(uIElement2);
		}
		else
		{
			uIElement2.IsVisibleChanged += FocusableOnIsVisibleChanged;
		}
		return uIElement;
		static void FocusableOnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (sender is UIElement uIElement3)
			{
				MoveFocus(uIElement3);
				uIElement3.IsVisibleChanged -= FocusableOnIsVisibleChanged;
			}
		}
		static void MoveFocus(UIElement focusable)
		{
			focusable.Dispatcher.BeginInvoke((Action)(() =>
			{
				if (focusable.Focus())
				{
					focusable.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
				}
			}), DispatcherPriority.Background);
		}
	}

	protected override void OnPreviewMouseDown(MouseButtonEventArgs e)
	{
		Window window = Window.GetWindow(this);
		if (window != null && !window.IsActive && window.OwnedWindows.OfType<Window>().All((Window x) => !x.IsActive))
		{
			window.Activate();
		}
		base.OnPreviewMouseDown(e);
	}

	private void ContentCoverGridOnMouseLeftButtonUp(object sender, MouseButtonEventArgs mouseButtonEventArgs)
	{
		if (CloseOnClickAway && CurrentSession != null)
		{
			InternalClose(CloseOnClickAwayParameter);
		}
	}

	private void OpenDialogHandler(object sender, ExecutedRoutedEventArgs executedRoutedEventArgs)
	{
		if (executedRoutedEventArgs.Handled)
		{
			return;
		}
		if (executedRoutedEventArgs.OriginalSource is DependencyObject element)
		{
			_attachedDialogOpenedEventHandler = GetDialogOpenedAttached(element);
			_attachedDialogClosingEventHandler = GetDialogClosingAttached(element);
			_attachedDialogClosedEventHandler = GetDialogClosedAttached(element);
		}
		if (executedRoutedEventArgs.Parameter != null)
		{
			AssertTargetableContent();
			if (_popupContentControl != null)
			{
				ContentControl popupContentControl = _popupContentControl;
				popupContentControl.DataContext = OpenDialogCommandDataContextSource switch
				{
					DialogHostOpenDialogCommandDataContextSource.SenderElement => (executedRoutedEventArgs.OriginalSource as FrameworkElement)?.DataContext, 
					DialogHostOpenDialogCommandDataContextSource.DialogHostInstance => DataContext, 
					DialogHostOpenDialogCommandDataContextSource.None => null, 
					_ => throw new ArgumentOutOfRangeException(), 
				};
			}
			DialogContent = executedRoutedEventArgs.Parameter;
		}
		SetCurrentValue(IsOpenProperty, true);
		executedRoutedEventArgs.Handled = true;
	}

	private void CloseDialogCanExecute(object sender, CanExecuteRoutedEventArgs canExecuteRoutedEventArgs)
	{
		canExecuteRoutedEventArgs.CanExecute = CurrentSession != null;
	}

	private void CloseDialogHandler(object sender, ExecutedRoutedEventArgs executedRoutedEventArgs)
	{
		if (!executedRoutedEventArgs.Handled)
		{
			InternalClose(executedRoutedEventArgs.Parameter);
			executedRoutedEventArgs.Handled = true;
		}
	}

	private string GetStateName()
	{
		if (!IsOpen)
		{
			return "Closed";
		}
		return "Open";
	}

	private void OnUnloaded(object sender, RoutedEventArgs routedEventArgs)
	{
		foreach (WeakReference<DialogHost> item in LoadedInstances.ToList())
		{
			if (!item.TryGetTarget(out var target) || target == this)
			{
				LoadedInstances.Remove(item);
				break;
			}
		}
	}

	private void OnLoaded(object sender, RoutedEventArgs routedEventArgs)
	{
		foreach (WeakReference<DialogHost> item in LoadedInstances.ToList())
		{
			if (item.TryGetTarget(out var target) && target == this)
			{
				return;
			}
		}
		LoadedInstances.Add(new WeakReference<DialogHost>(this));
		if (IsOpen)
		{
			Popup popup = _popup;
			if (popup != null && !popup.IsOpen)
			{
				popup.IsOpen = true;
				(popup as PopupEx)?.RefreshPosition();
			}
		}
	}

	private void OnPreviewGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
	}

	[DllImport("user32.dll", SetLastError = true)]
	[SecurityCritical]
	private static extern IntPtr SetFocus(IntPtr hWnd);
}
