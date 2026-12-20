using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace PdfSharp.Pdf.Security;

internal class PdfCryptFilters : PdfDictionary
{
	public PdfCryptFilters()
	{
	}

	internal PdfCryptFilters(PdfDictionary dict)
		: base(dict)
	{
	}

	public PdfCryptFilter? GetCryptFilter(string name)
	{
		string text = PdfName.AddSlash(name);
		PdfItem pdfItem = Elements[text];
		if (pdfItem != null)
		{
			return Convert(pdfItem, text);
		}
		return null;
	}

	public void AddCryptFilter(string name, PdfCryptFilter cryptFilter)
	{
		string key = PdfName.AddSlash(name);
		Elements[key] = cryptFilter;
	}

	public bool RemoveCryptFilter(string name)
	{
		string key = PdfName.AddSlash(name);
		return Elements.Remove(key);
	}

	public IEnumerable<(string Name, PdfCryptFilter CryptFilter)> GetCryptFilters()
	{
		foreach (string key in Elements.Keys)
		{
			PdfItem pdfItem = Elements[key];
			string item = PdfName.RemoveSlash(key);
			PdfCryptFilter item2 = Convert(pdfItem, key);
			yield return (Name: item, CryptFilter: item2);
		}
	}

	public Dictionary<string, PdfCryptFilter> GetCryptFiltersAsDictionary()
	{
		return GetCryptFilters().ToDictionary(((string Name, PdfCryptFilter CryptFilter) entry) => entry.Name, ((string Name, PdfCryptFilter CryptFilter) entry) => entry.CryptFilter);
	}

	public bool IsEmpty()
	{
		return !Elements.Any();
	}

	private PdfCryptFilter Convert(PdfItem pdfItem, string? keyToUpdate = null)
	{
		if (pdfItem is PdfCryptFilter result)
		{
			return result;
		}
		PdfCryptFilter pdfCryptFilter = (PdfCryptFilter)typeof(PdfCryptFilter).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(PdfDictionary) }, null).Invoke(new object[1] { pdfItem });
		if (keyToUpdate != null)
		{
			Elements[keyToUpdate] = pdfCryptFilter;
		}
		return pdfCryptFilter;
	}
}
