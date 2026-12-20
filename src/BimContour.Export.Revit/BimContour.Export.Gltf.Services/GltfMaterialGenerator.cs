using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using BimContour.Export.Ifc.Services;

namespace BimContour.Export.Gltf.Services;

internal class GltfMaterialGenerator
{
	public static BlockingCollection<GltfMaterial> Materials { get; set; } = new BlockingCollection<GltfMaterial>();

	public static dynamic GenMaterials()
	{
		List<object> list = new List<object>();
		MakeMaterialsNamesUnique();
		foreach (GltfMaterial item in (IEnumerable<GltfMaterial>)Materials)
		{
			list.Add(new
			{
				doubleSided = item.DoubleSided,
				name = item.Name,
				pbrMetallicRoughness = new
				{
					baseColorFactor = new float[4]
					{
						(float)(int)item.BaseColor.R / 255f,
						(float)(int)item.BaseColor.G / 255f,
						(float)(int)item.BaseColor.B / 255f,
						1f - (float)(int)item.BaseColor.A / 255f
					},
					metallicFactor = 0.1,
					roughnessFactor = 0.75
				}
			});
		}
		return list;
	}

	private static void MakeMaterialsNamesUnique()
	{
		List<string> list = Materials.Select((GltfMaterial x) => x.Name).Distinct().ToList();
		if (list.Count() == Materials.Count)
		{
			return;
		}
		foreach (string name in list)
		{
			List<GltfMaterial> list2 = Materials.Where((GltfMaterial x) => x.Name == name).ToList();
			if (list2.Count <= 1)
			{
				continue;
			}
			int num = 1;
			foreach (GltfMaterial item in list2)
			{
				string text = $"{name}_{num}";
				while (list.Contains(text))
				{
					num++;
					text = $"{name}_{num}";
				}
				item.Name = text;
				num++;
			}
		}
	}

	public static int GetIndexById(string id)
	{
		if (id == null)
		{
			return -1;
		}
		return Materials.ToList().FindIndex((GltfMaterial x) => x.Id == id);
	}

	public static int Add(GltfMaterial gltfMaterial)
	{
		Materials.Add(gltfMaterial);
		return Materials.Count - 1;
	}

	public static void Init()
	{
		Materials.Clear();
	}

	public static int GetIndexForMepSystem(string systemName, Color color)
	{
		int indexByName = GetIndexByName("MEP_" + systemName);
		if (indexByName != -1)
		{
			return indexByName;
		}
		Materials.Add(new GltfMaterial("mep", "MEP_" + systemName)
		{
			BaseColor = color,
			DoubleSided = true
		});
		return Materials.Count - 1;
	}

	public static int GetIndexByName(string name)
	{
		return Materials.ToList().FindIndex((GltfMaterial x) => x.Name == name);
	}

	public static string GetNameForLines()
	{
		return "Lines";
	}

	public static int GetIndexForLines()
	{
		int indexByName = GetIndexByName("Lines");
		if (indexByName != -1)
		{
			return indexByName;
		}
		Materials.Add(new GltfMaterial("lines", "Lines")
		{
			BaseColor = Color.Black,
			DoubleSided = true
		});
		return Materials.Count - 1;
	}
}
