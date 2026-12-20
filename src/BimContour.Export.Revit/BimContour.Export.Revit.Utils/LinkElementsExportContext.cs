using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Services;

namespace BimContour.Export.Revit.Utils;

public class LinkElementsExportContext : IExportContext
{
	private Document _doc;

	private List<ElementId> _docElementIds = new List<ElementId>();

	public Dictionary<string, List<Element>> Elements { get; private set; } = new Dictionary<string, List<Element>>();

	public void Finish()
	{
	}

	public bool IsCanceled()
	{
		return false;
	}

	public RenderNodeAction OnElementBegin(ElementId elementId)
	{
		if (_doc == null)
		{
			return RenderNodeAction.Proceed;
		}
		_docElementIds.Add(elementId);
		return RenderNodeAction.Proceed;
	}

	public void OnElementEnd(ElementId elementId)
	{
	}

	public RenderNodeAction OnFaceBegin(FaceNode node)
	{
		return RenderNodeAction.Skip;
	}

	public void OnFaceEnd(FaceNode node)
	{
	}

	public RenderNodeAction OnInstanceBegin(InstanceNode node)
	{
		return RenderNodeAction.Skip;
	}

	public void OnInstanceEnd(InstanceNode node)
	{
	}

	public void OnLight(LightNode node)
	{
	}

	public RenderNodeAction OnLinkBegin(LinkNode node)
	{
		_doc = node.GetDocument();
		return RenderNodeAction.Proceed;
	}

	public void OnLinkEnd(LinkNode node)
	{
		if (_doc == null || _docElementIds.Count <= 0)
		{
			return;
		}
		List<Element> list = new FilteredElementCollector(_doc, _docElementIds).WherePasses(ElementsCollector.GetFilter()).ToElements().ToList();
		if (Elements.Keys.Contains(_doc.PathName))
		{
			IEnumerable<int> elementIds = Elements[_doc.PathName].Select((Element x) => x.Id.IntegerValue);
			List<Element> collection = list.Where((Element x) => !elementIds.Contains(x.Id.IntegerValue)).ToList();
			Elements[_doc.PathName].AddRange(collection);
		}
		else
		{
			Elements.Add(_doc.PathName, list);
		}
		_docElementIds.Clear();
		_doc = null;
	}

	public void OnMaterial(MaterialNode node)
	{
	}

	public void OnPolymesh(PolymeshTopology node)
	{
	}

	public void OnRPC(RPCNode node)
	{
	}

	public RenderNodeAction OnViewBegin(ViewNode node)
	{
		return RenderNodeAction.Proceed;
	}

	public void OnViewEnd(ElementId elementId)
	{
	}

	public bool Start()
	{
		return true;
	}
}
