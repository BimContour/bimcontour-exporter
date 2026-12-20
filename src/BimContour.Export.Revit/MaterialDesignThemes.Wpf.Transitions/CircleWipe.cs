using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MaterialDesignThemes.Wpf.Transitions;

internal class CircleWipe : ITransitionWipe
{
	private KeyTime startKeyTime;

	private KeyTime midKeyTime;

	private KeyTime endKeyTime;

	public CircleWipe()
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
		double num = Math.Max(1.0 - origin.X, 1.0 * origin.X);
		double num2 = Math.Max(1.0 - origin.Y, 1.0 * origin.Y);
		double num3 = Math.Sqrt(Math.Pow(toSlide.ActualWidth * num, 2.0) + Math.Pow(toSlide.ActualHeight * num2, 2.0));
		ScaleTransform scaleTransform = new ScaleTransform(0.0, 0.0);
		TranslateTransform value = new TranslateTransform(toSlide.ActualWidth * origin.X, toSlide.ActualHeight * origin.Y);
		TransformGroup transformGroup = new TransformGroup();
		transformGroup.Children.Add(scaleTransform);
		transformGroup.Children.Add(value);
		EllipseGeometry value2 = new EllipseGeometry
		{
			RadiusX = num3,
			RadiusY = num3,
			Transform = transformGroup
		};
		toSlide.SetCurrentValue(UIElement.ClipProperty, value2);
		zIndexController.Stack(toSlide, fromSlide);
		DoubleAnimationUsingKeyFrames animation = SetupOpacityAnimation(fromSlide);
		fromSlide.BeginAnimation(UIElement.OpacityProperty, animation);
		DoubleAnimationUsingKeyFrames animation2 = SetupScaleAnimation(fromSlide, toSlide);
		scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation2);
		scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation2);
	}

	private DoubleAnimationUsingKeyFrames SetupScaleAnimation(TransitionerSlide fromSlide, TransitionerSlide toSlide)
	{
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames();
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, startKeyTime));
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(1.0, endKeyTime));
		doubleAnimationUsingKeyFrames.Completed += (object sender, EventArgs args) =>
		{
			toSlide.SetCurrentValue(UIElement.ClipProperty, null);
			fromSlide.BeginAnimation(UIElement.OpacityProperty, null);
		};
		return doubleAnimationUsingKeyFrames;
	}

	private DoubleAnimationUsingKeyFrames SetupOpacityAnimation(TransitionerSlide fromSlide)
	{
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = GenerateThreeStepAnimation();
		doubleAnimationUsingKeyFrames.Completed += (object sender, EventArgs args) =>
		{
			fromSlide.BeginAnimation(UIElement.OpacityProperty, null);
		};
		return doubleAnimationUsingKeyFrames;
	}

	private DoubleAnimationUsingKeyFrames GenerateThreeStepAnimation()
	{
		return new DoubleAnimationUsingKeyFrames
		{
			KeyFrames = 
			{
				(DoubleKeyFrame)new EasingDoubleKeyFrame(1.0, startKeyTime),
				(DoubleKeyFrame)new EasingDoubleKeyFrame(1.0, midKeyTime),
				(DoubleKeyFrame)new EasingDoubleKeyFrame(0.0, endKeyTime)
			}
		};
	}
}
