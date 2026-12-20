using System;
using System.ComponentModel;

namespace PdfSharp.Charting;

internal class Legend : ChartObject
{
	internal LineFormat? _lineFormat;

	internal Font? _font;

	internal DockingType _docking;

	public LineFormat LineFormat => _lineFormat ?? (_lineFormat = new LineFormat(this));

	public Font Font => _font ?? (_font = new Font(this));

	public DockingType Docking
	{
		get
		{
			return _docking;
		}
		set
		{
			if (!Enum.IsDefined(typeof(DockingType), value))
			{
				throw new InvalidEnumArgumentException("value", (int)value, typeof(DockingType));
			}
			_docking = value;
		}
	}

	public Legend()
	{
	}

	internal Legend(DocumentObject parent)
		: base(parent)
	{
	}

	public new Legend Clone()
	{
		return (Legend)DeepCopy();
	}

	protected override object DeepCopy()
	{
		Legend legend = (Legend)base.DeepCopy();
		if (legend._lineFormat != null)
		{
			legend._lineFormat = legend._lineFormat.Clone();
			legend._lineFormat.Parent = legend;
		}
		if (legend._font != null)
		{
			legend._font = legend._font.Clone();
			legend._font.Parent = legend;
		}
		return legend;
	}
}
