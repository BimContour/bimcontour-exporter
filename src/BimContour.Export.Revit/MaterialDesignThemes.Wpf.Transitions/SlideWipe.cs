using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MaterialDesignThemes.Wpf.Transitions;

internal class SlideWipe : ITransitionWipe
{
	private readonly SineEase _sineEase = new SineEase();

	public SlideDirection Direction { get; set; }

	public TimeSpan Duration { get; set; } = TimeSpan.FromSeconds(0.5);

	public void Wipe(TransitionerSlide fromSlide, TransitionerSlide toSlide, Point origin, IZIndexController zIndexController)
	{
		if (fromSlide == null)
		{
			throw new ArgumentNullException("fromSlide");
		}
		if (toSlide == null)
		{
			throw new ArgumentNullException("toSlide");
		}
		if (zIndexController == null)
		{
			throw new ArgumentNullException("zIndexController");
		}
		KeyTime keyTime = KeyTime.FromTimeSpan(TimeSpan.Zero);
		KeyTime keyTime2 = KeyTime.FromTimeSpan(Duration);
		double num = 0.0;
		double fromEndX = 0.0;
		double num2 = 0.0;
		double toEndX = 0.0;
		double num3 = 0.0;
		double fromEndY = 0.0;
		double num4 = 0.0;
		double toEndY = 0.0;
		if (Direction == SlideDirection.Left)
		{
			fromEndX = 0.0 - fromSlide.ActualWidth;
			num2 = toSlide.ActualWidth;
		}
		else if (Direction == SlideDirection.Right)
		{
			fromEndX = fromSlide.ActualWidth;
			num2 = 0.0 - toSlide.ActualWidth;
		}
		else if (Direction == SlideDirection.Up)
		{
			fromEndY = 0.0 - fromSlide.ActualHeight;
			num4 = toSlide.ActualHeight;
		}
		else if (Direction == SlideDirection.Down)
		{
			fromEndY = fromSlide.ActualHeight;
			num4 = 0.0 - toSlide.ActualHeight;
		}
		TranslateTransform fromTransform = new TranslateTransform(num, num3);
		fromSlide.RenderTransform = fromTransform;
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames();
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(num, keyTime));
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(fromEndX, keyTime2, _sineEase));
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames2 = new DoubleAnimationUsingKeyFrames();
		doubleAnimationUsingKeyFrames2.KeyFrames.Add(new LinearDoubleKeyFrame(num3, keyTime));
		doubleAnimationUsingKeyFrames2.KeyFrames.Add(new EasingDoubleKeyFrame(fromEndY, keyTime2, _sineEase));
		TranslateTransform toTransform = new TranslateTransform(num2, num4);
		toSlide.RenderTransform = toTransform;
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames3 = new DoubleAnimationUsingKeyFrames();
		doubleAnimationUsingKeyFrames3.KeyFrames.Add(new LinearDoubleKeyFrame(num2, keyTime));
		doubleAnimationUsingKeyFrames3.KeyFrames.Add(new EasingDoubleKeyFrame(toEndX, keyTime2, _sineEase));
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames4 = new DoubleAnimationUsingKeyFrames();
		doubleAnimationUsingKeyFrames4.KeyFrames.Add(new LinearDoubleKeyFrame(num4, keyTime));
		doubleAnimationUsingKeyFrames4.KeyFrames.Add(new EasingDoubleKeyFrame(toEndY, keyTime2, _sineEase));
		doubleAnimationUsingKeyFrames.Completed += (object sender, EventArgs args) =>
		{
			fromTransform.BeginAnimation(TranslateTransform.XProperty, null);
			fromTransform.X = fromEndX;
			fromSlide.RenderTransform = null;
		};
		doubleAnimationUsingKeyFrames2.Completed += (object sender, EventArgs args) =>
		{
			fromTransform.BeginAnimation(TranslateTransform.YProperty, null);
			fromTransform.Y = fromEndY;
			fromSlide.RenderTransform = null;
		};
		doubleAnimationUsingKeyFrames3.Completed += (object sender, EventArgs args) =>
		{
			toTransform.BeginAnimation(TranslateTransform.XProperty, null);
			toTransform.X = toEndX;
			toSlide.RenderTransform = null;
		};
		doubleAnimationUsingKeyFrames4.Completed += (object sender, EventArgs args) =>
		{
			toTransform.BeginAnimation(TranslateTransform.YProperty, null);
			toTransform.Y = toEndY;
			toSlide.RenderTransform = null;
		};
		fromTransform.BeginAnimation(TranslateTransform.XProperty, doubleAnimationUsingKeyFrames);
		fromTransform.BeginAnimation(TranslateTransform.YProperty, doubleAnimationUsingKeyFrames2);
		toTransform.BeginAnimation(TranslateTransform.XProperty, doubleAnimationUsingKeyFrames3);
		toTransform.BeginAnimation(TranslateTransform.YProperty, doubleAnimationUsingKeyFrames4);
		zIndexController.Stack(toSlide, fromSlide);
	}
}
