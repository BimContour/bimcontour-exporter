using System;
using System.Collections.Generic;
using System.Linq;

namespace PdfSharp.Pdf;

internal class ArrayOrSingleItemHelper
{
	private readonly PdfDictionary _dictionary;

	private readonly PdfDictionary.DictionaryElements _elements;

	public ArrayOrSingleItemHelper(PdfDictionary.DictionaryElements elements)
	{
		_elements = elements;
		_dictionary = elements.Owner;
	}

	public void Add(string key, PdfItem value, bool prepend = false)
	{
		PdfItem pdfItem = _elements[key];
		PdfArray pdfArray = pdfItem as PdfArray;
		if (pdfItem == null || (pdfArray != null && pdfArray.Elements.Count == 0))
		{
			_elements[key] = value;
			return;
		}
		if (pdfArray == null)
		{
			pdfArray = new PdfArray(_dictionary._document, pdfItem);
			_elements[key] = pdfArray;
		}
		if (prepend)
		{
			pdfArray.Elements.Insert(0, value);
		}
		else
		{
			pdfArray.Elements.Add(value);
		}
	}

	public IEnumerable<PdfItem> GetAll(string key)
	{
		PdfItem pdfItem = _elements[key];
		if (pdfItem is PdfArray pdfArray)
		{
			foreach (PdfItem element in pdfArray.Elements)
			{
				yield return element;
			}
		}
		else if (pdfItem != null)
		{
			yield return pdfItem;
		}
	}

	private IEnumerable<PdfItem> Get(string key, Func<PdfItem, bool> predicate)
	{
		return GetAll(key).Where(predicate);
	}

	public IEnumerable<T> Get<T>(string key, Func<T, bool> predicate) where T : PdfItem
	{
		return Get(key, (PdfItem x) => x is T arg && predicate(arg)).Cast<T>();
	}

	public IEnumerable<T> Get<T>(string key, object value) where T : PdfItem
	{
		return Get(key, (T x) => x.Equals(value));
	}

	public IEnumerable<T> Get<T>(string key, T value) where T : PdfItem
	{
		return Get(key, (T x) => x.Equals(value));
	}

	public bool Contains<T>(string key, Func<T, bool> predicate) where T : PdfItem
	{
		return Get(key, (PdfItem x) => x is T arg && predicate(arg)).Any();
	}

	public bool Contains<T>(string key, object value) where T : PdfItem
	{
		return Contains(key, (T x) => x.Equals(value));
	}

	public bool Contains<T>(string key, T value) where T : PdfItem
	{
		return Contains(key, (T x) => x.Equals(value));
	}

	private bool Remove(string key, Func<PdfItem, bool> predicate)
	{
		PdfItem pdfItem = _elements[key];
		if (pdfItem == null)
		{
			return false;
		}
		if (pdfItem is PdfArray pdfArray)
		{
			bool result = false;
			PdfArray.ArrayElements elements = pdfArray.Elements;
			for (int i = 0; i < elements.Count; i++)
			{
				PdfItem arg = elements[i];
				if (predicate(arg))
				{
					result = true;
					elements.RemoveAt(i--);
				}
			}
			if (elements.Count == 0)
			{
				_elements.Remove(key);
			}
			else if (elements.Count == 1)
			{
				_elements[key] = elements[0];
			}
			return result;
		}
		if (predicate(pdfItem))
		{
			return _elements.Remove(key);
		}
		return false;
	}

	public bool Remove<T>(string key, Func<T, bool> predicate) where T : PdfItem
	{
		return Remove(key, (PdfItem x) => x is T arg && predicate(arg));
	}

	public bool Remove<T>(string key, object value) where T : PdfItem
	{
		return Remove(key, (T x) => x.Equals(value));
	}

	public bool Remove<T>(string key, T value) where T : PdfItem
	{
		return Remove(key, (T x) => x.Equals(value));
	}
}
