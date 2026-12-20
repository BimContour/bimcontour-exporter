using System.Collections.Generic;
using BimContour.Export.Domain.GeometryData;
using Newtonsoft.Json;

namespace BimContour.Export.Domain.Metadata;

public class GeomDataModel
{
	[JsonProperty("grids")]
	public IReadOnlyCollection<MetaModelGrid> Grids { get; }

	[JsonProperty("levels")]
	public IReadOnlyCollection<MetaModelLevel> Levels { get; }

	[JsonProperty("elementDatas")]
	public IReadOnlyCollection<GeometryElementData> ElementDatas { get; }

	[JsonProperty("origin")]
	public double[] Origin { get; }

	[JsonProperty("angle")]
	public float Angle { get; }

	public GeomDataModel(List<MetaModelGrid> grids, List<MetaModelLevel> levels, List<GeometryElementData> elementDatas, double[] origin, float angle)
	{
		Grids = grids;
		Levels = levels;
		ElementDatas = elementDatas;
		Origin = origin;
		Angle = angle;
	}
}
