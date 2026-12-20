using System.Collections.Concurrent;
using System.Collections.Generic;

namespace BimContour.Export.Gltf;

public class GltfInstanceNodesList
{
	public readonly ConcurrentDictionary<int, float[]> Instances = new ConcurrentDictionary<int, float[]>();

	public int CoordinatesBegin { get; set; }

	public int TriIndsBegin { get; set; }

	public ConcurrentDictionary<int, GltfPrimitive> Primitives { get; set; } = new ConcurrentDictionary<int, GltfPrimitive>();

	public dynamic GenNode(int nodeIndex, int meshIndex, float[] matrix)
	{
		return new
		{
			name = $"i_{nodeIndex}",
			mesh = meshIndex,
			matrix = matrix
		};
	}

	public dynamic GenMeshAndPrimitives(int index, int totalPrimitives)
	{
		int num = index;
		List<object> list = new List<object>();
		foreach (GltfPrimitive value in Primitives.Values)
		{
			list.Add(new
			{
				attributes = new
				{
					POSITION = num,
					_ELEMENTNUM = totalPrimitives * 2 + num
				},
				indices = totalPrimitives + num,
				material = value.MaterialIndex,
				mode = value.Mode
			});
			num++;
		}
		return new
		{
			primitives = list
		};
	}

	public IEnumerable<object> GenPositionAccessors()
	{
		List<object> list = new List<object>();
		foreach (GltfPrimitive value in Primitives.Values)
		{
			list.Add(new
			{
				name = "POSITION",
				bufferView = 0,
				byteOffset = value.VertsBegin * 12,
				componentType = 5126,
				count = value.VertsCount,
				max = new float[3]
				{
					value.Max.X,
					value.Max.Y,
					value.Max.Z
				},
				min = new float[3]
				{
					value.Min.X,
					value.Min.Y,
					value.Min.Z
				},
				type = "VEC3"
			});
		}
		return list;
	}

	public IEnumerable<object> GenIndexAccessors()
	{
		List<object> list = new List<object>();
		foreach (GltfPrimitive value in Primitives.Values)
		{
			list.Add(new
			{
				bufferView = 1,
				byteOffset = value.IndsBegin * 4,
				componentType = 5125,
				count = value.IndsCount,
				type = "SCALAR"
			});
		}
		return list;
	}

	public IEnumerable<object> GenElementNumbersAccessors()
	{
		List<object> list = new List<object>();
		foreach (GltfPrimitive value in Primitives.Values)
		{
			list.Add(new
			{
				name = "_ELEMENTNUM",
				bufferView = 2,
				byteOffset = value.VertsBegin * 4,
				componentType = 5125,
				count = value.VertsCount,
				type = "SCALAR"
			});
		}
		return list;
	}
}
