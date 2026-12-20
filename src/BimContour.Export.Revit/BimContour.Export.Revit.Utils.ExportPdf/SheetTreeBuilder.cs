using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Models.ExportPdf;
using BimContour.Export.Revit.ViewModels.SendData;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal static class SheetTreeBuilder
{
	public static SheetTreeNode BuildDocumentSheetsRoot(SendDataOptionsViewModel owner, Document doc, string rootDisplayTitle, string searchFilter)
	{
		SheetTreeNode sheetTreeNode = new SheetTreeNode(owner)
		{
			DisplayName = rootDisplayTitle,
			IsGroup = true
		};
		List<ViewSheet> list = (from ViewSheet s in new FilteredElementCollector(doc).OfClass(typeof(ViewSheet))
			where !s.IsPlaceholder && s.CanBePrinted
			select s).OrderBy((ViewSheet s) => s.SheetNumber, StringComparer.OrdinalIgnoreCase).ThenBy((ViewSheet s) => s.Name, StringComparer.OrdinalIgnoreCase).ToList();
		BrowserOrganization currentBrowserOrganizationForSheets = BrowserOrganization.GetCurrentBrowserOrganizationForSheets(doc);
		foreach (ViewSheet item in list)
		{
			string text = item.SheetNumber + " — " + item.Name;
			if (!string.IsNullOrWhiteSpace(searchFilter) && text.IndexOf(searchFilter, StringComparison.OrdinalIgnoreCase) < 0)
			{
				continue;
			}
			List<string> list2 = new List<string>();
			foreach (FolderItemInfo folderItem in currentBrowserOrganizationForSheets.GetFolderItems(item.Id))
			{
				if (!string.IsNullOrWhiteSpace(folderItem.Name))
				{
					list2.Add(folderItem.Name.Trim());
				}
			}
			InsertSheetPath(sheetTreeNode, list2, item, text, owner);
		}
		return sheetTreeNode;
	}

	private static void InsertSheetPath(SheetTreeNode root, List<string> folderSegments, ViewSheet sheet, string displaySheetName, SendDataOptionsViewModel owner)
	{
		SheetTreeNode sheetTreeNode = root;
		foreach (string seg in folderSegments)
		{
			SheetTreeNode sheetTreeNode2 = sheetTreeNode.Children.FirstOrDefault((SheetTreeNode c) => c.IsGroup && string.Equals(c.DisplayName, seg, StringComparison.OrdinalIgnoreCase));
			if (sheetTreeNode2 == null)
			{
				sheetTreeNode2 = new SheetTreeNode(owner)
				{
					DisplayName = seg,
					IsGroup = true,
					Parent = sheetTreeNode
				};
				sheetTreeNode.Children.Add(sheetTreeNode2);
			}
			sheetTreeNode = sheetTreeNode2;
		}
		SheetTreeNode item = new SheetTreeNode(owner)
		{
			DisplayName = displaySheetName,
			IsGroup = false,
			Sheet = sheet,
			Parent = sheetTreeNode,
			IsSelected = false
		};
		sheetTreeNode.Children.Add(item);
	}
}
