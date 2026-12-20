namespace System.Numerics.Hashing;

internal static class _003C27c7dfb4_002Db639_002D4500_002D8914_002D8d6e6caca8cb_003EHashHelpers
{
	public static readonly int RandomSeed = Guid.NewGuid().GetHashCode();

	public static int Combine(int h1, int h2)
	{
		uint num = (uint)((h1 << 5) | (h1 >>> 27));
		return ((int)num + h1) ^ h2;
	}
}
