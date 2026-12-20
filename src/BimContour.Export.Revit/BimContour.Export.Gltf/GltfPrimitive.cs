using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace BimContour.Export.Gltf;

public class GltfPrimitive
{
	public Dictionary<UniqElementPoint, int> Coords = new Dictionary<UniqElementPoint, int>();

	public List<Vector3> LCoords = new List<Vector3>();

	public List<int> Indices = new List<int>();

	public Vector3[] Normals;

	public List<int> ElementNums = new List<int>();

	public int IndsCount { get; set; }

	public int IndsBegin { get; set; }

	public int MaterialIndex { get; set; }

	public int VertsBegin { get; set; }

	public int VertsCount { get; set; }

	public Vector3 Min { get; set; }

	public Vector3 Max { get; set; }

	public GltfPrimitiveMode Mode { get; set; } = GltfPrimitiveMode.TRIANGLES;

	public void Calculate(int primIndsBegin, int primCoordsBegin)
	{
		List<Vector3> lCoords = LCoords;
		Vector3 min = ((lCoords.Count > 0) ? new Vector3(((IEnumerable<Vector3>)lCoords).Min<Vector3, float>((Func<Vector3, float>)((Vector3 p) => p.X)), ((IEnumerable<Vector3>)lCoords).Min<Vector3, float>((Func<Vector3, float>)((Vector3 p) => p.Y)), ((IEnumerable<Vector3>)lCoords).Min<Vector3, float>((Func<Vector3, float>)((Vector3 p) => p.Z))) : default(Vector3));
		Vector3 max = ((lCoords.Count > 0) ? new Vector3(((IEnumerable<Vector3>)lCoords).Max<Vector3, float>((Func<Vector3, float>)((Vector3 p) => p.X)), ((IEnumerable<Vector3>)lCoords).Max<Vector3, float>((Func<Vector3, float>)((Vector3 p) => p.Y)), ((IEnumerable<Vector3>)lCoords).Max<Vector3, float>((Func<Vector3, float>)((Vector3 p) => p.Z))) : default(Vector3));
		Min = min;
		Max = max;
		VertsBegin = primCoordsBegin;
		VertsCount = LCoords.Count;
		IndsBegin = primIndsBegin;
		IndsCount = Indices.Count;
	}
}
