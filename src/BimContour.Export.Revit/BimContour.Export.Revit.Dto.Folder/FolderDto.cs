using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using BimContour.Export.Revit.Dtos.Models;

namespace BimContour.Export.Revit.Dto.Folder;

public class FolderDto
{
	public Guid Id { get; set; }

	public string Name { get; set; }

	public ObservableCollection<ModelDto> Models { get; set; }

	public ObservableCollection<FolderDto> Folders { get; set; }

	public List<UnionModelDto> UnionModels { get; set; }

	public FolderPermissionsDto Permissions { get; set; }

	public bool CanSendModel => Permissions?.UpdateProperties ?? false;
}
