using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BimContour.Export.Domain.GeometryData;

[JsonConverter(typeof(JsonGeometryElementDataConverter))]
public class GeometryElementData
{
	private readonly HashSet<string> _subElementGuids = new HashSet<string>();

	public double[] BoundingBox { get; set; }

	public int[] SubElements { get; set; }

	public Dictionary<string, List<int>> Buffers { get; set; }

	public int Parent { get; set; } = -1;

	public GeometryElementData()
	{
		BoundingBox = Array.Empty<double>();
	}

	public void AddSubElementsGuids(IEnumerable<string> guids)
	{
		_subElementGuids.UnionWith(guids);
	}

	public HashSet<string> GetSubElementGuids()
	{
		return _subElementGuids;
	}
}
