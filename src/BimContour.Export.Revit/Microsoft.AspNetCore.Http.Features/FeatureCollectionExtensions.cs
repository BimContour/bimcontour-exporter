using System;
using Microsoft.AspNetCore.Shared;

namespace Microsoft.AspNetCore.Http.Features;

internal static class FeatureCollectionExtensions
{
	public static TFeature GetRequiredFeature<TFeature>(this IFeatureCollection featureCollection) where TFeature : notnull
	{
		_003C1697cecc_002D217b_002D4905_002D90e3_002De9d8fab9c9d0_003EArgumentNullThrowHelper.ThrowIfNull(featureCollection, "featureCollection");
		TFeature val = featureCollection.Get<TFeature>();
		if (val == null)
		{
			throw new InvalidOperationException($"Feature '{typeof(TFeature)}' is not present.");
		}
		return val;
	}

	public static object GetRequiredFeature(this IFeatureCollection featureCollection, Type key)
	{
		_003C1697cecc_002D217b_002D4905_002D90e3_002De9d8fab9c9d0_003EArgumentNullThrowHelper.ThrowIfNull(featureCollection, "featureCollection");
		_003C1697cecc_002D217b_002D4905_002D90e3_002De9d8fab9c9d0_003EArgumentNullThrowHelper.ThrowIfNull(key, "key");
		return featureCollection[key] ?? throw new InvalidOperationException($"Feature '{key}' is not present.");
	}
}
