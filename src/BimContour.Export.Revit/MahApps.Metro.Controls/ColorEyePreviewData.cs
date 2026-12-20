using System.Windows;
using System.Windows.Media;

namespace MahApps.Metro.Controls;

internal class ColorEyePreviewData : DependencyObject
{
	internal static readonly DependencyPropertyKey PreviewImagePropertyKey = DependencyProperty.RegisterReadOnly("PreviewImage", typeof(ImageSource), typeof(ColorEyePreviewData), new PropertyMetadata((object)null));

	public static readonly DependencyProperty PreviewImageProperty = PreviewImagePropertyKey.DependencyProperty;

	internal static readonly DependencyPropertyKey PreviewBrushPropertyKey = DependencyProperty.RegisterReadOnly("PreviewBrush", typeof(Brush), typeof(ColorEyePreviewData), new PropertyMetadata(Brushes.Transparent));

	public static readonly DependencyProperty PreviewBrushProperty = PreviewBrushPropertyKey.DependencyProperty;

	public ImageSource PreviewImage => (ImageSource)GetValue(PreviewImageProperty);

	public Brush PreviewBrush => (Brush)GetValue(PreviewBrushProperty);
}
