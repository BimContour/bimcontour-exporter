using System;
using System.ComponentModel;

namespace PdfSharp.Charting;

internal class DataLabel : DocumentObject
{
	internal Font? _font;

	internal DataLabelPosition _position;

	internal bool _positionInitialized;

	internal DataLabelType _type;

	internal bool _typeInitialized;

	public string Format { get; set; } = "";

	public Font Font => _font ?? (_font = new Font(this));

	public DataLabelPosition Position
	{
		get
		{
			return _position;
		}
		set
		{
			if (!Enum.IsDefined(typeof(DataLabelPosition), value))
			{
				throw new InvalidEnumArgumentException("value", (int)value, typeof(DataLabelPosition));
			}
			_position = value;
			_positionInitialized = true;
		}
	}

	public DataLabelType Type
	{
		get
		{
			return _type;
		}
		set
		{
			if (!Enum.IsDefined(typeof(DataLabelType), value))
			{
				throw new InvalidEnumArgumentException("value", (int)value, typeof(DataLabelType));
			}
			_type = value;
			_typeInitialized = true;
		}
	}

	public DataLabel()
	{
	}

	internal DataLabel(DocumentObject parent)
		: base(parent)
	{
	}

	public new DataLabel Clone()
	{
		return (DataLabel)DeepCopy();
	}

	protected override object DeepCopy()
	{
		DataLabel dataLabel = (DataLabel)base.DeepCopy();
		if (dataLabel._font != null)
		{
			dataLabel._font = dataLabel._font.Clone();
			dataLabel._font.Parent = dataLabel;
		}
		return dataLabel;
	}
}
