using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace MaterialDesignThemes.Wpf.Transitions;

internal class FadeWipe : ITransitionWipe
{
	private readonly SineEase _sineEase = new SineEase();

	private readonly KeyTime zeroKeyTime = KeyTime.FromTimeSpan(TimeSpan.Zero);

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
		KeyTime keyTime = KeyTime.FromTimeSpan(TimeSpan.FromSeconds(Duration.TotalSeconds / 2.0));
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames();
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, zeroKeyTime));
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, keyTime, _sineEase));
		DoubleAnimationUsingKeyFrames toAnimation = new DoubleAnimationUsingKeyFrames();
		toAnimation.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, zeroKeyTime));
		toAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(1.0, keyTime, _sineEase));
		fromSlide.Opacity = 1.0;
		toSlide.Opacity = 0.0;
		toAnimation.Completed += (object sender, EventArgs args) =>
		{
			toSlide.BeginAnimation(UIElement.OpacityProperty, null);
		};
		doubleAnimationUsingKeyFrames.Completed += (object sender, EventArgs args) =>
		{
			fromSlide.BeginAnimation(UIElement.OpacityProperty, null);
			toSlide.BeginAnimation(UIElement.OpacityProperty, toAnimation);
		};
		fromSlide.BeginAnimation(UIElement.OpacityProperty, doubleAnimationUsingKeyFrames);
		zIndexController.Stack(toSlide, fromSlide);
	}
}
