namespace System.Numerics.Hashing;

internal static class _003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EHashHelpers
{
	public static int Combine(int h1, int h2)
	{
		return (((h1 << 5) | (h1 >>> 27)) + h1) ^ h2;
	}
}
