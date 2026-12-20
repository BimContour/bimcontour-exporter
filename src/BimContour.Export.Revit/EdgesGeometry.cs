using System;
using System.Collections.Generic;
using System.Numerics;

public class EdgesGeometry
{
	public struct EdgeKey : IEquatable<EdgeKey>
	{
		public int A;

		public int B;

		public EdgeKey(int a, int b)
		{
			if (a < b)
			{
				A = a;
				B = b;
			}
			else
			{
				A = b;
				B = a;
			}
		}

		public bool Equals(EdgeKey other)
		{
			if (A == other.A)
			{
				return B == other.B;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (A * 397) ^ B;
		}
	}

	public class FaceData
	{
		public int Count = 1;

		public Vector3 Normal1;

		public Vector3 Normal2;

		public FaceData(Vector3 n)
		{
			Normal1 = n;
		}

		public void Add(Vector3 n)
		{
			Count++;
			Normal2 = n;
		}
	}

	public List<float> Positions = new List<float>();

	public EdgesGeometry(float[] vertices, int[] indices, float thresholdAngle = 1f)
	{
		float num = (float)Math.Cos((double)thresholdAngle * Math.PI / 180.0);
		Dictionary<EdgeKey, FaceData> dictionary = new Dictionary<EdgeKey, FaceData>();
		for (int i = 0; i < indices.Length; i += 3)
		{
			int num2 = indices[i];
			int num3 = indices[i + 1];
			int num4 = indices[i + 2];
			Vector3 vector = ReadVector(vertices, num2);
			Vector3 vector2 = ReadVector(vertices, num3);
			Vector3 normal = Vector3.Normalize(Vector3.Cross(vector2: ReadVector(vertices, num4) - vector, vector1: vector2 - vector));
			ProcessEdge(dictionary, num2, num3, normal);
			ProcessEdge(dictionary, num3, num4, normal);
			ProcessEdge(dictionary, num4, num2, normal);
		}
		foreach (KeyValuePair<EdgeKey, FaceData> item in dictionary)
		{
			FaceData value = item.Value;
			if (value.Count == 1)
			{
				Emit(item.Key, vertices);
			}
			else if (value.Count == 2 && Vector3.Dot(value.Normal1, value.Normal2) <= num)
			{
				Emit(item.Key, vertices);
			}
		}
	}

	private static Vector3 ReadVector(float[] a, int i)
	{
		i *= 3;
		return new Vector3(a[i], a[i + 1], a[i + 2]);
	}

	private void Emit(EdgeKey k, float[] v)
	{
		Vector3 vector = ReadVector(v, k.A);
		Vector3 vector2 = ReadVector(v, k.B);
		Positions.Add(vector.X);
		Positions.Add(vector.Y);
		Positions.Add(vector.Z);
		Positions.Add(vector2.X);
		Positions.Add(vector2.Y);
		Positions.Add(vector2.Z);
	}

	private void ProcessEdge(Dictionary<EdgeKey, FaceData> map, int a, int b, Vector3 normal)
	{
		EdgeKey key = new EdgeKey(a, b);
		if (!map.TryGetValue(key, out var value))
		{
			map[key] = new FaceData(normal);
		}
		else
		{
			value.Add(normal);
		}
	}
}
