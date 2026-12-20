using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using ControlzEx.Windows.Shell;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

internal class ContentControlEx : ContentControl
{
	public static readonly DependencyProperty ContentCharacterCasingProperty;

	public static readonly DependencyProperty RecognizesAccessKeyProperty;

	public CharacterCasing ContentCharacterCasing
	{
		get
		{
			return (CharacterCasing)GetValue(ContentCharacterCasingProperty);
		}
		set
		{
			SetValue(ContentCharacterCasingProperty, value);
		}
	}

	public bool RecognizesAccessKey
	{
		get
		{
			return (bool)GetValue(RecognizesAccessKeyProperty);
		}
		set
		{
			SetValue(RecognizesAccessKeyProperty, BooleanBoxes.Box(value));
		}
	}

	static ContentControlEx()
	{
		ContentCharacterCasingProperty = DependencyProperty.Register("ContentCharacterCasing", typeof(CharacterCasing), typeof(ContentControlEx), new FrameworkPropertyMetadata(CharacterCasing.Normal, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.Inherits), (object value) => CharacterCasing.Normal <= (CharacterCasing)value && (CharacterCasing)value <= CharacterCasing.Upper);
		RecognizesAccessKeyProperty = DependencyProperty.Register("RecognizesAccessKey", typeof(bool), typeof(ContentControlEx), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ContentControlEx), new FrameworkPropertyMetadata(typeof(ContentControlEx)));
	}

	protected override void OnContentChanged(object oldContent, object newContent)
	{
		if (oldContent is IInputElement && oldContent is DependencyObject target)
		{
			BindingOperations.ClearBinding(target, WindowChrome.IsHitTestVisibleInChromeProperty);
		}
		base.OnContentChanged(oldContent, newContent);
		if (newContent is IInputElement && newContent is DependencyObject target2)
		{
			BindingOperations.SetBinding(target2, WindowChrome.IsHitTestVisibleInChromeProperty, new Binding
			{
				Path = new PropertyPath(WindowChrome.IsHitTestVisibleInChromeProperty),
				Source = this
			});
		}
	}
}
