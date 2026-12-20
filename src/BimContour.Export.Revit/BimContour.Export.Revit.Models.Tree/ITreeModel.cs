using System.Collections;

namespace BimContour.Export.Revit.Models.Tree;

public interface ITreeModel
{
	IEnumerable GetChildren(object parent);

	bool HasChildren(object parent);
}
