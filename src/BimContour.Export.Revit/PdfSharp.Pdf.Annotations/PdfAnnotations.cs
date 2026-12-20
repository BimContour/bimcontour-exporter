using System;
using System.Collections;
using System.Collections.Generic;
using PdfSharp.Diagnostics;
using PdfSharp.Pdf.Advanced;

namespace PdfSharp.Pdf.Annotations;

internal sealed class PdfAnnotations : PdfArray
{
	private class AnnotationsIterator : IEnumerator<PdfItem>, IEnumerator, IDisposable
	{
		private readonly PdfAnnotations _annotations;

		private int _index;

		public PdfItem Current => _annotations[_index];

		object IEnumerator.Current => Current;

		public AnnotationsIterator(PdfAnnotations annotations)
		{
			_annotations = annotations;
			_index = -1;
		}

		public bool MoveNext()
		{
			return ++_index < _annotations.Count;
		}

		public void Reset()
		{
			_index = -1;
		}

		public void Dispose()
		{
		}
	}

	private PdfPage? _page;

	public int Count => Elements.Count;

	public PdfAnnotation this[int index]
	{
		get
		{
			PdfItem pdfItem = Elements[index];
			PdfReference pdfReference;
			PdfDictionary pdfDictionary = (((pdfReference = pdfItem as PdfReference) == null) ? ((PdfDictionary)pdfItem) : ((PdfDictionary)pdfReference.Value));
			PdfAnnotation pdfAnnotation = pdfDictionary as PdfAnnotation;
			if (pdfAnnotation == null)
			{
				pdfAnnotation = new PdfGenericAnnotation(pdfDictionary);
				if (pdfReference == null)
				{
					Elements[index] = pdfAnnotation;
				}
			}
			return pdfAnnotation;
		}
	}

	internal PdfPage Page
	{
		get
		{
			return _page ?? NRT.ThrowOnNull<PdfPage>();
		}
		set
		{
			_page = value;
		}
	}

	internal PdfAnnotations(PdfDocument document)
		: base(document)
	{
	}

	internal PdfAnnotations(PdfArray array)
		: base(array)
	{
	}

	public void Add(PdfAnnotation annotation)
	{
		annotation.Document = Owner;
		Owner.IrefTable.Add(annotation);
		Elements.Add(annotation.ReferenceNotNull);
	}

	public void Remove(PdfAnnotation annotation)
	{
		if (annotation.Owner != Owner)
		{
			throw new InvalidOperationException("The annotation does not belong to this document.");
		}
		Owner.Internals.RemoveObject(annotation);
		Elements.Remove(annotation.ReferenceNotNull);
	}

	public void Clear()
	{
		for (int num = Count - 1; num >= 0; num--)
		{
			Page.Annotations.Remove(Page.Annotations[num]);
		}
	}

	internal static void FixImportedAnnotation(PdfPage page)
	{
		PdfArray array = page.Elements.GetArray("/Annots");
		if (array == null)
		{
			return;
		}
		int count = array.Elements.Count;
		for (int i = 0; i < count; i++)
		{
			PdfDictionary dictionary = array.Elements.GetDictionary(i);
			if (dictionary != null && dictionary.Elements.ContainsKey("/P"))
			{
				dictionary.Elements["/P"] = page.Reference;
			}
		}
	}

	public override IEnumerator<PdfItem> GetEnumerator()
	{
		return new AnnotationsIterator(this);
	}
}
