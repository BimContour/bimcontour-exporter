using System;

namespace BimContour.Export.Revit.Models.Destinations;

public class ExportDestinationPath
{
	public Guid ProjectId { get; set; }

	public Guid FolderId { get; set; }

	public string ProjectName { get; set; } = string.Empty;

	public string FolderName { get; set; } = string.Empty;

	public bool IsEmpty => ProjectId == Guid.Empty;

	public string DisplayPath
	{
		get
		{
			if (IsEmpty)
			{
				return string.Empty;
			}
			if (string.IsNullOrWhiteSpace(FolderName))
			{
				return ProjectName ?? string.Empty;
			}
			if (string.IsNullOrWhiteSpace(ProjectName))
			{
				return FolderName;
			}
			return ProjectName + " / " + FolderName;
		}
	}

	public static ExportDestinationPath Empty => new ExportDestinationPath();

	public ExportDestinationPath Clone()
	{
		return new ExportDestinationPath
		{
			ProjectId = ProjectId,
			FolderId = FolderId,
			ProjectName = ProjectName,
			FolderName = FolderName
		};
	}

	public bool Matches(ExportDestinationPath other)
	{
		if (other == null)
		{
			return false;
		}
		if (ProjectId == other.ProjectId)
		{
			return FolderId == other.FolderId;
		}
		return false;
	}
}
