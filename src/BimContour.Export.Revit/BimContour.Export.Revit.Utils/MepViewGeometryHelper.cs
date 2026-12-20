using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Utils;

internal static class MepViewGeometryHelper
{
	private static readonly HashSet<BuiltInCategory> MepCategories = new HashSet<BuiltInCategory>
	{
		BuiltInCategory.OST_PipeCurves,
		BuiltInCategory.OST_PipeFitting,
		BuiltInCategory.OST_PipeAccessory,
		BuiltInCategory.OST_DuctCurves,
		BuiltInCategory.OST_DuctFitting,
		BuiltInCategory.OST_DuctAccessory,
		BuiltInCategory.OST_FlexPipeCurves,
		BuiltInCategory.OST_FlexDuctCurves,
		BuiltInCategory.OST_CableTray,
		BuiltInCategory.OST_CableTrayFitting,
		BuiltInCategory.OST_Conduit,
		BuiltInCategory.OST_ConduitFitting
	};

	public static bool UsesMepViewGeometry(Element element)
	{
		if (element == null)
		{
			return false;
		}
		if (element is MEPCurve)
		{
			return true;
		}
		return IsMepCategory(element);
	}

	private static bool IsMepCategory(Element element)
	{
		if (element.Category == null)
		{
			return false;
		}
		BuiltInCategory item = (BuiltInCategory)element.Category.Id.IntegerValue;
		return MepCategories.Contains(item);
	}
}
