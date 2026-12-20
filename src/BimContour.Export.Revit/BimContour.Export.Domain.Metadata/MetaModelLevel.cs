using Newtonsoft.Json;

namespace BimContour.Export.Domain.Metadata;

public class MetaModelLevel
{
	[JsonProperty("elevation")]
	public double Elevation { get; }

	[JsonProperty("absoluteElevation")]
	public double AbsoluteElevation { get; }

	[JsonProperty("name")]
	public string Name { get; }

	[JsonProperty("refIdx")]
	public int RefIdx { get; }

	public MetaModelLevel(string name, double elevation)
	{
		Name = name;
		Elevation = elevation;
	}

	public MetaModelLevel(string name, double elevation, double absoluteElevation)
	{
		Name = name;
		Elevation = elevation;
		AbsoluteElevation = absoluteElevation;
	}
}
