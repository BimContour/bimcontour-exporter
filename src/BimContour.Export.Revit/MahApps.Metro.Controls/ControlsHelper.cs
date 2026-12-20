using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

internal static class ControlsHelper
{
	public static readonly DependencyProperty DisabledVisualElementVisibilityProperty = DependencyProperty.RegisterAttached("DisabledVisualElementVisibility", typeof(Visibility), typeof(ControlsHelper), new FrameworkPropertyMetadata(Visibility.Visible, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty ContentCharacterCasingProperty = DependencyProperty.RegisterAttached("ContentCharacterCasing", typeof(CharacterCasing), typeof(ControlsHelper), new FrameworkPropertyMetadata(CharacterCasing.Normal, FrameworkPropertyMetadataOptions.AffectsMeasure), (object value) => CharacterCasing.Normal <= (CharacterCasing)value && (CharacterCasing)value <= CharacterCasing.Upper);

	public static readonly DependencyProperty RecognizesAccessKeyProperty = DependencyProperty.RegisterAttached("RecognizesAccessKey", typeof(bool), typeof(ControlsHelper), new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

	public static readonly DependencyProperty FocusBorderBrushProperty = DependencyProperty.RegisterAttached("FocusBorderBrush", typeof(Brush), typeof(ControlsHelper), new FrameworkPropertyMetadata(Brushes.Transparent, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty FocusBorderThicknessProperty = DependencyProperty.RegisterAttached("FocusBorderThickness", typeof(Thickness), typeof(ControlsHelper), new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty MouseOverBorderBrushProperty = DependencyProperty.RegisterAttached("MouseOverBorderBrush", typeof(Brush), typeof(ControlsHelper), new FrameworkPropertyMetadata(Brushes.Transparent, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.RegisterAttached("CornerRadius", typeof(CornerRadius), typeof(ControlsHelper), new FrameworkPropertyMetadata(default(CornerRadius), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.RegisterAttached("IsReadOnly", typeof(bool), typeof(ControlsHelper), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
	[AttachedPropertyBrowsableForType(typeof(PasswordBox))]
	[AttachedPropertyBrowsableForType(typeof(NumericUpDown))]
	public static Visibility GetDisabledVisualElementVisibility(UIElement element)
	{
		return (Visibility)element.GetValue(DisabledVisualElementVisibilityProperty);
	}

	public static void SetDisabledVisualElementVisibility(UIElement element, Visibility value)
	{
		element.SetValue(DisabledVisualElementVisibilityProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ContentControl))]
	[AttachedPropertyBrowsableForType(typeof(DropDownButton))]
	[AttachedPropertyBrowsableForType(typeof(SplitButton))]
	[AttachedPropertyBrowsableForType(typeof(WindowCommands))]
	[AttachedPropertyBrowsableForType(typeof(ColorPalette))]
	public static CharacterCasing GetContentCharacterCasing(UIElement element)
	{
		return (CharacterCasing)element.GetValue(ContentCharacterCasingProperty);
	}

	public static void SetContentCharacterCasing(UIElement element, CharacterCasing value)
	{
		element.SetValue(ContentCharacterCasingProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ContentControl))]
	[AttachedPropertyBrowsableForType(typeof(DropDownButton))]
	[AttachedPropertyBrowsableForType(typeof(SplitButton))]
	public static bool GetRecognizesAccessKey(UIElement element)
	{
		return (bool)element.GetValue(RecognizesAccessKeyProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ContentControl))]
	[AttachedPropertyBrowsableForType(typeof(DropDownButton))]
	[AttachedPropertyBrowsableForType(typeof(SplitButton))]
	public static void SetRecognizesAccessKey(UIElement element, bool value)
	{
		element.SetValue(RecognizesAccessKeyProperty, BooleanBoxes.Box(value));
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBox))]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(ButtonBase))]
	public static Brush GetFocusBorderBrush(DependencyObject obj)
	{
		return (Brush)obj.GetValue(FocusBorderBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBox))]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(ButtonBase))]
	public static void SetFocusBorderBrush(DependencyObject obj, Brush value)
	{
		obj.SetValue(FocusBorderBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBox))]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(ButtonBase))]
	public static Thickness GetFocusBorderThickness(DependencyObject obj)
	{
		return (Thickness)obj.GetValue(FocusBorderThicknessProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBox))]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(ButtonBase))]
	public static void SetFocusBorderThickness(DependencyObject obj, Thickness value)
	{
		obj.SetValue(FocusBorderThicknessProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBox))]
	[AttachedPropertyBrowsableForType(typeof(CheckBox))]
	[AttachedPropertyBrowsableForType(typeof(RadioButton))]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(Tile))]
	public static Brush GetMouseOverBorderBrush(DependencyObject obj)
	{
		return (Brush)obj.GetValue(MouseOverBorderBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBox))]
	[AttachedPropertyBrowsableForType(typeof(CheckBox))]
	[AttachedPropertyBrowsableForType(typeof(RadioButton))]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(Tile))]
	public static void SetMouseOverBorderBrush(DependencyObject obj, Brush value)
	{
		obj.SetValue(MouseOverBorderBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	public static CornerRadius GetCornerRadius(UIElement element)
	{
		return (CornerRadius)element.GetValue(CornerRadiusProperty);
	}

	public static void SetCornerRadius(UIElement element, CornerRadius value)
	{
		element.SetValue(CornerRadiusProperty, value);
	}

	public static bool GetIsReadOnly(UIElement element)
	{
		return (bool)element.GetValue(IsReadOnlyProperty);
	}

	public static void SetIsReadOnly(UIElement element, bool value)
	{
		element.SetValue(IsReadOnlyProperty, BooleanBoxes.Box(value));
	}
}
