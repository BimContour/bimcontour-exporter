using System;
using System.Collections.Generic;

namespace BimContour.Export.Revit.Models.DataProjectTree;

public class DataProjectDto
{
	public Guid Id { get; set; }

	public string Name { get; set; }

	public List<FolderDto> Folders { get; set; } = new List<FolderDto>();
}
