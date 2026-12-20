namespace PdfSharp.Charting;

internal class Chart : DocumentObject
{
	internal ChartType _type;

	internal Font? _font;

	internal Legend? _legend;

	internal Axis? _xAxis;

	internal Axis? _yAxis;

	private Axis? _zAxis;

	internal SeriesCollection? _seriesCollection;

	internal XValues? _xValues;

	internal PlotArea? _plotArea;

	internal DataLabel? _dataLabel;

	public ChartType Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
		}
	}

	public Font Font => _font ?? (_font = new Font(this));

	public Legend Legend => _legend ?? (_legend = new Legend(this));

	public Axis XAxis => _xAxis ?? (_xAxis = new Axis(this));

	public Axis YAxis => _yAxis ?? (_yAxis = new Axis(this));

	public Axis ZAxis => _zAxis ?? (_zAxis = new Axis(this));

	public SeriesCollection SeriesCollection => _seriesCollection ?? (_seriesCollection = new SeriesCollection(this));

	public XValues XValues => _xValues ?? (_xValues = new XValues(this));

	public PlotArea PlotArea => _plotArea ?? (_plotArea = new PlotArea(this));

	public BlankType DisplayBlanksAs { get; set; }

	public DataLabel DataLabel => _dataLabel ?? (_dataLabel = new DataLabel(this));

	public bool HasDataLabel { get; set; }

	public Chart()
	{
	}

	internal Chart(DocumentObject parent)
		: base(parent)
	{
	}

	public Chart(ChartType type)
		: this()
	{
		Type = type;
	}

	public new Chart Clone()
	{
		return (Chart)DeepCopy();
	}

	protected override object DeepCopy()
	{
		Chart chart = (Chart)base.DeepCopy();
		if (chart._xAxis != null)
		{
			chart._xAxis = chart._xAxis.Clone();
			chart._xAxis.Parent = chart;
		}
		if (chart._yAxis != null)
		{
			chart._yAxis = chart._yAxis.Clone();
			chart._yAxis.Parent = chart;
		}
		if (chart._zAxis != null)
		{
			chart._zAxis = chart._zAxis.Clone();
			chart._zAxis.Parent = chart;
		}
		if (chart._seriesCollection != null)
		{
			chart._seriesCollection = chart._seriesCollection.Clone();
			chart._seriesCollection.Parent = chart;
		}
		if (chart._xValues != null)
		{
			chart._xValues = chart._xValues.Clone();
			chart._xValues.Parent = chart;
		}
		if (chart._plotArea != null)
		{
			chart._plotArea = chart._plotArea.Clone();
			chart._plotArea.Parent = chart;
		}
		if (chart._dataLabel != null)
		{
			chart._dataLabel = chart._dataLabel.Clone();
			chart._dataLabel.Parent = chart;
		}
		return chart;
	}

	internal string CheckAxis(Axis axis)
	{
		if (_xAxis != null && axis == _xAxis)
		{
			return "xaxis";
		}
		if (_yAxis != null && axis == _yAxis)
		{
			return "yaxis";
		}
		if (_zAxis != null && axis == _zAxis)
		{
			return "zaxis";
		}
		return "";
	}
}
