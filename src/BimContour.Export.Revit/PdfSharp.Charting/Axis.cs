using System;
using System.ComponentModel;

namespace PdfSharp.Charting;

internal class Axis : ChartObject
{
	internal AxisTitle? _title;

	internal TickMarkType _majorTickMark;

	internal bool _majorTickMarkInitialized;

	internal TickMarkType _minorTickMark;

	internal bool _minorTickMarkInitialized;

	internal TickLabels? _tickLabels;

	internal LineFormat? _lineFormat;

	internal Gridlines? _majorGridlines;

	internal Gridlines? _minorGridlines;

	public AxisTitle Title => _title ?? (_title = new AxisTitle(this));

	public double MinimumScale { get; set; } = double.NaN;

	public double MaximumScale { get; set; } = double.NaN;

	public double MajorTick { get; set; } = double.NaN;

	public double MinorTick { get; set; } = double.NaN;

	public TickMarkType MajorTickMark
	{
		get
		{
			return _majorTickMark;
		}
		set
		{
			if (!Enum.IsDefined(typeof(TickMarkType), value))
			{
				throw new InvalidEnumArgumentException("value", (int)value, typeof(TickMarkType));
			}
			_majorTickMark = value;
			_majorTickMarkInitialized = true;
		}
	}

	public TickMarkType MinorTickMark
	{
		get
		{
			return _minorTickMark;
		}
		set
		{
			if (!Enum.IsDefined(typeof(TickMarkType), value))
			{
				throw new InvalidEnumArgumentException("value", (int)value, typeof(TickMarkType));
			}
			_minorTickMark = value;
			_minorTickMarkInitialized = true;
		}
	}

	public TickLabels TickLabels => _tickLabels ?? (_tickLabels = new TickLabels(this));

	public LineFormat LineFormat => _lineFormat ?? (_lineFormat = new LineFormat(this));

	public Gridlines MajorGridlines => _majorGridlines ?? (_majorGridlines = new Gridlines(this));

	public Gridlines MinorGridlines => _minorGridlines ?? (_minorGridlines = new Gridlines(this));

	public bool HasMajorGridlines { get; set; }

	public bool HasMinorGridlines { get; set; }

	internal Axis(DocumentObject parent)
		: base(parent)
	{
	}

	public new Axis Clone()
	{
		return (Axis)DeepCopy();
	}

	protected override object DeepCopy()
	{
		Axis axis = (Axis)base.DeepCopy();
		if (axis._title != null)
		{
			axis._title = axis._title.Clone();
			axis._title.Parent = axis;
		}
		if (axis._tickLabels != null)
		{
			axis._tickLabels = axis._tickLabels.Clone();
			axis._tickLabels.Parent = axis;
		}
		if (axis._lineFormat != null)
		{
			axis._lineFormat = axis._lineFormat.Clone();
			axis._lineFormat.Parent = axis;
		}
		if (axis._majorGridlines != null)
		{
			axis._majorGridlines = axis._majorGridlines.Clone();
			axis._majorGridlines.Parent = axis;
		}
		if (axis._minorGridlines != null)
		{
			axis._minorGridlines = axis._minorGridlines.Clone();
			axis._minorGridlines.Parent = axis;
		}
		return axis;
	}
}
