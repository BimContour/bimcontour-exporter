using System;
using System.Collections.ObjectModel;
using BimContour.Export.Revit.Dto.Folder;
using BimContour.Export.Revit.Dtos.Models;

namespace BimContour.Export.Revit.Dtos.Projects;

public class ProjectDto
{
	public Guid Id { get; set; }

	public string Name { get; set; }

	public ObservableCollection<BaseModel> AllModels { get; set; } = new ObservableCollection<BaseModel>();

	public ObservableCollection<FolderDto> Folders { get; set; } = new ObservableCollection<FolderDto>();

	public ObservableCollection<UnionModelDto> UnionModels { get; set; } = new ObservableCollection<UnionModelDto>();

	public FolderPermissionsDto Permissions { get; set; }

	public bool CanSendModel => Permissions?.UpdateProperties ?? false;
}
