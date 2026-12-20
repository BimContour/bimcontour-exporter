using System;
using System.ComponentModel;
using PdfSharp.Drawing;

namespace PdfSharp.Charting;

internal class Series : ChartObject
{
	internal SeriesElements? _seriesElements;

	internal LineFormat? _lineFormat;

	internal FillFormat? _fillFormat;

	internal MarkerStyle _markerStyle;

	internal bool _markerStyleInitialized;

	internal ChartType _chartType;

	internal DataLabel? _dataLabel;

	public SeriesElements Elements => _seriesElements ?? (_seriesElements = new SeriesElements(this));

	public string Name { get; set; } = "";

	public LineFormat LineFormat => _lineFormat ?? (_lineFormat = new LineFormat(this));

	public FillFormat FillFormat => _fillFormat ?? (_fillFormat = new FillFormat(this));

	public XUnit MarkerSize { get; set; }

	public MarkerStyle MarkerStyle
	{
		get
		{
			return _markerStyle;
		}
		set
		{
			if (!Enum.IsDefined(typeof(MarkerStyle), value))
			{
				throw new InvalidEnumArgumentException("value", (int)value, typeof(MarkerStyle));
			}
			_markerStyle = value;
			_markerStyleInitialized = true;
		}
	}

	public XColor MarkerForegroundColor { get; set; } = XColor.Empty;

	public XColor MarkerBackgroundColor { get; set; } = XColor.Empty;

	public ChartType ChartType
	{
		get
		{
			return _chartType;
		}
		set
		{
			if (!Enum.IsDefined(typeof(ChartType), value))
			{
				throw new InvalidEnumArgumentException("value", (int)value, typeof(ChartType));
			}
			_chartType = value;
		}
	}

	public DataLabel DataLabel => _dataLabel ?? (_dataLabel = new DataLabel(this));

	public bool HasDataLabel { get; set; }

	public int Count => _seriesElements?.Count ?? 0;

	public new Series Clone()
	{
		return (Series)DeepCopy();
	}

	protected override object DeepCopy()
	{
		Series series = (Series)base.DeepCopy();
		if (series._seriesElements != null)
		{
			series._seriesElements = series._seriesElements.Clone();
			series._seriesElements.Parent = series;
		}
		if (series._lineFormat != null)
		{
			series._lineFormat = series._lineFormat.Clone();
			series._lineFormat.Parent = series;
		}
		if (series._fillFormat != null)
		{
			series._fillFormat = series._fillFormat.Clone();
			series._fillFormat.Parent = series;
		}
		if (series._dataLabel != null)
		{
			series._dataLabel = series._dataLabel.Clone();
			series._dataLabel.Parent = series;
		}
		return series;
	}

	public void AddBlank()
	{
		Elements.AddBlank();
	}

	public Point Add(double value)
	{
		return Elements.Add(value);
	}

	public void Add(params double[] values)
	{
		Elements.Add(values);
	}
}
