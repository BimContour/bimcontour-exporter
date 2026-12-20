using System;
using System.ComponentModel.DataAnnotations;

namespace BimContour.Export.Revit.Dtos;

public class StartExportDto
{
	[Required]
	public string ModelUrl { get; set; }

	[Required]
	public string ModelName { get; set; }

	[Required]
	public Guid VersionId { get; set; }

	[Required]
	public Guid JobId { get; set; }
}
