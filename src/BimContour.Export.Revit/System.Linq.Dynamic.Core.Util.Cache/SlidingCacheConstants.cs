namespace System.Linq.Dynamic.Core.Util.Cache;

internal static class SlidingCacheConstants
{
	public static readonly TimeSpan DefaultCleanupFrequency = TimeSpan.FromMinutes(10.0);

	public static readonly TimeSpan DefaultTimeToLive = TimeSpan.FromMinutes(10.0);
}
