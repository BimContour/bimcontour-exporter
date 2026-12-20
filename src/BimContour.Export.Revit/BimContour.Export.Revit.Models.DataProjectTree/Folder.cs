using System;
using System.Collections.ObjectModel;

namespace BimContour.Export.Revit.Models.DataProjectTree;

public class Folder : ModelBase
{
	private readonly ObservableCollection<Folder> _children = new ObservableCollection<Folder>();

	public Guid Id { get; }

	public Guid ProjectId { get; }

	public string Name { get; }

	public string Type { get; } = "folder";

	public ObservableCollection<Folder> Children => _children;

	public Folder(Guid id, Guid projectId, string name)
	{
		Id = id;
		ProjectId = projectId;
		Name = name;
	}
}
