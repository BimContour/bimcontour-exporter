using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using BimContour.Export.Gltf;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using BimContourCore.Storage.Shared;

namespace BimContour.Export.Revit.Services;

public class GltfFactory
{
	public readonly List<Vector3> GltfCoords = new List<Vector3>();

	public readonly List<Vector3> GltfNormals = new List<Vector3>();

	public readonly List<int> GltfElNums = new List<int>();

	public readonly List<int> GltfIndices = new List<int>();

	public readonly Dictionary<Vector3, List<Vector3>> CoordNormals = new Dictionary<Vector3, List<Vector3>>();

	public readonly GltfNode GltfNode = new GltfNode();

	public readonly Dictionary<InstanceGeomId, GltfInstanceNodesList> InstanceNodes = new Dictionary<InstanceGeomId, GltfInstanceNodesList>();

	private static readonly IStorageCompressor _storageCompressor = new LzmaStorageCompressor();

	public GltfFactory()
	{
		GltfMaterialGenerator.Init();
		GltfCoords.Clear();
		GltfIndices.Clear();
		GltfElNums.Clear();
		CoordNormals.Clear();
	}

	public string GenJson(string name, int totalPrimitives, bool isEmbed = false)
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
		int num2 = 0;
		list2.AddRange(GltfNode.GenPositionAccessors());
		foreach (KeyValuePair<InstanceGeomId, GltfInstanceNodesList> instanceNode in InstanceNodes)
		{
			list2.AddRange(instanceNode.Value.GenPositionAccessors());
		}
		list2.AddRange(GltfNode.GenIndexAccessors());
		foreach (KeyValuePair<InstanceGeomId, GltfInstanceNodesList> instanceNode2 in InstanceNodes)
		{
			list2.AddRange(instanceNode2.Value.GenIndexAccessors());
		}
		list2.AddRange(GltfNode.GenElementNumbersAccessors());
		foreach (KeyValuePair<InstanceGeomId, GltfInstanceNodesList> instanceNode3 in InstanceNodes)
		{
			list2.AddRange(instanceNode3.Value.GenElementNumbersAccessors());
		}
		int num3 = 0;
		int num4 = 0;
		if (GltfNode.Primitives.Count > 0)
		{
			list3.Add(GltfNode.GenMeshAndPrimitives(num2, totalPrimitives));
			list4.Add(GltfNode.GenNode(num));
			list5.Add(num);
			num4++;
			num3++;
		}
		num2 += GltfNode.Primitives.Count;
		foreach (KeyValuePair<InstanceGeomId, GltfInstanceNodesList> instanceNode4 in InstanceNodes)
		{
			list3.Add(instanceNode4.Value.GenMeshAndPrimitives(num2, totalPrimitives));
			foreach (KeyValuePair<int, float[]> instance in instanceNode4.Value.Instances)
			{
				list4.Add(instanceNode4.Value.GenNode(instance.Key, num4, instance.Value));
				list5.Add(num3);
				num3++;
			}
			num2 += instanceNode4.Value.Primitives.Count;
			num4++;
		}
		if (!isEmbed)
		{
			return JObject.FromObject(val).ToString();
		}
		return JObject.FromObject(val).ToString(Formatting.None);
	}

	public byte[] Finish()
	{
		List<GltfPrimitive> list = new List<GltfPrimitive>();
		list.AddRange(GltfNode.Primitives.Values);
		list.AddRange(InstanceNodes.Values.SelectMany((GltfInstanceNodesList x) => x.Primitives.Values));
		int num = 0;
		int num2 = 0;
		foreach (GltfPrimitive item in list)
		{
			item.Calculate(num, num2);
			num += item.IndsCount;
			num2 += item.VertsCount;
		}
		foreach (GltfPrimitive item2 in list)
		{
			GltfCoords.AddRange(item2.LCoords);
			GltfIndices.AddRange(item2.Indices);
			GltfElNums.AddRange(item2.ElementNums);
		}
		byte[] bytes = Encoding.UTF8.GetBytes(GenJson("", list.Count, isEmbed: true));
		int num3 = 4 - (bytes.Length - (int)Math.Floor((double)bytes.Length / 4.0) * 4);
		string path = "revit-glb-" + Guid.NewGuid().ToString("N");
		string path2 = Path.Combine(Path.GetTempPath(), "BimContourCore", path);
		Directory.CreateDirectory(Path.GetDirectoryName(path2));
		byte[] allBytes;
		using (FileStream fileStream = new FileStream(path2, FileMode.Create))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
			{
				int num4 = bytes.Length + num3;
				int num5 = GltfCoords.Count * 12 + GltfIndices.Count * 4 + GltfElNums.Count * 4;
				binaryWriter.Write(1179937895);
				binaryWriter.Write(2u);
				binaryWriter.Write((uint)(28 + num4 + num5));
				binaryWriter.Write((uint)num4);
				binaryWriter.Write(1313821514);
				binaryWriter.Write(bytes);
				for (int num6 = 0; num6 < num3; num6++)
				{
					binaryWriter.Write(Encoding.UTF8.GetBytes(" "));
				}
				binaryWriter.Write((uint)num5);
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
			fileStream.Close();
			using FileStream inStream = new FileStream(path2, FileMode.Open, FileAccess.Read);
			using MemoryStream memoryStream = new MemoryStream();
			_storageCompressor.CompressAsync(inStream, memoryStream).GetAwaiter().GetResult();
			allBytes = memoryStream.GetAllBytes();
		}
		GC.Collect();
		return allBytes;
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
		GltfNode.Primitives.TryAdd(num, gltfPrimitive);
		return gltfPrimitive;
	}
}
