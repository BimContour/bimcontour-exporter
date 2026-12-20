using System;
using System.Collections;
using System.Collections.Generic;
using PdfSharp.Pdf.Content.Objects;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf.Advanced;

internal sealed class PdfContents : PdfArray
{
	private class PdfPageContentEnumerator : IEnumerator<PdfContent>, IEnumerator, IDisposable
	{
		private PdfContent? _currentElement;

		private int _index;

		private readonly PdfContents _contents;

		object IEnumerator.Current => Current;

		public PdfContent Current
		{
			get
			{
				if (_index == -1 || _index >= _contents.Elements.Count)
				{
					throw new InvalidOperationException(PSSR.ListEnumCurrentOutOfRange);
				}
				return _currentElement ?? throw new InvalidOperationException("Current called before MoveNext.");
			}
		}

		internal PdfPageContentEnumerator(PdfContents list)
		{
			_contents = list;
			_index = -1;
		}

		public bool MoveNext()
		{
			if (_index < _contents.Elements.Count - 1)
			{
				_index++;
				_currentElement = (PdfContent)((PdfReference)_contents.Elements[_index]).Value;
				return true;
			}
			_index = _contents.Elements.Count;
			return false;
		}

		public void Reset()
		{
			_currentElement = null;
			_index = -1;
		}

		public void Dispose()
		{
		}
	}

	private bool _modified;

	public PdfContents(PdfDocument document)
		: base(document)
	{
	}

	internal PdfContents(PdfArray array)
		: base(array)
	{
		int count = Elements.Count;
		for (int i = 0; i < count; i++)
		{
			if (Elements[i] is PdfReference pdfReference && pdfReference.Value is PdfDictionary)
			{
				new PdfContent((PdfDictionary)pdfReference.Value);
				continue;
			}
			throw new InvalidOperationException("Unexpected item in a content stream array.");
		}
	}

	public PdfContent AppendContent()
	{
		SetModified();
		PdfContent pdfContent = new PdfContent(Owner);
		Owner.IrefTable.Add(pdfContent);
		Elements.Add(pdfContent.Reference);
		return pdfContent;
	}

	public PdfContent PrependContent()
	{
		SetModified();
		PdfContent pdfContent = new PdfContent(Owner);
		Owner.IrefTable.Add(pdfContent);
		Elements.Insert(0, pdfContent.Reference);
		return pdfContent;
	}

	public PdfContent CreateSingleContent()
	{
		byte[] array = Array.Empty<byte>();
		foreach (PdfReference element in Elements)
		{
			PdfDictionary pdfDictionary = (PdfDictionary)element.Value;
			byte[] array2 = array;
			byte[] unfilteredValue = pdfDictionary.Stream.UnfilteredValue;
			array = new byte[array2.Length + unfilteredValue.Length + 1];
			array2.CopyTo(array, 0);
			array[array2.Length] = 10;
			unfilteredValue.CopyTo(array, array2.Length + 1);
		}
		PdfContent pdfContent = new PdfContent(Owner);
		pdfContent.Stream = new PdfDictionary.PdfStream(array, pdfContent);
		return pdfContent;
	}

	public PdfContent ReplaceContent(CSequence cseq)
	{
		if (cseq == null)
		{
			throw new ArgumentNullException("cseq");
		}
		return ReplaceContent(cseq.ToContent());
	}

	private PdfContent ReplaceContent(byte[] contentBytes)
	{
		PdfContent pdfContent = new PdfContent(Owner);
		pdfContent.CreateStream(contentBytes);
		Owner.IrefTable.Add(pdfContent);
		Elements.Clear();
		Elements.Add(pdfContent.ReferenceNotNull);
		return pdfContent;
	}

	private void SetModified()
	{
		if (_modified)
		{
			return;
		}
		_modified = true;
		int count = Elements.Count;
		if (count == 1)
		{
			((PdfContent)((PdfReference)Elements[0]).Value).PreserveGraphicsState();
		}
		else if (count > 1)
		{
			PdfContent pdfContent = (PdfContent)((PdfReference)Elements[0]).Value;
			if (pdfContent != null && pdfContent.Stream != null)
			{
				int length = pdfContent.Stream.Length;
				byte[] array = new byte[length + 2];
				array[0] = 113;
				array[1] = 10;
				Array.Copy(pdfContent.Stream.Value, 0, array, 2, length);
				pdfContent.Stream.Value = array;
				pdfContent.Elements.SetInteger("/Length", length + 2);
			}
			pdfContent = (PdfContent)((PdfReference)Elements[count - 1]).Value;
			if (pdfContent != null && pdfContent.Stream != null)
			{
				int length = pdfContent.Stream.Length;
				byte[] array = new byte[length + 3];
				Array.Copy(pdfContent.Stream.Value, 0, array, 0, length);
				array[length] = 32;
				array[length + 1] = 81;
				array[length + 2] = 10;
				pdfContent.Stream.Value = array;
				pdfContent.Elements.SetInteger("/Length", length + 3);
			}
		}
	}

	internal override void WriteObject(PdfWriter writer)
	{
		if (Elements.Count == 1)
		{
			Elements[0].WriteObject(writer);
		}
		else
		{
			base.WriteObject(writer);
		}
	}

	public new IEnumerator<PdfContent> GetEnumerator()
	{
		return new PdfPageContentEnumerator(this);
	}
}
