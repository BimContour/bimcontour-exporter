using System.Collections;
using BimContour.Export.Revit.Models.Tree;

namespace BimContour.Export.Revit.Models.DataProjectTree;

public class DataProjectsTree : ITreeModel
{
	public DataProjectsRoot Root { get; set; }

	public DataProjectsTree()
	{
		Root = new DataProjectsRoot();
	}

	public IEnumerable GetChildren(object parent)
	{
		if (parent == null)
		{
			parent = Root;
		}
		if (parent is DataProjectsRoot)
		{
			return (parent as DataProjectsRoot).Children;
		}
		if (parent is DataProject)
		{
			return (parent as DataProject).Children;
		}
		if (parent is Folder)
		{
			return (parent as Folder).Children;
		}
		return new object[0];
	}

	public bool HasChildren(object parent)
	{
		if (parent is DataProjectsRoot)
		{
			return (parent as DataProjectsRoot).Children.Count > 0;
		}
		if (parent is DataProject)
		{
			return (parent as DataProject).Children.Count > 0;
		}
		if (parent is Folder)
		{
			return (parent as Folder).Children.Count > 0;
		}
		return false;
	}
}
