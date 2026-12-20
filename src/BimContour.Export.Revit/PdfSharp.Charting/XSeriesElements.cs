namespace PdfSharp.Charting;

internal class XSeriesElements : DocumentObjectCollection
{
	public new XSeriesElements Clone()
	{
		return (XSeriesElements)base.DeepCopy();
	}

	public void AddBlank()
	{
		base.Add(null);
	}

	public XValue Add(string value)
	{
		XValue xValue = new XValue(value);
		Add(xValue);
		return xValue;
	}

	public void Add(params string[] values)
	{
		foreach (string value in values)
		{
			Add(value);
		}
	}
}
