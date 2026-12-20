using System;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Revit.Async.ExternalEvents;

namespace BimContour.Export.Revit.ExternalEvents;

internal class RemoveFilterToViewExternalEvent : SyncGenericExternalEventHandler<object, bool>
{
	public override string GetName()
	{
		return "RemoveFilterToViewExternalEvent";
	}

	protected override bool Handle(UIApplication app, object parameter)
	{
		Document document = app.ActiveUIDocument.Document;
		View activeView = document.ActiveView;
		using (Transaction transaction = new Transaction(document, "Remove Transparency Filter"))
		{
			transaction.Start();
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			overrideGraphicSettings.SetSurfaceTransparency(0);
			foreach (BuiltInCategory item in (from BuiltInCategory cat in Enum.GetValues(typeof(BuiltInCategory))
				where cat != BuiltInCategory.OST_GenericModel
				select cat).ToList())
			{
				try
				{
					Category category = Category.GetCategory(document, item);
					if (category != null)
					{
						try
						{
							activeView.SetCategoryOverrides(category.Id, overrideGraphicSettings);
						}
						catch (Exception)
						{
						}
					}
				}
				catch (Exception)
				{
				}
			}
			transaction.Commit();
		}
		return true;
	}
}
