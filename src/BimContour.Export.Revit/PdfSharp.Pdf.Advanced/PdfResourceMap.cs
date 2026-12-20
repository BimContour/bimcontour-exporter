using System.Collections.Generic;

namespace PdfSharp.Pdf.Advanced;

internal class PdfResourceMap : PdfDictionary
{
	public PdfResourceMap()
	{
	}

	public PdfResourceMap(PdfDocument document)
		: base(document)
	{
	}

	protected PdfResourceMap(PdfDictionary dict)
		: base(dict)
	{
	}

	internal void CollectResourceNames(Dictionary<string, object?> usedResourceNames)
	{
		PdfName[] keyNames = Elements.KeyNames;
		for (int i = 0; i < keyNames.Length; i++)
		{
			string key = keyNames[i].ToString();
			if (!usedResourceNames.ContainsKey(key))
			{
				usedResourceNames.Add(key, null);
			}
		}
	}
}
