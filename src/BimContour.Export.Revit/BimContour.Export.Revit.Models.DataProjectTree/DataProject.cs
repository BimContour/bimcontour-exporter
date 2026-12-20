using System;
using System.Collections.ObjectModel;

namespace BimContour.Export.Revit.Models.DataProjectTree;

public class DataProject : ModelBase
{
	private readonly ObservableCollection<Folder> _children = new ObservableCollection<Folder>();

	public Guid Id { get; }

	public string Name { get; }

	public string Type { get; } = "dataproject";

	public ObservableCollection<Folder> Children => _children;

	public DataProject(Guid id, string name)
	{
		Id = id;
		Name = name;
	}
}
