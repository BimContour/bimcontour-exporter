using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BimContour.Export.Revit.Models.Destinations;

public class DestinationTreeNode : INotifyPropertyChanged
{
	private bool _isExpanded;

	public Guid ProjectId { get; }

	public Guid FolderId { get; }

	public string Name { get; }

	public bool IsProject { get; }

	public bool IsFolder => !IsProject;

	public bool CanSelect { get; }

	public ObservableCollection<DestinationTreeNode> Children { get; } = new ObservableCollection<DestinationTreeNode>();

	public bool IsExpanded
	{
		get
		{
			return _isExpanded;
		}
		set
		{
			if (_isExpanded != value)
			{
				_isExpanded = value;
				OnPropertyChanged("IsExpanded");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public DestinationTreeNode(Guid projectId, Guid folderId, string name, bool isProject, bool canSelect = true)
	{
		ProjectId = projectId;
		FolderId = folderId;
		Name = name;
		IsProject = isProject;
		CanSelect = canSelect;
	}

	public ExportDestinationPath ToPath(string projectName)
	{
		return new ExportDestinationPath
		{
			ProjectId = ProjectId,
			FolderId = FolderId,
			ProjectName = projectName,
			FolderName = (IsProject ? string.Empty : Name)
		};
	}

	protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
