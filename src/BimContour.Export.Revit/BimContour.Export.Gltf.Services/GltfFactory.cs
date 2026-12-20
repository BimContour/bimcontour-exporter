using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Numerics;
using System.Text;
using BimContour.Export.Domain.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BimContour.Export.Gltf.Services;

internal class GltfFactory
{
	public readonly List<Vector3> GltfCoords = new List<Vector3>();

	public readonly List<Vector3> GltfNormals = new List<Vector3>();

	public readonly List<int> GltfElNums = new List<int>();

	public readonly List<int> GltfIndices = new List<int>();

	public readonly Dictionary<Vector3, List<Vector3>> CoordNormals = new Dictionary<Vector3, List<Vector3>>();

	public readonly GltfNode GltfNode = new GltfNode();

	public GltfFactory()
	{
		GltfMaterialGenerator.Init();
		GltfCoords.Clear();
		GltfIndices.Clear();
		GltfElNums.Clear();
		CoordNormals.Clear();
	}

	public string GenJson(string name, bool isEmbed = false)
	{
		dynamic val = new
		{
			asset = new
			{
				copyright = "(C) BimContourCore Services",
				generator = "BimContourCore Export Generator",
				version = "2.0"
			},
			accessors = new List<object>(),
			bufferViews = new List<object>
			{
				new
				{
					buffer = 0,
					byteOffset = 0,
					byteStride = 12,
					byteLength = GltfCoords.Count * 12,
					target = 34962
				},
				new
				{
					buffer = 0,
					byteLength = GltfIndices.Count * 4,
					byteOffset = GltfCoords.Count * 12,
					target = 34963
				},
				new
				{
					buffer = 0,
					byteLength = GltfCoords.Count * 4,
					byteOffset = GltfCoords.Count * 12 + GltfIndices.Count * 4,
					byteStride = 4,
					target = 34962
				}
			},
			buffers = new List<object>(),
			materials = (object)GltfMaterialGenerator.GenMaterials(),
			meshes = new List<object>(),
			nodes = new List<object>(),
			scenes = new[]
			{
				new
				{
					nodes = new List<int>()
				}
			},
			scene = 0
		};
		List<object> list = val.buffers as List<object>;
		if (!isEmbed)
		{
			list.Add(new
			{
				byteLength = GltfCoords.Count * 12 + GltfIndices.Count * 4 + GltfElNums.Count * 4,
				uri = name
			});
		}
		else
		{
			list.Add(new
			{
				byteLength = GltfCoords.Count * 12 + GltfIndices.Count * 4 + GltfElNums.Count * 4
			});
		}
		if (!(val.accessors is List<object> list2))
		{
			return "";
		}
		if (!(val.meshes is List<object> list3))
		{
			return "";
		}
		if (!(val.nodes is List<object> list4))
		{
			return "";
		}
		if (!(val.scenes[0].nodes is List<int> list5))
		{
			return "";
		}
		int num = 0;
		int index = 0;
		list2.AddRange(GltfNode.GenPositionAccessors());
		list2.AddRange(GltfNode.GenIndexAccessors());
		list2.AddRange(GltfNode.GenElementNumbersAccessors());
		list3.Add(GltfNode.GenMeshAndPrimitives(index, GltfNode.Primitives.Count));
		list4.Add(GltfNode.GenNode(num));
		list5.Add(num);
		if (isEmbed)
		{
			return JObject.FromObject(val).ToString(Formatting.None);
		}
		return JObject.FromObject(val).ToString();
	}

	public virtual byte[] Finish()
	{
		GltfNode.CalculatePrimitives();
		foreach (KeyValuePair<int, GltfPrimitive> primitive in GltfNode.Primitives)
		{
			GltfCoords.AddRange(primitive.Value.LCoords);
			GltfIndices.AddRange(primitive.Value.Indices);
			GltfElNums.AddRange(primitive.Value.ElementNums);
			primitive.Value.LCoords.Clear();
			primitive.Value.Coords.Clear();
			primitive.Value.Indices.Clear();
			primitive.Value.ElementNums.Clear();
		}
		GC.Collect();
		string tempPath = Path.GetTempPath();
		tempPath = Path.Combine(tempPath, "test.glb");
		byte[] bytes = Encoding.UTF8.GetBytes(GenJson("", isEmbed: true));
		int num = 4 - (bytes.Length - (int)Math.Floor((double)bytes.Length / 4.0) * 4);
		byte[] array;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
			{
				int num2 = bytes.Length + num;
				int num3 = GltfCoords.Count * 12 + GltfIndices.Count * 4 + GltfElNums.Count * 4;
				binaryWriter.Write(1179937895);
				binaryWriter.Write(2u);
				binaryWriter.Write((uint)(28 + num2 + num3));
				binaryWriter.Write((uint)num2);
				binaryWriter.Write(1313821514);
				binaryWriter.Write(bytes);
				for (int i = 0; i < num; i++)
				{
					binaryWriter.Write(Encoding.UTF8.GetBytes(" "));
				}
				binaryWriter.Write((uint)num3);
				binaryWriter.Write(5130562);
				foreach (Vector3 gltfCoord in GltfCoords)
				{
					binaryWriter.Write(gltfCoord.X);
					binaryWriter.Write(gltfCoord.Y);
					binaryWriter.Write(gltfCoord.Z);
				}
				foreach (int gltfIndex in GltfIndices)
				{
					binaryWriter.Write((uint)gltfIndex);
				}
				foreach (int gltfElNum in GltfElNums)
				{
					binaryWriter.Write((uint)gltfElNum);
				}
			}
			array = memoryStream.ToArray();
			array = Compression.CompressBytes(array);
		}
		GC.Collect();
		return array;
	}

	public GltfPrimitive GetPrimitiveForMatId(string matId, string name, Color color)
	{
		int num = GltfMaterialGenerator.GetIndexById(matId);
		if (num == -1)
		{
			num = ((matId == null) ? GltfMaterialGenerator.Add(new GltfMaterial(matId, "NoMaterial")
			{
				BaseColor = Color.FromArgb(200, 180, 180, 180)
			}) : GltfMaterialGenerator.Add(new GltfMaterial(matId, name)
			{
				BaseColor = color
			}));
		}
		if (GltfNode.Primitives.ContainsKey(num))
		{
			return GltfNode.Primitives[num];
		}
		GltfPrimitive gltfPrimitive = new GltfPrimitive
		{
			MaterialIndex = num
		};
		GltfNode.Primitives.GetOrAdd(num, gltfPrimitive);
		return gltfPrimitive;
	}
}
