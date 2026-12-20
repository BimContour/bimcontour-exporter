using System.Collections.ObjectModel;

namespace BimContour.Export.Revit.Models.DataProjectTree;

public class DataProjectsRoot : ModelBase
{
	private readonly ObservableCollection<DataProject> _children = new ObservableCollection<DataProject>();

	public ObservableCollection<DataProject> Children => _children;
}
