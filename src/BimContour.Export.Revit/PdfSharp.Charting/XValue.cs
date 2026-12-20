using System;

namespace PdfSharp.Charting;

internal class XValue : ChartObject
{
	internal string ValueField;

	public XValue(string value)
	{
		ValueField = value ?? throw new ArgumentNullException("value");
	}

	public new XValue Clone()
	{
		return (XValue)DeepCopy();
	}
}
