using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;

namespace MahApps.Metro.Controls;

internal class DataGridNumericUpDownColumn : DataGridBoundColumn
{
	private static Style _defaultEditingElementStyle;

	private static Style _defaultElementStyle;

	public static readonly DependencyProperty StringFormatProperty;

	public static readonly DependencyProperty CultureProperty;

	public static readonly DependencyProperty TextAlignmentProperty;

	public static readonly DependencyProperty MinimumProperty;

	public static readonly DependencyProperty MaximumProperty;

	public static readonly DependencyProperty NumericInputModeProperty;

	public static readonly DependencyProperty DecimalPointCorrectionProperty;

	public static readonly DependencyProperty IntervalProperty;

	public static readonly DependencyProperty DelayProperty;

	public static readonly DependencyProperty SpeedupProperty;

	public static readonly DependencyProperty SnapToMultipleOfIntervalProperty;

	public static readonly DependencyProperty InterceptArrowKeysProperty;

	public static readonly DependencyProperty InterceptManualEnterProperty;

	public static readonly DependencyProperty InterceptMouseWheelProperty;

	public static readonly DependencyProperty TrackMouseWheelWhenMouseOverProperty;

	public static readonly DependencyProperty HideUpDownButtonsProperty;

	public static readonly DependencyProperty SwitchUpDownButtonsProperty;

	public static readonly DependencyProperty ButtonsAlignmentProperty;

	public static readonly DependencyProperty UpDownButtonsWidthProperty;

	public static readonly DependencyProperty FontFamilyProperty;

	public static readonly DependencyProperty FontSizeProperty;

	public static readonly DependencyProperty FontStyleProperty;

	public static readonly DependencyProperty FontWeightProperty;

	public static readonly DependencyProperty ForegroundProperty;

	public static Style DefaultEditingElementStyle
	{
		get
		{
			if (_defaultEditingElementStyle == null)
			{
				Style style = new Style(typeof(NumericUpDown));
				style.Setters.Add(new Setter(ScrollViewer.HorizontalScrollBarVisibilityProperty, ScrollBarVisibility.Disabled));
				style.Setters.Add(new Setter(ScrollViewer.VerticalScrollBarVisibilityProperty, ScrollBarVisibility.Disabled));
				style.Setters.Add(new Setter(ControlsHelper.DisabledVisualElementVisibilityProperty, Visibility.Collapsed));
				style.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(0.0)));
				style.Setters.Add(new Setter(NumericUpDown.HideUpDownButtonsProperty, false));
				style.Setters.Add(new Setter(FrameworkElement.MinHeightProperty, 0.0));
				style.Setters.Add(new Setter(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Top));
				style.Setters.Add(new Setter(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center));
				style.Setters.Add(new Setter(ControlsHelper.CornerRadiusProperty, new CornerRadius(0.0)));
				style.Seal();
				_defaultEditingElementStyle = style;
			}
			return _defaultEditingElementStyle;
		}
	}

	public static Style DefaultElementStyle
	{
		get
		{
			if (_defaultElementStyle == null)
			{
				Style style = new Style(typeof(NumericUpDown));
				style.Setters.Add(new Setter(ScrollViewer.HorizontalScrollBarVisibilityProperty, ScrollBarVisibility.Disabled));
				style.Setters.Add(new Setter(ScrollViewer.VerticalScrollBarVisibilityProperty, ScrollBarVisibility.Disabled));
				style.Setters.Add(new Setter(ControlsHelper.DisabledVisualElementVisibilityProperty, Visibility.Collapsed));
				style.Setters.Add(new Setter(UIElement.IsHitTestVisibleProperty, false));
				style.Setters.Add(new Setter(UIElement.FocusableProperty, false));
				style.Setters.Add(new Setter(Control.BackgroundProperty, Brushes.Transparent));
				style.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(0.0)));
				style.Setters.Add(new Setter(NumericUpDown.HideUpDownButtonsProperty, true));
				style.Setters.Add(new Setter(FrameworkElement.MinHeightProperty, 0.0));
				style.Setters.Add(new Setter(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Top));
				style.Setters.Add(new Setter(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center));
				style.Setters.Add(new Setter(ControlsHelper.CornerRadiusProperty, new CornerRadius(0.0)));
				style.Seal();
				_defaultElementStyle = style;
			}
			return _defaultElementStyle;
		}
	}

	public string StringFormat
	{
		get
		{
			return (string)GetValue(StringFormatProperty);
		}
		set
		{
			SetValue(StringFormatProperty, value);
		}
	}

	public CultureInfo Culture
	{
		get
		{
			return (CultureInfo)GetValue(CultureProperty);
		}
		set
		{
			SetValue(CultureProperty, value);
		}
	}

	public TextAlignment TextAlignment
	{
		get
		{
			return (TextAlignment)GetValue(TextAlignmentProperty);
		}
		set
		{
			SetValue(TextAlignmentProperty, value);
		}
	}

	public double Minimum
	{
		get
		{
			return (double)GetValue(MinimumProperty);
		}
		set
		{
			SetValue(MinimumProperty, value);
		}
	}

	public double Maximum
	{
		get
		{
			return (double)GetValue(MaximumProperty);
		}
		set
		{
			SetValue(MaximumProperty, value);
		}
	}

	public NumericInput NumericInputMode
	{
		get
		{
			return (NumericInput)GetValue(NumericInputModeProperty);
		}
		set
		{
			SetValue(NumericInputModeProperty, value);
		}
	}

	public DecimalPointCorrectionMode DecimalPointCorrection
	{
		get
		{
			return (DecimalPointCorrectionMode)GetValue(DecimalPointCorrectionProperty);
		}
		set
		{
			SetValue(DecimalPointCorrectionProperty, value);
		}
	}

	public double Interval
	{
		get
		{
			return (double)GetValue(IntervalProperty);
		}
		set
		{
			SetValue(IntervalProperty, value);
		}
	}

	public int Delay
	{
		get
		{
			return (int)GetValue(DelayProperty);
		}
		set
		{
			SetValue(DelayProperty, value);
		}
	}

	public bool Speedup
	{
		get
		{
			return (bool)GetValue(SpeedupProperty);
		}
		set
		{
			SetValue(SpeedupProperty, value);
		}
	}

	public bool SnapToMultipleOfInterval
	{
		get
		{
			return (bool)GetValue(SnapToMultipleOfIntervalProperty);
		}
		set
		{
			SetValue(SnapToMultipleOfIntervalProperty, value);
		}
	}

	public bool InterceptArrowKeys
	{
		get
		{
			return (bool)GetValue(InterceptArrowKeysProperty);
		}
		set
		{
			SetValue(InterceptArrowKeysProperty, value);
		}
	}

	public bool InterceptManualEnter
	{
		get
		{
			return (bool)GetValue(InterceptManualEnterProperty);
		}
		set
		{
			SetValue(InterceptManualEnterProperty, value);
		}
	}

	public bool InterceptMouseWheel
	{
		get
		{
			return (bool)GetValue(InterceptMouseWheelProperty);
		}
		set
		{
			SetValue(InterceptMouseWheelProperty, value);
		}
	}

	public bool TrackMouseWheelWhenMouseOver
	{
		get
		{
			return (bool)GetValue(TrackMouseWheelWhenMouseOverProperty);
		}
		set
		{
			SetValue(TrackMouseWheelWhenMouseOverProperty, value);
		}
	}

	public bool HideUpDownButtons
	{
		get
		{
			return (bool)GetValue(HideUpDownButtonsProperty);
		}
		set
		{
			SetValue(HideUpDownButtonsProperty, value);
		}
	}

	public bool SwitchUpDownButtons
	{
		get
		{
			return (bool)GetValue(SwitchUpDownButtonsProperty);
		}
		set
		{
			SetValue(SwitchUpDownButtonsProperty, value);
		}
	}

	public ButtonsAlignment ButtonsAlignment
	{
		get
		{
			return (ButtonsAlignment)GetValue(ButtonsAlignmentProperty);
		}
		set
		{
			SetValue(ButtonsAlignmentProperty, value);
		}
	}

	public double UpDownButtonsWidth
	{
		get
		{
			return (double)GetValue(UpDownButtonsWidthProperty);
		}
		set
		{
			SetValue(UpDownButtonsWidthProperty, value);
		}
	}

	public FontFamily FontFamily
	{
		get
		{
			return (FontFamily)GetValue(FontFamilyProperty);
		}
		set
		{
			SetValue(FontFamilyProperty, value);
		}
	}

	[TypeConverter(typeof(FontSizeConverter))]
	[Localizability(LocalizationCategory.None)]
	public double FontSize
	{
		get
		{
			return (double)GetValue(FontSizeProperty);
		}
		set
		{
			SetValue(FontSizeProperty, value);
		}
	}

	public FontStyle FontStyle
	{
		get
		{
			return (FontStyle)GetValue(FontStyleProperty);
		}
		set
		{
			SetValue(FontStyleProperty, value);
		}
	}

	public FontWeight FontWeight
	{
		get
		{
			return (FontWeight)GetValue(FontWeightProperty);
		}
		set
		{
			SetValue(FontWeightProperty, value);
		}
	}

	public Brush Foreground
	{
		get
		{
			return (Brush)GetValue(ForegroundProperty);
		}
		set
		{
			SetValue(ForegroundProperty, value);
		}
	}

	static DataGridNumericUpDownColumn()
	{
		StringFormatProperty = NumericUpDown.StringFormatProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((string)NumericUpDown.StringFormatProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		CultureProperty = NumericUpDown.CultureProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((CultureInfo)NumericUpDown.CultureProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		TextAlignmentProperty = NumericUpDown.TextAlignmentProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((TextAlignment)NumericUpDown.TextAlignmentProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		MinimumProperty = NumericUpDown.MinimumProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((double)NumericUpDown.MinimumProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		MaximumProperty = NumericUpDown.MaximumProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((double)NumericUpDown.MaximumProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		NumericInputModeProperty = NumericUpDown.NumericInputModeProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((NumericInput)NumericUpDown.NumericInputModeProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		DecimalPointCorrectionProperty = DependencyProperty.Register("DecimalPointCorrection", typeof(DecimalPointCorrectionMode), typeof(DataGridNumericUpDownColumn), new PropertyMetadata(DecimalPointCorrectionMode.Inherits));
		IntervalProperty = NumericUpDown.IntervalProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((double)NumericUpDown.IntervalProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		DelayProperty = NumericUpDown.DelayProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((int)NumericUpDown.DelayProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		SpeedupProperty = NumericUpDown.SpeedupProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((bool)NumericUpDown.SpeedupProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		SnapToMultipleOfIntervalProperty = NumericUpDown.SnapToMultipleOfIntervalProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((bool)NumericUpDown.SnapToMultipleOfIntervalProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		InterceptArrowKeysProperty = NumericUpDown.InterceptArrowKeysProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((bool)NumericUpDown.InterceptArrowKeysProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		InterceptManualEnterProperty = NumericUpDown.InterceptManualEnterProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((bool)NumericUpDown.InterceptManualEnterProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		InterceptMouseWheelProperty = NumericUpDown.InterceptMouseWheelProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((bool)NumericUpDown.InterceptMouseWheelProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		TrackMouseWheelWhenMouseOverProperty = NumericUpDown.TrackMouseWheelWhenMouseOverProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((bool)NumericUpDown.TrackMouseWheelWhenMouseOverProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		HideUpDownButtonsProperty = NumericUpDown.HideUpDownButtonsProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((bool)NumericUpDown.HideUpDownButtonsProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		SwitchUpDownButtonsProperty = NumericUpDown.SwitchUpDownButtonsProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((bool)NumericUpDown.SwitchUpDownButtonsProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		ButtonsAlignmentProperty = NumericUpDown.ButtonsAlignmentProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((ButtonsAlignment)NumericUpDown.ButtonsAlignmentProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		UpDownButtonsWidthProperty = NumericUpDown.UpDownButtonsWidthProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata((double)NumericUpDown.UpDownButtonsWidthProperty.DefaultMetadata.DefaultValue, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		FontFamilyProperty = TextElement.FontFamilyProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata(SystemFonts.MessageFontFamily, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		FontSizeProperty = TextElement.FontSizeProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata(SystemFonts.MessageFontSize, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		FontStyleProperty = TextElement.FontStyleProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata(SystemFonts.MessageFontStyle, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		FontWeightProperty = TextElement.FontWeightProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata(SystemFonts.MessageFontWeight, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		ForegroundProperty = TextElement.ForegroundProperty.AddOwner(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata(SystemColors.ControlTextBrush, FrameworkPropertyMetadataOptions.Inherits, NotifyPropertyChangeForRefreshContent));
		DataGridBoundColumn.ElementStyleProperty.OverrideMetadata(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata(DefaultElementStyle));
		DataGridBoundColumn.EditingElementStyleProperty.OverrideMetadata(typeof(DataGridNumericUpDownColumn), new FrameworkPropertyMetadata(DefaultEditingElementStyle));
	}

	private static void ApplyBinding(BindingBase binding, DependencyObject target, DependencyProperty property)
	{
		if (binding != null)
		{
			BindingOperations.SetBinding(target, property, binding);
		}
		else
		{
			BindingOperations.ClearBinding(target, property);
		}
	}

	private void ApplyStyle(bool isEditing, bool defaultToElementStyle, FrameworkElement element)
	{
		Style style = PickStyle(isEditing, defaultToElementStyle);
		if (style != null)
		{
			element.Style = style;
		}
	}

	protected override FrameworkElement GenerateEditingElement(DataGridCell cell, object dataItem)
	{
		return GenerateNumericUpDown(isEditing: true, cell);
	}

	protected override FrameworkElement GenerateElement(DataGridCell cell, object dataItem)
	{
		return GenerateNumericUpDown(isEditing: false, cell);
	}

	private NumericUpDown GenerateNumericUpDown(bool isEditing, DataGridCell cell)
	{
		NumericUpDown numericUpDown = (cell?.Content as NumericUpDown) ?? new NumericUpDown();
		SyncColumnProperty(this, numericUpDown, FontFamilyProperty, TextElement.FontFamilyProperty);
		SyncColumnProperty(this, numericUpDown, FontSizeProperty, TextElement.FontSizeProperty);
		SyncColumnProperty(this, numericUpDown, FontStyleProperty, TextElement.FontStyleProperty);
		SyncColumnProperty(this, numericUpDown, FontWeightProperty, TextElement.FontWeightProperty);
		SyncColumnProperty(this, numericUpDown, TextAlignmentProperty, NumericUpDown.TextAlignmentProperty);
		SyncColumnProperty(this, numericUpDown, StringFormatProperty, NumericUpDown.StringFormatProperty);
		SyncColumnProperty(this, numericUpDown, CultureProperty, NumericUpDown.CultureProperty);
		SyncColumnProperty(this, numericUpDown, MinimumProperty, NumericUpDown.MinimumProperty);
		SyncColumnProperty(this, numericUpDown, MaximumProperty, NumericUpDown.MaximumProperty);
		SyncColumnProperty(this, numericUpDown, NumericInputModeProperty, NumericUpDown.NumericInputModeProperty);
		SyncColumnProperty(this, numericUpDown, DecimalPointCorrectionProperty, NumericUpDown.DecimalPointCorrectionProperty);
		SyncColumnProperty(this, numericUpDown, IntervalProperty, NumericUpDown.IntervalProperty);
		SyncColumnProperty(this, numericUpDown, DelayProperty, NumericUpDown.DelayProperty);
		SyncColumnProperty(this, numericUpDown, SpeedupProperty, NumericUpDown.SpeedupProperty);
		SyncColumnProperty(this, numericUpDown, SnapToMultipleOfIntervalProperty, NumericUpDown.SnapToMultipleOfIntervalProperty);
		SyncColumnProperty(this, numericUpDown, InterceptArrowKeysProperty, NumericUpDown.InterceptArrowKeysProperty);
		SyncColumnProperty(this, numericUpDown, InterceptManualEnterProperty, NumericUpDown.InterceptManualEnterProperty);
		SyncColumnProperty(this, numericUpDown, InterceptMouseWheelProperty, NumericUpDown.InterceptMouseWheelProperty);
		SyncColumnProperty(this, numericUpDown, TrackMouseWheelWhenMouseOverProperty, NumericUpDown.TrackMouseWheelWhenMouseOverProperty);
		SyncColumnProperty(this, numericUpDown, HideUpDownButtonsProperty, NumericUpDown.HideUpDownButtonsProperty);
		SyncColumnProperty(this, numericUpDown, SwitchUpDownButtonsProperty, NumericUpDown.SwitchUpDownButtonsProperty);
		SyncColumnProperty(this, numericUpDown, ButtonsAlignmentProperty, NumericUpDown.ButtonsAlignmentProperty);
		SyncColumnProperty(this, numericUpDown, UpDownButtonsWidthProperty, NumericUpDown.UpDownButtonsWidthProperty);
		if (isEditing)
		{
			SyncColumnProperty(this, numericUpDown, ForegroundProperty, TextElement.ForegroundProperty);
		}
		else if (!SyncColumnProperty(this, numericUpDown, ForegroundProperty, TextElement.ForegroundProperty))
		{
			ApplyBinding(new Binding(Control.ForegroundProperty.Name)
			{
				Source = cell,
				Mode = BindingMode.OneWay
			}, numericUpDown, TextElement.ForegroundProperty);
		}
		ApplyStyle(isEditing, defaultToElementStyle: true, numericUpDown);
		ApplyBinding(Binding, numericUpDown, NumericUpDown.ValueProperty);
		numericUpDown.Focusable = isEditing;
		numericUpDown.IsHitTestVisible = isEditing;
		return numericUpDown;
	}

	protected override object PrepareCellForEdit(FrameworkElement editingElement, RoutedEventArgs editingEventArgs)
	{
		if (editingElement is NumericUpDown numericUpDown)
		{
			numericUpDown.Focus();
			numericUpDown.SelectAll();
			return numericUpDown.Value;
		}
		return null;
	}

	internal static bool SyncColumnProperty(DependencyObject column, DependencyObject content, DependencyProperty columnProperty, DependencyProperty contentProperty)
	{
		if (IsDefaultValue(column, columnProperty))
		{
			content.ClearValue(contentProperty);
			return false;
		}
		content.SetValue(contentProperty, column.GetValue(columnProperty));
		return true;
	}

	private static bool IsDefaultValue(DependencyObject d, DependencyProperty dp)
	{
		return DependencyPropertyHelper.GetValueSource(d, dp).BaseValueSource == BaseValueSource.Default;
	}

	private Style PickStyle(bool isEditing, bool defaultToElementStyle)
	{
		Style style = (isEditing ? EditingElementStyle : ElementStyle);
		if ((isEditing & defaultToElementStyle) && style == null)
		{
			style = ElementStyle;
		}
		return style;
	}

	private static void NotifyPropertyChangeForRefreshContent(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((DataGridNumericUpDownColumn)d).NotifyPropertyChanged(e.Property.Name);
	}

	protected override void RefreshCellContent(FrameworkElement element, string propertyName)
	{
		if (((element is DataGridCell dataGridCell) ? dataGridCell.Content : null) is NumericUpDown content)
		{
			switch (propertyName)
			{
			case "FontFamily":
				SyncColumnProperty(this, content, FontFamilyProperty, TextElement.FontFamilyProperty);
				break;
			case "FontSize":
				SyncColumnProperty(this, content, FontSizeProperty, TextElement.FontSizeProperty);
				break;
			case "FontStyle":
				SyncColumnProperty(this, content, FontStyleProperty, TextElement.FontStyleProperty);
				break;
			case "FontWeight":
				SyncColumnProperty(this, content, FontWeightProperty, TextElement.FontWeightProperty);
				break;
			case "TextAlignment":
				SyncColumnProperty(this, content, TextAlignmentProperty, NumericUpDown.TextAlignmentProperty);
				break;
			case "StringFormat":
				SyncColumnProperty(this, content, StringFormatProperty, NumericUpDown.StringFormatProperty);
				break;
			case "Culture":
				SyncColumnProperty(this, content, CultureProperty, NumericUpDown.CultureProperty);
				break;
			case "Minimum":
				SyncColumnProperty(this, content, MinimumProperty, NumericUpDown.MinimumProperty);
				break;
			case "Maximum":
				SyncColumnProperty(this, content, MaximumProperty, NumericUpDown.MaximumProperty);
				break;
			case "NumericInputMode":
				SyncColumnProperty(this, content, NumericInputModeProperty, NumericUpDown.NumericInputModeProperty);
				break;
			case "DecimalPointCorrection":
				SyncColumnProperty(this, content, DecimalPointCorrectionProperty, NumericUpDown.DecimalPointCorrectionProperty);
				break;
			case "Interval":
				SyncColumnProperty(this, content, IntervalProperty, NumericUpDown.IntervalProperty);
				break;
			case "Delay":
				SyncColumnProperty(this, content, DelayProperty, NumericUpDown.DelayProperty);
				break;
			case "Speedup":
				SyncColumnProperty(this, content, SpeedupProperty, NumericUpDown.SpeedupProperty);
				break;
			case "SnapToMultipleOfInterval":
				SyncColumnProperty(this, content, SnapToMultipleOfIntervalProperty, NumericUpDown.SnapToMultipleOfIntervalProperty);
				break;
			case "InterceptArrowKeys":
				SyncColumnProperty(this, content, InterceptArrowKeysProperty, NumericUpDown.InterceptArrowKeysProperty);
				break;
			case "InterceptManualEnter":
				SyncColumnProperty(this, content, InterceptManualEnterProperty, NumericUpDown.InterceptManualEnterProperty);
				break;
			case "InterceptMouseWheel":
				SyncColumnProperty(this, content, InterceptMouseWheelProperty, NumericUpDown.InterceptMouseWheelProperty);
				break;
			case "TrackMouseWheelWhenMouseOver":
				SyncColumnProperty(this, content, TrackMouseWheelWhenMouseOverProperty, NumericUpDown.TrackMouseWheelWhenMouseOverProperty);
				break;
			case "HideUpDownButtons":
				SyncColumnProperty(this, content, HideUpDownButtonsProperty, NumericUpDown.HideUpDownButtonsProperty);
				break;
			case "SwitchUpDownButtons":
				SyncColumnProperty(this, content, SwitchUpDownButtonsProperty, NumericUpDown.SwitchUpDownButtonsProperty);
				break;
			case "ButtonsAlignment":
				SyncColumnProperty(this, content, ButtonsAlignmentProperty, NumericUpDown.ButtonsAlignmentProperty);
				break;
			case "UpDownButtonsWidth":
				SyncColumnProperty(this, content, UpDownButtonsWidthProperty, NumericUpDown.UpDownButtonsWidthProperty);
				break;
			}
		}
		base.RefreshCellContent(element, propertyName);
	}
}
