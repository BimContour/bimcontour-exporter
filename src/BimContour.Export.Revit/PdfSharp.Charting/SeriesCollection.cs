using System;

namespace PdfSharp.Charting;

internal class SeriesCollection : DocumentObjectCollection
{
	public new Series this[int index] => (base[index] as Series) ?? throw new InvalidOperationException("Element is not a Series.");

	internal SeriesCollection()
	{
	}

	internal SeriesCollection(DocumentObject parent)
		: base(parent)
	{
	}

	public new SeriesCollection Clone()
	{
		return (SeriesCollection)DeepCopy();
	}

	public Series AddSeries()
	{
		Series series = new Series
		{
			_chartType = (((Chart)Parent) ?? throw new InvalidOperationException("SeriesCollection has no parent"))._type
		};
		Add(series);
		return series;
	}
}
