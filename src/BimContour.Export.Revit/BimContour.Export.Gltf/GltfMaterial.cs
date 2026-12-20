using System.Drawing;

namespace BimContour.Export.Gltf;

public class GltfMaterial
{
	public string Name;

	public string Id { get; set; }

	public Color BaseColor { get; set; } = Color.FromArgb(230, 230, 230);

	public bool DoubleSided { get; set; } = true;

	public GltfMaterial(string id, string name)
	{
		Id = id;
		Name = name;
	}
}
