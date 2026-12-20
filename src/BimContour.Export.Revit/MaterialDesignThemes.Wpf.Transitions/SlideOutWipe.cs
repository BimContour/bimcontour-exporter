using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MaterialDesignThemes.Wpf.Transitions;

internal class SlideOutWipe : ITransitionWipe
{
	private readonly SineEase _sineEase = new SineEase();

	private KeyTime startKeyTime;

	private KeyTime midKeyTime;

	private KeyTime endKeyTime;

	public SlideOutWipe()
	{
		startKeyTime = KeyTime.FromTimeSpan(TimeSpan.Zero);
		midKeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(200.0));
		endKeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(400.0));
	}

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
		ScaleTransform scaleTransform = new ScaleTransform(1.0, 1.0);
		fromSlide.RenderTransform = scaleTransform;
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames();
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(1.0, startKeyTime));
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(0.8, endKeyTime));
		doubleAnimationUsingKeyFrames.Completed += (object sender, EventArgs args) =>
		{
			fromSlide.RenderTransform = null;
		};
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames2 = new DoubleAnimationUsingKeyFrames();
		doubleAnimationUsingKeyFrames2.KeyFrames.Add(new EasingDoubleKeyFrame(1.0, startKeyTime));
		doubleAnimationUsingKeyFrames2.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, endKeyTime));
		doubleAnimationUsingKeyFrames2.Completed += (object sender, EventArgs args) =>
		{
			fromSlide.BeginAnimation(UIElement.OpacityProperty, null);
		};
		TranslateTransform translateTransform = (TranslateTransform)(toSlide.RenderTransform = new TranslateTransform(0.0, toSlide.ActualHeight));
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames3 = new DoubleAnimationUsingKeyFrames();
		doubleAnimationUsingKeyFrames3.KeyFrames.Add(new LinearDoubleKeyFrame(toSlide.ActualHeight, startKeyTime));
		doubleAnimationUsingKeyFrames3.KeyFrames.Add(new EasingDoubleKeyFrame(toSlide.ActualHeight, midKeyTime)
		{
			EasingFunction = _sineEase
		});
		doubleAnimationUsingKeyFrames3.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, endKeyTime)
		{
			EasingFunction = _sineEase
		});
		translateTransform.BeginAnimation(TranslateTransform.YProperty, doubleAnimationUsingKeyFrames3);
		scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, doubleAnimationUsingKeyFrames);
		scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, doubleAnimationUsingKeyFrames);
		fromSlide.BeginAnimation(UIElement.OpacityProperty, doubleAnimationUsingKeyFrames2);
		zIndexController.Stack(toSlide, fromSlide);
	}
}
