using System;
using PdfSharp.Drawing;
using PdfSharp.Events;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.Structure;

namespace PdfSharp.UniversalAccessibility;

internal class UAManager
{
	private StructureBuilder? _sb;

	private readonly PdfDocument _document;

	public PdfStructureTreeRoot StructureTreeRoot { get; set; }

	public PdfStructureElement StructureTreeElementDocument { get; set; }

	public StructureBuilder StructureBuilder => _sb ?? (_sb = new StructureBuilder(this));

	public PdfDocument Owner => _document;

	public PdfPage CurrentPage { get; private set; }

	public XGraphics CurrentGraphics { get; private set; }

	private UAManager(PdfDocument document)
	{
		document._uaManager = this;
		_document = document;
		SetDocumentLanguage("en");
		_document.ViewerPreferences.DisplayDocTitle = true;
		PdfInternals internals = _document.Internals;
		_document.Events.PageAdded += OnPageAdded;
		_document.Events.PageRemoved += OnPageRemoved;
		_document.Events.PageGraphicsCreated += OnPageGraphicsCreated;
		_document.Events.PageGraphicsAction += OnPageGraphicsAction;
		PdfMarkInformation pdfMarkInformation = new PdfMarkInformation();
		internals.AddObject(pdfMarkInformation);
		pdfMarkInformation.Elements.SetBoolean("/Marked", value: true);
		internals.Catalog.Elements.SetReference("/MarkInfo", pdfMarkInformation);
		StructureTreeRoot = new PdfStructureTreeRoot();
		internals.AddObject(StructureTreeRoot);
		internals.Catalog.Elements.SetReference("/StructTreeRoot", StructureTreeRoot);
		PdfNumberTreeNode obj = new PdfNumberTreeNode(isRoot: true);
		_document.Internals.AddObject(obj);
		StructureTreeRoot.Elements.SetReference("/ParentTree", obj);
		StructureTreeElementDocument = new PdfStructureElement(_document);
		_document.Internals.AddObject(StructureTreeElementDocument);
		StructureTreeElementDocument.Elements.SetReference("/P", StructureTreeRoot);
		StructureTreeElementDocument.Elements.SetName("/S", "/Document");
		StructureTreeRoot.Elements.SetReference("/K", StructureTreeElementDocument);
	}

	public static UAManager ForDocument(PdfDocument document)
	{
		return document._uaManager ?? new UAManager(document);
	}

	private void OnPageAdded(object sender, PageEventArgs e)
	{
		if (e.EventType == PageEventType.Moved)
		{
			throw new InvalidOperationException("Cannot handle page moving.");
		}
		if (e.EventType == PageEventType.Imported)
		{
			throw new InvalidOperationException("Cannot handle page import.");
		}
		CurrentPage = e.Page;
		StructureBuilder.OnAddPage();
	}

	private void OnPageRemoved(object sender, PageEventArgs e)
	{
		throw new InvalidOperationException("Cannot handle page removing.");
	}

	private void OnPageGraphicsCreated(object sender, PageGraphicsEventArgs e)
	{
		if (CurrentPage != e.Page)
		{
			throw new InvalidOperationException("Cannot handle XGraphics objects for pages other than the current page.");
		}
		CurrentGraphics = e.Graphics;
	}

	private void OnPageGraphicsAction(object sender, PageGraphicsEventArgs e)
	{
		if (CurrentPage != e.Page)
		{
			throw new InvalidOperationException("Cannot handle XGraphics objects for pages other than the current page.");
		}
		if (CurrentGraphics != e.Graphics)
		{
			throw new InvalidOperationException("Cannot handle XGraphics objects other than the current one.");
		}
		switch (e.ActionType)
		{
		case PageGraphicsActionType.DrawString:
			StructureBuilder.OnDrawString();
			break;
		case PageGraphicsActionType.Draw:
			StructureBuilder.OnDraw();
			break;
		default:
			throw new ArgumentOutOfRangeException("e", "Invalid ActionType.");
		}
	}

	public void SetDocumentLanguage(string lang)
	{
		_document.Internals.Catalog.Language = lang;
	}

	public void BeginTextMode()
	{
		PdfRendererExtensions.BeginTextMode(CurrentGraphics);
	}

	public void BeginGraphicMode()
	{
		PdfRendererExtensions.BeginGraphicMode(CurrentGraphics);
	}

	public bool IsInTextMode()
	{
		return PdfRendererExtensions.IsInTextMode(CurrentGraphics);
	}
}
