using System;
using System.Collections.Generic;
using PdfSharp.Drawing;

namespace PdfSharp.Pdf.Advanced;

internal sealed class PdfFormXObjectTable(PdfDocument document) : PdfResourceTable(document)
{
	public class Selector
	{
		public string Path { get; }

		public Selector(XForm form)
		{
			Path = form._path.ToLowerInvariant();
		}

		public Selector(PdfPage page)
		{
			PdfDocument owner = page.Owner;
			Path = "*" + owner.Guid.ToString("B");
			Path = Path.ToLowerInvariant();
		}

		public Selector(PdfDocument document)
		{
			Path = "*" + document.Guid.ToString("B");
			Path = Path.ToLowerInvariant();
		}

		public override bool Equals(object? obj)
		{
			if (!(obj is Selector selector))
			{
				return false;
			}
			return Path == selector.Path;
		}

		public override int GetHashCode()
		{
			return Path.GetHashCode();
		}
	}

	private readonly Dictionary<Selector, PdfImportedObjectTable> _forms = new Dictionary<Selector, PdfImportedObjectTable>();

	public PdfFormXObject GetForm(XForm form)
	{
		if (form._pdfForm != null)
		{
			if (form._pdfForm.Owner == Owner)
			{
				return form._pdfForm;
			}
			form._pdfForm = null;
		}
		if (form is XPdfForm xPdfForm)
		{
			Selector key = new Selector(form);
			if (!_forms.TryGetValue(key, out PdfImportedObjectTable value))
			{
				PdfDocument externalDocument = xPdfForm.ExternalDocument;
				value = new PdfImportedObjectTable(Owner, externalDocument);
				_forms[key] = value;
			}
			PdfFormXObject pdfFormXObject = value.GetXObject(xPdfForm.PageNumber);
			if (pdfFormXObject == null)
			{
				pdfFormXObject = new PdfFormXObject(Owner, value, xPdfForm);
				value.SetXObject(xPdfForm.PageNumber, pdfFormXObject);
			}
			return pdfFormXObject;
		}
		form._pdfForm = new PdfFormXObject(Owner, form);
		return form._pdfForm;
	}

	public PdfImportedObjectTable GetImportedObjectTable(PdfPage page)
	{
		Selector key = new Selector(page);
		if (!_forms.TryGetValue(key, out PdfImportedObjectTable value))
		{
			value = new PdfImportedObjectTable(Owner, page.Owner);
			_forms[key] = value;
		}
		return value;
	}

	public PdfImportedObjectTable GetImportedObjectTable(PdfDocument document)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		Selector key = new Selector(document);
		if (!_forms.TryGetValue(key, out PdfImportedObjectTable value))
		{
			value = new PdfImportedObjectTable(Owner, document);
			_forms[key] = value;
		}
		return value;
	}

	public void DetachDocument(PdfDocument.DocumentHandle handle)
	{
		if (handle.IsAlive)
		{
			foreach (Selector key in _forms.Keys)
			{
				PdfImportedObjectTable pdfImportedObjectTable = _forms[key];
				if (pdfImportedObjectTable.ExternalDocument != null && pdfImportedObjectTable.ExternalDocument.Handle == handle)
				{
					_forms.Remove(key);
					break;
				}
			}
		}
		bool flag = true;
		while (flag)
		{
			flag = false;
			foreach (Selector key2 in _forms.Keys)
			{
				if (_forms[key2].ExternalDocument == null)
				{
					_forms.Remove(key2);
					flag = true;
					break;
				}
			}
		}
	}
}
