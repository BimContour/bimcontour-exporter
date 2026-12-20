using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MaterialDesignThemes.Wpf.Transitions;

internal class TransitionEffect : TransitionEffectBase
{
	public TransitionEffectKind Kind { get; set; }

	public TimeSpan OffsetTime { get; set; } = TimeSpan.Zero;

	public TimeSpan Duration { get; set; } = TimeSpan.FromMilliseconds(400.0);

	public TransitionEffect()
	{
	}

	public TransitionEffect(TransitionEffectKind kind)
	{
		Kind = kind;
	}

	public TransitionEffect(TransitionEffectKind kind, TimeSpan duration)
	{
		Kind = kind;
		Duration = duration;
	}

	public override Timeline? Build<TSubject>(TSubject effectSubject)
	{
		if (effectSubject == null)
		{
			throw new ArgumentNullException("effectSubject");
		}
		Timeline timeline = null;
		DependencyProperty parameter = null;
		DependencyObject dependencyObject = null;
		string text = null;
		switch (Kind)
		{
		case TransitionEffectKind.ExpandIn:
			return CreateExpandIn(effectSubject);
		case TransitionEffectKind.SlideInFromLeft:
			timeline = CreateSlide(-300.0, 0.0, effectSubject.Offset);
			parameter = TranslateTransform.XProperty;
			text = effectSubject.TranslateTransformName;
			break;
		case TransitionEffectKind.SlideInFromTop:
			timeline = CreateSlide(-300.0, 0.0, effectSubject.Offset);
			parameter = TranslateTransform.YProperty;
			text = effectSubject.TranslateTransformName;
			break;
		case TransitionEffectKind.SlideInFromRight:
			timeline = CreateSlide(300.0, 0.0, effectSubject.Offset);
			parameter = TranslateTransform.XProperty;
			text = effectSubject.TranslateTransformName;
			break;
		case TransitionEffectKind.SlideInFromBottom:
			timeline = CreateSlide(300.0, 0.0, effectSubject.Offset);
			parameter = TranslateTransform.YProperty;
			text = effectSubject.TranslateTransformName;
			break;
		case TransitionEffectKind.FadeIn:
			timeline = CreateFadeIn(effectSubject.Offset);
			parameter = UIElement.OpacityProperty;
			dependencyObject = effectSubject;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case TransitionEffectKind.None:
			break;
		}
		if (timeline == null || (dependencyObject == null && text == null))
		{
			return null;
		}
		timeline.Duration = Duration + effectSubject.Offset;
		if (dependencyObject != null)
		{
			Storyboard.SetTarget(timeline, dependencyObject);
		}
		if (text != null)
		{
			Storyboard.SetTargetName(timeline, text);
		}
		Storyboard.SetTargetProperty(timeline, new PropertyPath(parameter));
		return timeline;
	}

	private Timeline CreateFadeIn(TimeSpan initialOffset)
	{
		return CreateSlide(0.0, 1.0, initialOffset);
	}

	private Timeline CreateSlide(double from, double to, TimeSpan initialOffset)
	{
		DiscreteDoubleKeyFrame keyFrame = new DiscreteDoubleKeyFrame(from);
		DiscreteDoubleKeyFrame keyFrame2 = new DiscreteDoubleKeyFrame(from, initialOffset + OffsetTime);
		EasingDoubleKeyFrame keyFrame3 = new EasingDoubleKeyFrame(to, initialOffset + OffsetTime + Duration)
		{
			EasingFunction = new SineEase()
		};
		return new DoubleAnimationUsingKeyFrames
		{
			KeyFrames = 
			{
				(DoubleKeyFrame)keyFrame,
				(DoubleKeyFrame)keyFrame2,
				(DoubleKeyFrame)keyFrame3
			}
		};
	}

	private Timeline CreateExpandIn(ITransitionEffectSubject effectSubject)
	{
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames();
		DiscreteDoubleKeyFrame keyFrame = new DiscreteDoubleKeyFrame(0.0);
		DiscreteDoubleKeyFrame keyFrame2 = new DiscreteDoubleKeyFrame(0.5, effectSubject.Offset + OffsetTime);
		EasingDoubleKeyFrame keyFrame3 = new EasingDoubleKeyFrame(1.0, effectSubject.Offset + OffsetTime + Duration)
		{
			EasingFunction = new SineEase()
		};
		doubleAnimationUsingKeyFrames.KeyFrames.Add(keyFrame);
		doubleAnimationUsingKeyFrames.KeyFrames.Add(keyFrame2);
		doubleAnimationUsingKeyFrames.KeyFrames.Add(keyFrame3);
		Storyboard.SetTargetName(doubleAnimationUsingKeyFrames, effectSubject.ScaleTransformName);
		Storyboard.SetTargetProperty(doubleAnimationUsingKeyFrames, new PropertyPath(ScaleTransform.ScaleXProperty));
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames2 = doubleAnimationUsingKeyFrames.Clone();
		Storyboard.SetTargetName(doubleAnimationUsingKeyFrames2, effectSubject.ScaleTransformName);
		Storyboard.SetTargetProperty(doubleAnimationUsingKeyFrames2, new PropertyPath(ScaleTransform.ScaleYProperty));
		return new ParallelTimeline
		{
			Children = 
			{
				(Timeline)doubleAnimationUsingKeyFrames,
				(Timeline)doubleAnimationUsingKeyFrames2
			}
		};
	}
}
