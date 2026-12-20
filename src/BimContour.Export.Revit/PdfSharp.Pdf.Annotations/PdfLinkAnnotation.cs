using System;
using PdfSharp.Drawing;
using PdfSharp.Pdf.Actions;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Internal;

namespace PdfSharp.Pdf.Annotations;

internal sealed class PdfLinkAnnotation : PdfAnnotation
{
	private enum LinkType
	{
		None,
		Document,
		NamedDestination,
		Web,
		File
	}

	internal new class Keys : PdfAnnotation.Keys
	{
		[KeyInfo(KeyType.ArrayOrNameOrString | KeyType.Optional)]
		public const string Dest = "/Dest";

		[KeyInfo("1.2", KeyType.Name | KeyType.Optional)]
		public const string H = "/H";

		[KeyInfo("1.3", KeyType.Dictionary | KeyType.Optional)]
		public const string PA = "/PA";

		private static DictionaryMeta? _meta;

		public static DictionaryMeta Meta => _meta ?? (_meta = KeysBase.CreateMeta(typeof(Keys)));
	}

	private int _destPage;

	private LinkType _linkType;

	private string _url = "";

	private XPoint? _point;

	private PdfAction _action;

	internal override DictionaryMeta Meta => Keys.Meta;

	public PdfLinkAnnotation()
	{
		_linkType = LinkType.None;
		Elements.SetName("/Subtype", "/Link");
	}

	public PdfLinkAnnotation(PdfDocument document)
		: base(document)
	{
		_linkType = LinkType.None;
		Elements.SetName("/Subtype", "/Link");
	}

	public static PdfLinkAnnotation CreateDocumentLink(PdfRectangle rect, int destinationPage, XPoint? point = null)
	{
		if (destinationPage < 1)
		{
			throw new ArgumentException("Invalid destination page in call to CreateDocumentLink: page number is one-based and must be 1 or higher.", "destinationPage");
		}
		return new PdfLinkAnnotation
		{
			_linkType = LinkType.Document,
			Rectangle = rect,
			_destPage = destinationPage,
			_point = point
		};
	}

	public static PdfLinkAnnotation CreateDocumentLink(PdfRectangle rect, string destinationName)
	{
		return new PdfLinkAnnotation
		{
			_linkType = LinkType.NamedDestination,
			Rectangle = rect,
			_action = PdfGoToAction.CreateGoToAction(destinationName)
		};
	}

	public static PdfLinkAnnotation CreateDocumentLink(PdfRectangle rect, string documentPath, string destinationName, bool? newWindow = null)
	{
		return new PdfLinkAnnotation
		{
			_linkType = LinkType.NamedDestination,
			Rectangle = rect,
			_action = PdfRemoteGoToAction.CreateRemoteGoToAction(documentPath, destinationName, newWindow)
		};
	}

	public static PdfLinkAnnotation CreateEmbeddedDocumentLink(PdfRectangle rect, string destinationPath, bool? newWindow = null)
	{
		return new PdfLinkAnnotation
		{
			_linkType = LinkType.NamedDestination,
			Rectangle = rect,
			_action = PdfEmbeddedGoToAction.CreatePdfEmbeddedGoToAction(destinationPath, newWindow)
		};
	}

	public static PdfLinkAnnotation CreateEmbeddedDocumentLink(PdfRectangle rect, string documentPath, string destinationPath, bool? newWindow = null)
	{
		return new PdfLinkAnnotation
		{
			_linkType = LinkType.NamedDestination,
			Rectangle = rect,
			_action = PdfEmbeddedGoToAction.CreatePdfEmbeddedGoToAction(documentPath, destinationPath, newWindow)
		};
	}

	public static PdfLinkAnnotation CreateWebLink(PdfRectangle rect, string url)
	{
		return new PdfLinkAnnotation
		{
			_linkType = LinkType.Web,
			Rectangle = rect,
			_url = url
		};
	}

	public static PdfLinkAnnotation CreateFileLink(PdfRectangle rect, string fileName)
	{
		return new PdfLinkAnnotation
		{
			_linkType = LinkType.File,
			Rectangle = rect,
			_url = fileName
		};
	}

	internal override void WriteObject(PdfWriter writer)
	{
		PdfPage pdfPage = null;
		if (Elements["/BS"] == null)
		{
			Elements["/BS"] = new PdfLiteral("<</Type/Border/W 0>>");
		}
		if (Elements["/Border"] == null)
		{
			Elements["/Border"] = new PdfLiteral("[0 0 0]");
		}
		switch (_linkType)
		{
		case LinkType.Document:
		{
			int num = _destPage;
			if (num > Owner.PageCount)
			{
				num = Owner.PageCount;
			}
			num--;
			pdfPage = Owner.Pages[num];
			if (_point.HasValue)
			{
				Elements["/Dest"] = new PdfLiteral(FormattableString.Invariant($"[{pdfPage.ObjectNumber} 0 R /XYZ {_point.Value.X} {_point.Value.Y} 0]"));
			}
			else
			{
				Elements["/Dest"] = new PdfLiteral(FormattableString.Invariant($"[{pdfPage.ObjectNumber} 0 R /XYZ null null 0]"));
			}
			break;
		}
		case LinkType.NamedDestination:
			Elements["/A"] = _action;
			break;
		case LinkType.Web:
			Elements["/A"] = new PdfLiteral("<</S/URI/URI{0}>>", PdfEncoders.ToStringLiteral(_url, PdfStringEncoding.WinAnsiEncoding, writer.EffectiveSecurityHandler));
			break;
		case LinkType.File:
			Elements["/A"] = new PdfLiteral("<</Type/Action/S/Launch/F<</Type/Filespec/F{0}>> >>", PdfEncoders.ToStringLiteral(_url, PdfStringEncoding.WinAnsiEncoding, writer.EffectiveSecurityHandler));
			break;
		}
		base.WriteObject(writer);
	}
}
