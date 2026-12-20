using System.Collections.Generic;
using Newtonsoft.Json;

namespace BimContour.Export.Domain.Metadata;

public class MetaModelGrid
{
	[JsonProperty("name")]
	public string Name { get; }

	[JsonProperty("verts")]
	public List<double> Verts { get; }

	public MetaModelGrid(string name, List<double> verts)
	{
		Name = name;
		Verts = verts;
	}
}
