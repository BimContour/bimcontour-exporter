using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MahApps.Metro.Controls;

internal partial class RevealImage : UserControl
{
	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(RevealImage), new UIPropertyMetadata(""));

	public static readonly DependencyProperty ImageProperty = DependencyProperty.Register("Image", typeof(ImageSource), typeof(RevealImage), new UIPropertyMetadata(null));

	public string Text
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	public ImageSource Image
	{
		get
		{
			return (ImageSource)GetValue(ImageProperty);
		}
		set
		{
			SetValue(ImageProperty, value);
		}
	}

	public RevealImage()
	{
		InitializeComponent();
	}

	private static void TypewriteTextblock(string textToAnimate, TextBlock txt, TimeSpan timeSpan)
	{
		Storyboard storyboard = new Storyboard
		{
			FillBehavior = FillBehavior.HoldEnd
		};
		StringAnimationUsingKeyFrames stringAnimationUsingKeyFrames = new StringAnimationUsingKeyFrames
		{
			Duration = new Duration(timeSpan)
		};
		string text = string.Empty;
		foreach (char c in textToAnimate)
		{
			DiscreteStringKeyFrame discreteStringKeyFrame = new DiscreteStringKeyFrame
			{
				KeyTime = KeyTime.Paced
			};
			text = (discreteStringKeyFrame.Value = text + c);
			stringAnimationUsingKeyFrames.KeyFrames.Add(discreteStringKeyFrame);
		}
		Storyboard.SetTargetName(stringAnimationUsingKeyFrames, txt.Name);
		Storyboard.SetTargetProperty(stringAnimationUsingKeyFrames, new PropertyPath(TextBlock.TextProperty));
		storyboard.Children.Add(stringAnimationUsingKeyFrames);
		storyboard.Begin(txt);
	}

	private void GridMouseEnter(object sender, MouseEventArgs e)
	{
		TypewriteTextblock(Text.ToUpper(), textBlock, TimeSpan.FromSeconds(0.25));
	}
}
