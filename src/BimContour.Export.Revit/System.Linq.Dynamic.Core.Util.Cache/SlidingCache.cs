using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Dynamic.Core.Validation;
using System.Threading;

namespace System.Linq.Dynamic.Core.Util.Cache;

internal class SlidingCache<TKey, TValue> where TKey : notnull where TValue : notnull
{
	private readonly ConcurrentDictionary<TKey, CacheEntry<TValue>> _cache;

	private readonly TimeSpan _cleanupFrequency;

	private readonly IDateTimeUtils _dateTimeProvider;

	private readonly Action _deleteExpiredCachedItemsDelegate;

	private readonly long? _minCacheItemsBeforeCleanup;

	private readonly bool _returnExpiredItems;

	private DateTime _lastCleanupTime;

	private int _cleanupLocked;

	public TimeSpan TimeToLive { get; }

	public int Count => _cache.Count;

	public SlidingCache(TimeSpan timeToLive, TimeSpan? cleanupFrequency = null, long? minCacheItemsBeforeCleanup = null, IDateTimeUtils? dateTimeProvider = null, bool returnExpiredItems = false)
	{
		_cache = new ConcurrentDictionary<TKey, CacheEntry<TValue>>();
		TimeToLive = timeToLive;
		_minCacheItemsBeforeCleanup = minCacheItemsBeforeCleanup;
		_returnExpiredItems = returnExpiredItems;
		_cleanupFrequency = cleanupFrequency ?? SlidingCacheConstants.DefaultCleanupFrequency;
		_deleteExpiredCachedItemsDelegate = Cleanup;
		_dateTimeProvider = dateTimeProvider ?? new DateTimeUtils();
		_lastCleanupTime = _dateTimeProvider.UtcNow;
	}

	public SlidingCache(CacheConfig cacheConfig, IDateTimeUtils? dateTimeProvider = null)
	{
		Check.NotNull(cacheConfig, "cacheConfig");
		_cache = new ConcurrentDictionary<TKey, CacheEntry<TValue>>();
		TimeToLive = cacheConfig.TimeToLive;
		_minCacheItemsBeforeCleanup = cacheConfig.MinItemsTrigger;
		_cleanupFrequency = cacheConfig.CleanupFrequency;
		_returnExpiredItems = cacheConfig.ReturnExpiredItems;
		_deleteExpiredCachedItemsDelegate = Cleanup;
		_dateTimeProvider = dateTimeProvider ?? new DateTimeUtils();
		_lastCleanupTime = _dateTimeProvider.UtcNow;
	}

	public void AddOrUpdate(TKey key, TValue value)
	{
		Check.NotNull(key, "key");
		Check.NotNull(value, "value");
		DateTime expirationTime = _dateTimeProvider.UtcNow.Add(TimeToLive);
		_cache[key] = new CacheEntry<TValue>(value, expirationTime);
		CleanupIfNeeded();
	}

	public bool TryGetValue(TKey key, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out TValue? value)
	{
		Check.NotNull(key, "key");
		try
		{
			if (_cache.TryGetValue(key, out var value2))
			{
				if (_returnExpiredItems || _dateTimeProvider.UtcNow <= value2.ExpirationTime)
				{
					value = value2.Value;
					DateTime expirationTime = _dateTimeProvider.UtcNow.Add(TimeToLive);
					_cache[key] = new CacheEntry<TValue>(value, expirationTime);
					return true;
				}
				_cache.TryRemove(key, out var _);
			}
		}
		finally
		{
			CleanupIfNeeded();
		}
		value = default;
		return false;
	}

	public bool Remove(TKey key)
	{
		Check.NotNull(key, "key");
		bool result = _cache.TryRemove(key, out var _);
		CleanupIfNeeded();
		return result;
	}

	private void CleanupIfNeeded()
	{
		if (Interlocked.CompareExchange(ref _cleanupLocked, 1, 0) != 0)
		{
			return;
		}
		try
		{
			if (_dateTimeProvider.UtcNow - _lastCleanupTime > _cleanupFrequency && (!_minCacheItemsBeforeCleanup.HasValue || _cache.Count >= _minCacheItemsBeforeCleanup))
			{
				_lastCleanupTime = _dateTimeProvider.UtcNow;
				TaskUtils.Run(_deleteExpiredCachedItemsDelegate);
			}
		}
		finally
		{
			_cleanupLocked = 0;
		}
	}

	private void Cleanup()
	{
		foreach (KeyValuePair<TKey, CacheEntry<TValue>> item in _cache)
		{
			DateTime utcNow = _dateTimeProvider.UtcNow;
			CacheEntry<TValue> value = item.Value;
			if (utcNow > value.ExpirationTime)
			{
				_cache.TryRemove(item.Key, out value);
			}
		}
	}
}
