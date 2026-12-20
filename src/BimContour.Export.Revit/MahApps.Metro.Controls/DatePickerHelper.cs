using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MahApps.Metro.Controls;

internal static class DatePickerHelper
{
	public static readonly DependencyProperty DropDownButtonContentProperty = DependencyProperty.RegisterAttached("DropDownButtonContent", typeof(object), typeof(DatePickerHelper), new FrameworkPropertyMetadata(null));

	public static readonly DependencyProperty DropDownButtonContentTemplateProperty = DependencyProperty.RegisterAttached("DropDownButtonContentTemplate", typeof(DataTemplate), typeof(DatePickerHelper), new FrameworkPropertyMetadata((object)null));

	public static readonly DependencyProperty DropDownButtonFontFamilyProperty = DependencyProperty.RegisterAttached("DropDownButtonFontFamily", typeof(FontFamily), typeof(DatePickerHelper), new FrameworkPropertyMetadata(SystemFonts.MessageFontFamily, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty DropDownButtonFontSizeProperty = DependencyProperty.RegisterAttached("DropDownButtonFontSize", typeof(double), typeof(DatePickerHelper), new FrameworkPropertyMetadata(SystemFonts.MessageFontSize, FrameworkPropertyMetadataOptions.Inherits));

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	public static object GetDropDownButtonContent(DependencyObject d)
	{
		return d.GetValue(DropDownButtonContentProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	public static void SetDropDownButtonContent(DependencyObject obj, object value)
	{
		obj.SetValue(DropDownButtonContentProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	public static DataTemplate GetDropDownButtonContentTemplate(DependencyObject d)
	{
		return (DataTemplate)d.GetValue(DropDownButtonContentTemplateProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	public static void SetDropDownButtonContentTemplate(DependencyObject obj, DataTemplate value)
	{
		obj.SetValue(DropDownButtonContentTemplateProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	public static FontFamily GetDropDownButtonFontFamily(DependencyObject d)
	{
		return (FontFamily)d.GetValue(DropDownButtonFontFamilyProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	public static void SetDropDownButtonFontFamily(DependencyObject obj, FontFamily value)
	{
		obj.SetValue(DropDownButtonFontFamilyProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	public static double GetDropDownButtonFontSize(DependencyObject d)
	{
		return (double)d.GetValue(DropDownButtonFontSizeProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	public static void SetDropDownButtonFontSize(DependencyObject obj, double value)
	{
		obj.SetValue(DropDownButtonFontSizeProperty, value);
	}
}
