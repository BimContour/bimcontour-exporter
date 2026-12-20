using System;

namespace PdfSharp.Charting;

internal class SeriesElements : DocumentObjectCollection
{
	public new Point this[int index] => (base[index] as Point) ?? throw new InvalidOperationException("Element is not a Point.");

	internal SeriesElements()
	{
	}

	internal SeriesElements(DocumentObject parent)
		: base(parent)
	{
	}

	public new SeriesElements Clone()
	{
		return (SeriesElements)DeepCopy();
	}

	public void AddBlank()
	{
		base.Add(null);
	}

	public Point Add(double value)
	{
		Point point = new Point(value);
		Add(point);
		return point;
	}

	public void Add(params double[] values)
	{
		foreach (double value in values)
		{
			Add(value);
		}
	}
}
