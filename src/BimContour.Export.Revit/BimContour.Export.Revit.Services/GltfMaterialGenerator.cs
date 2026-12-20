using System.Collections.Generic;
using System.Drawing;
using BimContour.Export.Gltf;

namespace BimContour.Export.Revit.Services;

public class GltfMaterialGenerator
{
	public static List<GltfMaterial> Materials { get; set; } = new List<GltfMaterial>();

	public static dynamic GenMaterials()
	{
		List<object> list = new List<object>();
		if (Materials.Count == 0)
		{
			Materials.Add(new GltfMaterial("default", "default")
			{
				BaseColor = Color.Gray,
				DoubleSided = true
			});
		}
		foreach (GltfMaterial material in Materials)
		{
			list.Add(new
			{
				doubleSided = material.DoubleSided,
				name = material.Name,
				pbrMetallicRoughness = new
				{
					baseColorFactor = new float[4]
					{
						(float)(int)material.BaseColor.R / 255f,
						(float)(int)material.BaseColor.G / 255f,
						(float)(int)material.BaseColor.B / 255f,
						1f - (float)(int)material.BaseColor.A / 255f
					},
					metallicFactor = 0.1,
					roughnessFactor = 0.75
				}
			});
		}
		return list;
	}

	public static int GetIndexById(string id)
	{
		if (id == null)
		{
			return -1;
		}
		return Materials.FindIndex((GltfMaterial x) => x.Id == id);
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
		return Materials.FindIndex((GltfMaterial x) => x.Name == name);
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
