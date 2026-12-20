using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace BimContour.Export.Gltf;

public class GltfNode
{
	public int CoordinatesBegin { get; set; }

	public int TriIndsBegin { get; set; }

	public ConcurrentDictionary<int, GltfPrimitive> Primitives { get; set; } = new ConcurrentDictionary<int, GltfPrimitive>();

	public List<dynamic> GenPositionAccessors()
	{
		List<object> list = new List<object>();
		foreach (KeyValuePair<int, GltfPrimitive> primitive in Primitives)
		{
			list.Add(new
			{
				name = "POSITION",
				bufferView = 0,
				byteOffset = primitive.Value.VertsBegin * 12,
				componentType = 5126,
				count = primitive.Value.VertsCount,
				max = new float[3]
				{
					primitive.Value.Max.X,
					primitive.Value.Max.Y,
					primitive.Value.Max.Z
				},
				min = new float[3]
				{
					primitive.Value.Min.X,
					primitive.Value.Min.Y,
					primitive.Value.Min.Z
				},
				type = "VEC3"
			});
		}
		return list;
	}

	public List<dynamic> GenNormalAccessors()
	{
		List<object> list = new List<object>();
		foreach (KeyValuePair<int, GltfPrimitive> primitive in Primitives)
		{
			list.Add(new
			{
				name = "NORMAL",
				bufferView = 1,
				byteOffset = primitive.Value.VertsBegin * 12,
				componentType = 5126,
				count = primitive.Value.VertsCount,
				type = "VEC3"
			});
		}
		return list;
	}

	public List<dynamic> GenElementNumbersAccessors()
	{
		List<object> list = new List<object>();
		foreach (KeyValuePair<int, GltfPrimitive> primitive in Primitives)
		{
			list.Add(new
			{
				name = "_ELEMENTNUM",
				bufferView = 2,
				byteOffset = primitive.Value.VertsBegin * 4,
				componentType = 5125,
				count = primitive.Value.VertsCount,
				type = "SCALAR"
			});
		}
		return list;
	}

	public List<dynamic> GenIndexAccessors()
	{
		List<object> list = new List<object>();
		foreach (KeyValuePair<int, GltfPrimitive> primitive in Primitives)
		{
			list.Add(new
			{
				bufferView = 1,
				byteOffset = primitive.Value.IndsBegin * 4,
				componentType = 5125,
				count = primitive.Value.IndsCount,
				type = "SCALAR"
			});
		}
		return list;
	}

	public dynamic GenMeshAndPrimitives(int index, int totalPrimitives)
	{
		List<object> list = new List<object>();
		int num = index;
		foreach (KeyValuePair<int, GltfPrimitive> primitive in Primitives)
		{
			list.Add(new
			{
				attributes = new
				{
					POSITION = num,
					_ELEMENTNUM = totalPrimitives * 2 + num
				},
				indices = totalPrimitives + num,
				material = primitive.Value.MaterialIndex,
				mode = primitive.Value.Mode
			});
			num++;
		}
		return new
		{
			primitives = list
		};
	}

	public dynamic GenNode(int index)
	{
		return new
		{
			name = "shared",
			mesh = index
		};
	}

	public void CalculatePrimitives()
	{
		int num = 0;
		int num2 = 0;
		Dictionary<int, GltfPrimitive> collection = Primitives.Where((KeyValuePair<int, GltfPrimitive> x) => x.Value.Indices.Count > 0).ToDictionary((KeyValuePair<int, GltfPrimitive> x) => x.Key, (KeyValuePair<int, GltfPrimitive> y) => y.Value);
		Primitives = new ConcurrentDictionary<int, GltfPrimitive>(collection);
		foreach (KeyValuePair<int, GltfPrimitive> primitive in Primitives)
		{
			primitive.Value.Calculate(TriIndsBegin + num, CoordinatesBegin + num2);
			num += primitive.Value.IndsCount;
			num2 += primitive.Value.VertsCount;
		}
	}
}
