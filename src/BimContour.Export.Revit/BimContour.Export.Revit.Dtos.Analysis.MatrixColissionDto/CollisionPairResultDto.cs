using System;
using BimContour.Export.Revit.Utils.Converters;
using Newtonsoft.Json;

namespace BimContour.Export.Revit.Dtos.Analysis.MatrixColissionDto;

public class CollisionPairResultDto
{
	public string Comment { get; set; }

	public Guid Id { get; set; }

	public CollisionElementDto First { get; set; }

	public CollisionElementDto Second { get; set; }

	public Vector Location { get; set; }

	public double DistanceOrVolume { get; set; }

	public double Volume { get; set; }

	public double Distance { get; set; }

	[JsonConverter(typeof(CollisionResponsibleJsonConverter))]
	public CollisionResponsibleDto Responsible { get; set; }

	public string Status { get; set; }

	public string Name { get; set; }

	public string ResponsibleName => Responsible?.Name ?? string.Empty;
}
