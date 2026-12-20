using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using NLog;

namespace BimContour.Export.Revit.Utils;

internal static class VisibleGeometryUtils
{
	private static readonly ILogger Logger = LogManager.LogFactory.GetCurrentClassLogger();

	public static bool IsGeometryObjectGraphicStyleVisible(GeometryObject geometryObject, Document document, View view, Element contextElement = null)
	{
		ElementId graphicsStyleId = geometryObject.GraphicsStyleId;
		if (graphicsStyleId == ElementId.InvalidElementId)
		{
			return true;
		}
		if (!(document.GetElement(graphicsStyleId) is GraphicsStyle { GraphicsStyleCategory: var graphicsStyleCategory }))
		{
			return true;
		}
		if (graphicsStyleCategory == null)
		{
			return true;
		}
		try
		{
			return !view.GetCategoryHidden(graphicsStyleCategory.Id);
		}
		catch (ArgumentException ex)
		{
			LogVisibleGeometryCategoryCheckFailure(ex, document, view, graphicsStyleId, graphicsStyleCategory, contextElement, "GetCategoryHidden rejected GraphicsStyleCategory.Id");
		}
		if (graphicsStyleCategory.Parent != null && graphicsStyleCategory.Parent.Id != graphicsStyleCategory.Id)
		{
			try
			{
				return !view.GetCategoryHidden(graphicsStyleCategory.Parent.Id);
			}
			catch (ArgumentException ex2)
			{
				LogVisibleGeometryCategoryCheckFailure(ex2, document, view, graphicsStyleId, graphicsStyleCategory.Parent, contextElement, "GetCategoryHidden rejected parent category Id");
			}
		}
		Logger.Warn("[EXPORT][VISIBLE_GEOMETRY] Could not determine visibility, treating geometry as visible. Document='{DocumentTitle}', View='{ViewName}' ({ViewId}), GraphicsStyleId={GraphicsStyleId}, ElementId={ElementId}, ElementName='{ElementName}'", document?.Title, view?.Name, view?.Id, graphicsStyleId, contextElement?.Id, contextElement?.Name);
		return true;
	}

	private static void LogVisibleGeometryCategoryCheckFailure(ArgumentException ex, Document document, View view, ElementId graphicsStyleId, Category category, Element contextElement, string reason)
	{
		Logger.Warn(ex, "[EXPORT][VISIBLE_GEOMETRY] {Reason}. Document='{DocumentTitle}', View='{ViewName}' ({ViewId}), GraphicsStyleId={GraphicsStyleId}, Category='{CategoryName}' ({CategoryId}), ElementId={ElementId}, ElementName='{ElementName}', ElementCategory='{ElementCategory}'", reason, document?.Title, view?.Name, view?.Id, graphicsStyleId, category?.Name, category?.Id, contextElement?.Id, contextElement?.Name, contextElement?.Category?.Name);
	}
}
