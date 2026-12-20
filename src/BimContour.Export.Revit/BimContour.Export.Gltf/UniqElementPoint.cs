using System.Numerics;

namespace BimContour.Export.Gltf;

public struct UniqElementPoint
{
	public Vector3 Coord;

	public int ElemNumber;

	public UniqElementPoint(Vector3 coord, int elNum)
	{
		this = default;
		Coord = coord;
		ElemNumber = elNum;
	}
}
