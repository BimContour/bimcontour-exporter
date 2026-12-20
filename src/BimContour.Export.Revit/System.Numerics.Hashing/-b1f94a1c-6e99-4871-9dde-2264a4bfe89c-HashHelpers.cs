namespace System.Numerics.Hashing;

internal static class _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EHashHelpers
{
	public static int Combine(int h1, int h2)
	{
		return (((h1 << 5) | (h1 >>> 27)) + h1) ^ h2;
	}
}
