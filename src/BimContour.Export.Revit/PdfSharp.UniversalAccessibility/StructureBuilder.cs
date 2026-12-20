using System;
using System.Collections.Generic;
using System.Linq;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.Annotations;
using PdfSharp.Pdf.Structure;

namespace PdfSharp.UniversalAccessibility;

internal class StructureBuilder
{
	public class ContentWriter
	{
		private readonly XGraphics _gfx;

		public ContentWriter(XGraphics gfx)
		{
			_gfx = gfx;
		}

		public void Write(string content)
		{
			_gfx.AppendToContentStream(content);
		}
	}

	internal readonly UAManager UaManager;

	private readonly StructureStack _elementStack;

	public PdfStructureElement CurrentStructureElement => _elementStack.MostInnerStructureElement;

	internal int NextMcid { get; set; }

	internal ContentWriter Content => new ContentWriter(UaManager.CurrentGraphics);

	internal StructureBuilder(UAManager uaManager)
	{
		UaManager = uaManager;
		_elementStack = new StructureStack(uaManager);
	}

	public void BeginElement(PdfGroupingElementTag tag)
	{
		BeginGroupingElement(tag.ToString());
	}

	public void BeginGroupingElement(string tag)
	{
		EndMarkedContentsWithId();
		GroupingItem groupingItem = new GroupingItem(CreateStructureElement(tag))
		{
			EndMark = true
		};
		_elementStack.Push(groupingItem);
		groupingItem.BeginItem();
	}

	public void BeginElement(PdfBlockLevelElementTag tag)
	{
		BeginBlockLevelElement(tag.ToString());
	}

	public void BeginBlockLevelElement(string tag)
	{
		EndMarkedContentsWithId();
		BlockLevelItem blockLevelItem = new BlockLevelItem(CreateStructureElement(tag))
		{
			EndMark = true
		};
		_elementStack.Push(blockLevelItem);
		blockLevelItem.BeginItem();
	}

	public void BeginElement(PdfInlineLevelElementTag tag)
	{
		BeginInlineLevelElement(tag.ToString());
	}

	public void BeginInlineLevelElement(string tag)
	{
		EndMarkedContentsWithId();
		InlineLevelItem inlineLevelItem = new InlineLevelItem(CreateStructureElement(tag))
		{
			EndMark = true
		};
		_elementStack.Push(inlineLevelItem);
		inlineLevelItem.BeginItem();
	}

	public void BeginElement(PdfIllustrationElementTag tag, string altText, XRect boundingBox)
	{
		BeginIllustrationElement(tag.ToString(), altText, boundingBox);
	}

	public void BeginIllustrationElement(string tag, string altText, XRect boundingRect)
	{
		EndMarkedContentsWithId();
		IllustrationItem illustrationItem = new IllustrationItem(CreateStructureElement(tag))
		{
			EndMark = true,
			AltText = altText,
			BoundingRect = boundingRect
		};
		_elementStack.Push(illustrationItem);
		illustrationItem.BeginItem();
	}

	public void BeginArtifact()
	{
		EndMarkedContentsWithId();
		ArtifactItem artifactItem = new ArtifactItem
		{
			EndMark = true
		};
		_elementStack.Push(artifactItem);
		artifactItem.BeginItem();
	}

	public void BeginElement(PdfLinkAnnotation linkAnnotation, string altText)
	{
		EndMarkedContentsWithId();
		PdfStructureElement pdfStructureElement = CreateStructureElement(PdfInlineLevelElementTag.Link.ToString());
		InlineLevelItem inlineLevelItem = new InlineLevelItem(pdfStructureElement)
		{
			EndMark = true
		};
		_elementStack.Push(inlineLevelItem);
		inlineLevelItem.BeginItem();
		linkAnnotation.Elements.SetString("/Contents", altText);
		AddAnnotationToStructureElement(pdfStructureElement, linkAnnotation);
	}

	public void End()
	{
		StructureItem? structureItem = _elementStack.Current ?? throw new InvalidOperationException("EndElement without previous user created StructureItem.");
		structureItem.EndItem();
		_elementStack.Pop();
		if (!structureItem.EndMark)
		{
			End();
		}
	}

	public void SetAltText(string altText)
	{
		_elementStack.MostInnerStructureElement.Elements.SetString("/Alt", altText);
	}

	public void SetExpandedText(string expandedText)
	{
		_elementStack.MostInnerStructureElement.Elements.SetString("/E", expandedText);
	}

	public void SetLanguage(string language)
	{
		_elementStack.MostInnerStructureElement.Elements.SetString("/Lang", language);
	}

	public void SetRowSpan(int rowSpan)
	{
		_elementStack.MostInnerStructureElement.TableAttributes.Elements.SetInteger("/RowSpan", rowSpan);
	}

	public void SetColSpan(int colSpan)
	{
		_elementStack.MostInnerStructureElement.TableAttributes.Elements.SetInteger("/ColSpan", colSpan);
	}

	internal void BeginMarkedContentInternal(StructureElementItem steItem)
	{
		if (NextMcid == 0)
		{
			UaManager.BeginTextMode();
		}
		string name = steItem.Element.Elements.GetName("/S");
		MarkedContentItemWithId markedContentItemWithId = new MarkedContentItemWithId(steItem, name, NextMcid);
		_elementStack.Push(markedContentItemWithId);
		markedContentItemWithId.BeginItem();
		AddMarkedContentToStructureElement(steItem.Element, markedContentItemWithId.Mcid);
		NextMcid++;
	}

	public void EndMarkedContentsWithId()
	{
		StructureItem current = _elementStack.Current;
		if (current is MarkedContentItemWithId)
		{
			current.EndItem();
			_elementStack.Pop();
			EndMarkedContentsWithId();
		}
	}

	private PdfStructureElement CreateStructureElement(string tag)
	{
		PdfStructureElement mostInnerStructureElement = _elementStack.MostInnerStructureElement;
		PdfStructureElement pdfStructureElement = UaManager.Owner.Internals.CreateIndirectObject<PdfStructureElement>();
		pdfStructureElement.Elements.SetReference("/P", mostInnerStructureElement);
		pdfStructureElement.Elements.SetName("/S", tag);
		PdfArray pdfArray = mostInnerStructureElement.Elements.GetArray("/K");
		if (pdfArray == null)
		{
			pdfArray = new PdfArray();
			mostInnerStructureElement.Elements.SetObject("/K", pdfArray);
		}
		pdfArray.Elements.Add(pdfStructureElement);
		return pdfStructureElement;
	}

	private void AddMarkedContentToStructureElement(PdfStructureElement ste, int mcid)
	{
		PdfArray pdfArray = ste.Elements.GetArray("/K");
		if (pdfArray == null)
		{
			pdfArray = new PdfArray();
			ste.Elements.SetObject("/K", pdfArray);
		}
		PdfReference reference = ste.Elements.GetReference("/Pg");
		if (reference == null)
		{
			ste.Elements.SetReference("/Pg", UaManager.CurrentPage);
		}
		if (reference == null || reference.Value == UaManager.CurrentPage)
		{
			pdfArray.Elements.Add(new PdfInteger(mcid));
		}
		else
		{
			PdfMarkedContentReference pdfMarkedContentReference = new PdfMarkedContentReference();
			pdfMarkedContentReference.Elements.SetReference("/Pg", UaManager.CurrentPage);
			pdfMarkedContentReference.Elements.SetInteger("/MCID", mcid);
			pdfArray.Elements.Add(pdfMarkedContentReference);
		}
		AddToParentTree(ste, mcid);
	}

	private void AddToParentTree(PdfStructureElement ste, int mcid)
	{
		PdfStructureTreeRoot structureTreeRoot = UaManager.StructureTreeRoot;
		PdfNumberTreeNode pdfNumberTreeNode = structureTreeRoot.Elements.GetDictionary("/ParentTree") as PdfNumberTreeNode;
		PdfArray pdfArray = pdfNumberTreeNode.Elements.GetArray("/Nums");
		if (pdfArray == null)
		{
			pdfArray = new PdfArray();
			pdfNumberTreeNode.Elements.SetObject("/Nums", pdfArray);
		}
		int integer = structureTreeRoot.Elements.GetInteger("/ParentTreeNextKey");
		if (UaManager.CurrentPage.Elements.GetValue("/StructParents") == null)
		{
			UaManager.CurrentPage.Elements.SetInteger("/StructParents", integer);
			structureTreeRoot.Elements.SetInteger("/ParentTreeNextKey", integer + 1);
		}
		PdfInteger structParents = new PdfInteger(UaManager.CurrentPage.Elements.GetInteger("/StructParents"));
		if (!pdfArray.Elements.OfType<PdfInteger>().Any((PdfInteger x) => x.Value == structParents.Value))
		{
			int count = pdfArray.Elements.Count;
			if (count <= 0)
			{
				new PdfInteger(-1);
			}
			else
			{
				_ = pdfArray.Elements[count - 2];
			}
			pdfNumberTreeNode.AddNumber(structParents.Value, new PdfArray());
		}
		List<PdfInteger> source = (from x in pdfArray.Elements.OfType<PdfInteger>()
			where x.Value == structParents.Value
			select x).ToList();
		int index = pdfArray.Elements.IndexOf(source.First()) + 1;
		(pdfArray.Elements[index] as PdfArray).Elements.Add(ste);
	}

	private void AddToParentTree(PdfStructureElement ste, PdfAnnotation annotation)
	{
		PdfStructureTreeRoot structureTreeRoot = UaManager.StructureTreeRoot;
		PdfNumberTreeNode pdfNumberTreeNode = structureTreeRoot.Elements.GetDictionary("/ParentTree") as PdfNumberTreeNode;
		PdfArray pdfArray = pdfNumberTreeNode.Elements.GetArray("/Nums");
		if (pdfArray == null)
		{
			pdfArray = new PdfArray();
			pdfNumberTreeNode.Elements.SetObject("/Nums", pdfArray);
		}
		int integer = structureTreeRoot.Elements.GetInteger("/ParentTreeNextKey");
		if (annotation.Elements.GetValue("/StructParent") == null)
		{
			annotation.Elements.SetInteger("/StructParent", integer);
			structureTreeRoot.Elements.SetInteger("/ParentTreeNextKey", integer + 1);
		}
		PdfInteger structParents = new PdfInteger(annotation.Elements.GetInteger("/StructParent"));
		if (!pdfArray.Elements.OfType<PdfInteger>().Any((PdfInteger x) => x.Value == structParents.Value))
		{
			int count = pdfArray.Elements.Count;
			if (count <= 0)
			{
				new PdfInteger(-1);
			}
			else
			{
				_ = pdfArray.Elements[count - 2];
			}
			pdfNumberTreeNode.AddNumber(structParents.Value, ste);
		}
	}

	private void AddAnnotationToStructureElement(PdfStructureElement ste, PdfAnnotation annotation)
	{
		PdfPage currentPage = UaManager.CurrentPage;
		currentPage.Annotations.Add(annotation);
		if (currentPage.Elements.GetName("/Tabs") != "/S")
		{
			currentPage.Elements.SetName("/Tabs", "/S");
		}
		PdfArray pdfArray = ste.Elements.GetArray("/K");
		if (pdfArray == null)
		{
			pdfArray = new PdfArray();
			ste.Elements.SetObject("/K", pdfArray);
		}
		PdfObjectReference pdfObjectReference = new PdfObjectReference();
		pdfObjectReference.Elements.SetReference("/Obj", annotation);
		pdfObjectReference.Elements.SetReference("/Pg", currentPage);
		pdfArray.Elements.Add(pdfObjectReference);
		AddToParentTree(ste, annotation);
	}

	internal void OnAddPage()
	{
		if (_elementStack.Current is MarkedContentItemWithId)
		{
			EndMarkedContentsWithId();
		}
		NextMcid = 0;
	}

	internal void OnDrawString()
	{
		(_elementStack.Current ?? throw new InvalidOperationException("DrawString issued outside of document structure in PDF/UA document.")).OnDrawString();
	}

	internal void OnDraw()
	{
		(_elementStack.Current ?? throw new InvalidOperationException("Draw method issued outside of document structure in PDF/UA document.")).OnDraw();
	}
}
