using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace MahApps.Metro.Controls;

internal class ColorEyeDropper : Button
{
	private DispatcherOperation currentTask;

	internal ColorEyePreviewData previewData = new ColorEyePreviewData();

	private ToolTip previewToolTip;

	public static readonly DependencyProperty SelectedColorProperty;

	public static readonly DependencyProperty PreviewImageOuterPixelCountProperty;

	public static readonly DependencyProperty EyeDropperCursorProperty;

	public static readonly DependencyProperty PreviewContentTemplateProperty;

	public static readonly RoutedEvent SelectedColorChangedEvent;

	public Color? SelectedColor
	{
		get
		{
			return (Color?)GetValue(SelectedColorProperty);
		}
		set
		{
			SetValue(SelectedColorProperty, value);
		}
	}

	public int PreviewImageOuterPixelCount
	{
		get
		{
			return (int)GetValue(PreviewImageOuterPixelCountProperty);
		}
		set
		{
			SetValue(PreviewImageOuterPixelCountProperty, value);
		}
	}

	public Cursor EyeDropperCursor
	{
		get
		{
			return (Cursor)GetValue(EyeDropperCursorProperty);
		}
		set
		{
			SetValue(EyeDropperCursorProperty, value);
		}
	}

	public DataTemplate PreviewContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(PreviewContentTemplateProperty);
		}
		set
		{
			SetValue(PreviewContentTemplateProperty, value);
		}
	}

	public event RoutedPropertyChangedEventHandler<Color?> SelectedColorChanged
	{
		add
		{
			AddHandler(SelectedColorChangedEvent, value);
		}
		remove
		{
			RemoveHandler(SelectedColorChangedEvent, value);
		}
	}

	static ColorEyeDropper()
	{
		SelectedColorProperty = DependencyProperty.Register("SelectedColor", typeof(Color?), typeof(ColorEyeDropper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedColorPropertyChanged));
		PreviewImageOuterPixelCountProperty = DependencyProperty.Register("PreviewImageOuterPixelCount", typeof(int), typeof(ColorEyeDropper), new PropertyMetadata(2));
		EyeDropperCursorProperty = DependencyProperty.Register("EyeDropperCursor", typeof(Cursor), typeof(ColorEyeDropper), new PropertyMetadata(null));
		PreviewContentTemplateProperty = DependencyProperty.Register("PreviewContentTemplate", typeof(DataTemplate), typeof(ColorEyeDropper), new PropertyMetadata((object)null));
		SelectedColorChangedEvent = EventManager.RegisterRoutedEvent("SelectedColorChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<Color?>), typeof(ColorEyeDropper));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ColorEyeDropper), new FrameworkPropertyMetadata(typeof(ColorEyeDropper)));
	}

	private static void OnSelectedColorPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (dependencyObject is ColorEyeDropper colorEyeDropper)
		{
			colorEyeDropper.RaiseEvent(new RoutedPropertyChangedEventArgs<Color?>((Color?)e.OldValue, (Color?)e.NewValue, SelectedColorChangedEvent));
		}
	}

	private void SetPreview(Point mousePos)
	{
		previewToolTip?.Move(mousePos, new Point(16.0, 16.0));
		DispatcherOperation dispatcherOperation = currentTask;
		if (dispatcherOperation == null || dispatcherOperation.Status != DispatcherOperationStatus.Executing)
		{
			DispatcherOperation dispatcherOperation2 = currentTask;
			if (dispatcherOperation2 == null || dispatcherOperation2.Status != DispatcherOperationStatus.Pending)
			{
				goto IL_007c;
			}
		}
		currentTask.Abort();
		goto IL_007c;
		IL_007c:
		Action method = () =>
		{
			mousePos = PointToScreen(mousePos);
			int previewImageOuterPixelCount = PreviewImageOuterPixelCount;
			int x = (int)Math.Round(mousePos.X - (double)previewImageOuterPixelCount);
			int y = (int)Math.Round(mousePos.Y - (double)previewImageOuterPixelCount);
			Int32Rect region = new Int32Rect(x, y, 2 * previewImageOuterPixelCount + 1, 2 * previewImageOuterPixelCount + 1);
			BitmapSource value = EyeDropperHelper.CaptureRegion(region);
			SolidColorBrush solidColorBrush = new SolidColorBrush(EyeDropperHelper.GetPixelColor(mousePos));
			solidColorBrush.Freeze();
			previewData.SetValue(ColorEyePreviewData.PreviewImagePropertyKey, value);
			previewData.SetValue(ColorEyePreviewData.PreviewBrushPropertyKey, solidColorBrush);
		};
		currentTask = Dispatcher.BeginInvoke(DispatcherPriority.Background, method);
	}

	protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnPreviewMouseLeftButtonDown(e);
		Mouse.Capture(this);
		if (previewToolTip == null)
		{
			previewToolTip = ColorEyePreview.GetPreviewToolTip(this);
		}
		previewToolTip.Show();
		Cursor = EyeDropperCursor;
		SetPreview(e.GetPosition(this));
	}

	protected override void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		base.OnPreviewMouseLeftButtonUp(e);
		Mouse.Capture(null);
		previewToolTip?.Hide();
		Cursor = Cursors.Arrow;
		SetCurrentValue(SelectedColorProperty, EyeDropperHelper.GetPixelColor(PointToScreen(e.GetPosition(this))));
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			SetPreview(e.GetPosition(this));
		}
	}
}
