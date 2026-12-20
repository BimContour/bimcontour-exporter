using System;
using System.Collections.Concurrent;

namespace BimContour.Export.Ifc.Services;

internal static class BlockingCollictionExtension
{
	public static void Clear<T>(this BlockingCollection<T> blockingCollection)
	{
		if (blockingCollection == null)
		{
			throw new ArgumentNullException("blockingCollection");
		}
		while (blockingCollection.Count > 0)
		{
			blockingCollection.TryTake(out var _);
		}
	}
}
