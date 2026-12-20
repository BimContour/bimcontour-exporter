using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MahApps.Metro.Controls;

internal class MultiFrameImage : Image
{
	public static readonly DependencyProperty MultiFrameImageModeProperty;

	private readonly List<BitmapSource> _frames = new List<BitmapSource>();

	public MultiFrameImageMode MultiFrameImageMode
	{
		get
		{
			return (MultiFrameImageMode)GetValue(MultiFrameImageModeProperty);
		}
		set
		{
			SetValue(MultiFrameImageModeProperty, value);
		}
	}

	static MultiFrameImage()
	{
		MultiFrameImageModeProperty = DependencyProperty.Register("MultiFrameImageMode", typeof(MultiFrameImageMode), typeof(MultiFrameImage), new FrameworkPropertyMetadata(MultiFrameImageMode.ScaleDownLargerFrame, FrameworkPropertyMetadataOptions.AffectsRender));
		Image.SourceProperty.OverrideMetadata(typeof(MultiFrameImage), new FrameworkPropertyMetadata(OnSourceChanged));
	}

	private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MultiFrameImage multiFrameImage = (MultiFrameImage)d;
		multiFrameImage.UpdateFrameList();
	}

	private void UpdateFrameList()
	{
		_frames.Clear();
		if (!(Source is BitmapFrame { Decoder: { } decoder }) || decoder.Frames.Count == 0)
		{
			return;
		}
		_frames.AddRange(from f in decoder.Frames
			group f by f.PixelWidth * f.PixelHeight into g
			orderby g.Key
			select g.OrderByDescending((BitmapFrame f) => f.Format.BitsPerPixel).First());
	}

	protected override void OnRender(DrawingContext dc)
	{
		if (_frames.Count == 0)
		{
			base.OnRender(dc);
			return;
		}
		switch (MultiFrameImageMode)
		{
		case MultiFrameImageMode.ScaleDownLargerFrame:
		{
			double minSize = Math.Max(RenderSize.Width, RenderSize.Height);
			BitmapSource imageSource = _frames.FirstOrDefault((BitmapSource f) => f.Width >= minSize && f.Height >= minSize) ?? _frames.Last();
			dc.DrawImage(imageSource, new Rect(0.0, 0.0, RenderSize.Width, RenderSize.Height));
			break;
		}
		case MultiFrameImageMode.NoScaleSmallerFrame:
		{
			double maxSize = Math.Min(RenderSize.Width, RenderSize.Height);
			BitmapSource bitmapSource = _frames.LastOrDefault((BitmapSource f) => f.Width <= maxSize && f.Height <= maxSize) ?? _frames.First();
			dc.DrawImage(bitmapSource, new Rect((RenderSize.Width - bitmapSource.Width) / 2.0, (RenderSize.Height - bitmapSource.Height) / 2.0, bitmapSource.Width, bitmapSource.Height));
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}
}
