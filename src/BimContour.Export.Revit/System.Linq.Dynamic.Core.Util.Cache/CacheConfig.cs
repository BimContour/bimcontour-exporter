namespace System.Linq.Dynamic.Core.Util.Cache;

internal class CacheConfig
{
	public TimeSpan TimeToLive { get; set; } = SlidingCacheConstants.DefaultTimeToLive;

	public int? MinItemsTrigger { get; set; }

	public TimeSpan CleanupFrequency { get; set; } = SlidingCacheConstants.DefaultCleanupFrequency;

	public bool ReturnExpiredItems { get; set; } = true;
}
