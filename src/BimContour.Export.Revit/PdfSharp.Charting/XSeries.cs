using System.Collections;

namespace PdfSharp.Charting;

internal class XSeries : ChartObject
{
	private XSeriesElements _xSeriesElements = new XSeriesElements();

	public XValue? this[int index] => _xSeriesElements[index] as XValue;

	public int Count => _xSeriesElements.Count;

	public new XSeries Clone()
	{
		return (XSeries)DeepCopy();
	}

	protected override object DeepCopy()
	{
		XSeries xSeries = (XSeries)base.DeepCopy();
		xSeries._xSeriesElements = xSeries._xSeriesElements.Clone();
		xSeries._xSeriesElements.Parent = xSeries;
		return xSeries;
	}

	public void AddBlank()
	{
		_xSeriesElements.AddBlank();
	}

	public XValue Add(string value)
	{
		return _xSeriesElements.Add(value);
	}

	public void Add(params string[] values)
	{
		_xSeriesElements.Add(values);
	}

	public IEnumerator GetEnumerator()
	{
		return _xSeriesElements.GetEnumerator();
	}
}
