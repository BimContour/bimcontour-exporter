using System.Collections;
using System.Linq.Dynamic.Core;
using BimContour.Export.Revit.Models.Tree;

namespace BimContour.Export.Revit.Models.AnalysisTree;

public class TreeModel : ITreeModel
{
	public TreeItem Tree { get; private set; }

	public TreeModel()
	{
		Tree = new TreeItem(string.Empty);
	}

	public IEnumerable GetChildren(object parent)
	{
		if (parent == null)
		{
			parent = Tree;
		}
		return (parent as TreeItem).Children;
	}

	public bool HasChildren(object parent)
	{
		return (parent as TreeItem).Children.ToDynamicList().Count > 0;
	}
}
