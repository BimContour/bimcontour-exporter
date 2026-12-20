using System.Collections.Generic;

namespace PdfSharp.Pdf.AcroForms;

internal abstract class PdfButtonField : PdfAcroField
{
	public new class Keys : PdfAcroField.Keys
	{
	}

	protected PdfButtonField(PdfDocument document)
		: base(document)
	{
	}

	protected PdfButtonField(PdfDictionary dict)
		: base(dict)
	{
	}

	protected string GetNonOffValue()
	{
		if (Elements["/AP"] is PdfDictionary pdfDictionary && pdfDictionary.Elements["/N"] is PdfDictionary pdfDictionary2)
		{
			foreach (string key in pdfDictionary2.Elements.Keys)
			{
				if (key != "/Off")
				{
					return key;
				}
			}
		}
		return null;
	}

	internal override void GetDescendantNames(ref List<string> names, string? partialName)
	{
		string text = Elements.GetString("/T");
		if (text == "")
		{
			text = "???";
		}
		if (text.Length > 0)
		{
			if (!string.IsNullOrEmpty(partialName))
			{
				names.Add(partialName + "." + text);
			}
			else
			{
				names.Add(text);
			}
		}
	}
}
