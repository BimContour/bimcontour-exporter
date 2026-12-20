using System;

namespace PdfSharp.Charting;

internal class XValues : DocumentObjectCollection
{
	public new XSeries this[int index] => (base[index] as XSeries) ?? throw new InvalidOperationException("Element is not an XSeries.");

	public XValues()
	{
	}

	internal XValues(DocumentObject parent)
		: base(parent)
	{
	}

	public new XValues Clone()
	{
		return (XValues)DeepCopy();
	}

	public XSeries AddXSeries()
	{
		XSeries xSeries = new XSeries();
		Add(xSeries);
		return xSeries;
	}
}
