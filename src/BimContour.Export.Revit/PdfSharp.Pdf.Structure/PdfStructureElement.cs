using System.Collections.Generic;
using PdfSharp.Pdf.Advanced;

namespace PdfSharp.Pdf.Structure;

internal sealed class PdfStructureElement : PdfDictionary
{
	internal class Keys : KeysBase
	{
		[KeyInfo(KeyType.Name | KeyType.Optional, FixedValue = "StructElem")]
		public const string Type = "/Type";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public const string S = "/S";

		[KeyInfo(KeyType.Dictionary | KeyType.Required)]
		public const string P = "/P";

		[KeyInfo(KeyType.ByteString | KeyType.Optional)]
		public const string ID = "/ID";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional)]
		public const string Pg = "/Pg";

		[KeyInfo(KeyType.Various | KeyType.Optional)]
		public const string K = "/K";

		[KeyInfo(KeyType.Various | KeyType.Optional)]
		public const string A = "/A";

		[KeyInfo(KeyType.Various | KeyType.Optional)]
		public const string C = "/C";

		[KeyInfo(KeyType.TextString | KeyType.Optional)]
		public const string T = "/T";

		[KeyInfo(KeyType.TextString | KeyType.Optional)]
		public const string Lang = "/Lang";

		[KeyInfo(KeyType.TextString | KeyType.Optional)]
		public const string Alt = "/Alt";

		[KeyInfo(KeyType.TextString | KeyType.Optional)]
		public const string E = "/E";

		[KeyInfo(KeyType.TextString | KeyType.Optional)]
		public const string ActualText = "/ActualText";
	}

	public PdfLayoutAttributes LayoutAttributes => GetAttributes<PdfLayoutAttributes>();

	public PdfTableAttributes TableAttributes => GetAttributes<PdfTableAttributes>();

	public PdfStructureElement()
	{
		Elements.SetName("/Type", "/StructElem");
	}

	public PdfStructureElement(PdfDocument document)
		: base(document)
	{
		Elements.SetName("/Type", "/StructElem");
	}

	internal override void PrepareForSave()
	{
		SimplifyKidsArray();
		SimplifyAttributes();
		foreach (PdfDictionary kid in GetKids(Elements))
		{
			kid.PrepareForSave();
		}
	}

	internal static IEnumerable<PdfDictionary> GetKids(DictionaryElements? elements)
	{
		if (elements == null)
		{
			yield break;
		}
		PdfObject pdfObject = elements.GetObject("/K");
		if (pdfObject is PdfArray pdfArray)
		{
			foreach (PdfItem item in pdfArray)
			{
				PdfDictionary pdfDictionary = GetPdfDictionary(item);
				if (pdfDictionary != null)
				{
					yield return pdfDictionary;
				}
			}
		}
		else
		{
			PdfDictionary pdfDictionary2 = GetPdfDictionary(pdfObject);
			if (pdfDictionary2 != null)
			{
				yield return pdfDictionary2;
			}
		}
	}

	private static PdfDictionary? GetPdfDictionary(PdfItem? item)
	{
		if (item is PdfReference pdfReference)
		{
			return pdfReference.Value as PdfDictionary;
		}
		return item as PdfDictionary;
	}

	private void SimplifyKidsArray()
	{
		if (Elements["/K"] is PdfArray pdfArray && pdfArray.Elements.Count == 1)
		{
			PdfItem value = pdfArray.Elements[0];
			Elements["/K"] = value;
		}
	}

	private void SimplifyAttributes()
	{
		PdfItem pdfItem = Elements["/A"];
		if (pdfItem is PdfArray pdfArray)
		{
			for (int i = 0; i < pdfArray.Elements.Count; i++)
			{
				PdfDictionary pdfDictionary = GetPdfDictionary(pdfArray.Elements[i]);
				if (pdfDictionary != null && AttributeDictionaryIsEmpty(pdfDictionary))
				{
					pdfArray.Elements.RemoveAt(i--);
				}
			}
			if (pdfArray.Elements.Count == 1)
			{
				PdfItem value = pdfArray.Elements[0];
				Elements["/A"] = value;
			}
			else if (pdfArray.Elements.Count == 0)
			{
				Elements.Remove("/A");
			}
		}
		else
		{
			PdfDictionary pdfDictionary2 = GetPdfDictionary(pdfItem);
			if (pdfDictionary2 != null && AttributeDictionaryIsEmpty(pdfDictionary2))
			{
				Elements.Remove("/A");
			}
		}
	}

	private bool AttributeDictionaryIsEmpty(PdfDictionary dictionary)
	{
		if (dictionary.Elements.Count == 0)
		{
			return true;
		}
		if (dictionary.Elements.Count == 1 && dictionary.Elements.ContainsKey("/O"))
		{
			return true;
		}
		return false;
	}

	private T GetAttributes<T>() where T : PdfAttributesBase, new()
	{
		PdfItem pdfItem = Elements["/A"];
		PdfArray pdfArray = pdfItem as PdfArray;
		if (pdfArray == null)
		{
			pdfArray = new PdfArray(Owner);
			if (pdfItem != null)
			{
				pdfArray.Elements.Add(pdfItem);
			}
			Elements.SetObject("/A", pdfArray);
		}
		for (int i = 0; i < pdfArray.Elements.Count; i++)
		{
			if (pdfArray.Elements[i] is T result)
			{
				return result;
			}
		}
		T val = new T
		{
			Document = Owner
		};
		pdfArray.Elements.Add(val);
		return val;
	}
}
