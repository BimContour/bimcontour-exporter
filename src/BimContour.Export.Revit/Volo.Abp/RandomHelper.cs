using System;
using System.Collections.Generic;
using System.Linq;

namespace Volo.Abp;

internal static class RandomHelper
{
	private static readonly Random Rnd = new Random();

	public static int GetRandom(int minValue, int maxValue)
	{
		lock (Rnd)
		{
			return Rnd.Next(minValue, maxValue);
		}
	}

	public static int GetRandom(int maxValue)
	{
		lock (Rnd)
		{
			return Rnd.Next(maxValue);
		}
	}

	public static int GetRandom()
	{
		lock (Rnd)
		{
			return Rnd.Next();
		}
	}

	public static T GetRandomOf<T>(params T[] objs)
	{
		Check.NotNullOrEmpty(objs, "objs");
		return objs[GetRandom(0, objs.Length)];
	}

	public static T GetRandomOfList<T>(IList<T> list)
	{
		Check.NotNullOrEmpty(list, "list");
		return list[GetRandom(0, list.Count)];
	}

	public static List<T> GenerateRandomizedList<T>(IEnumerable<T> items)
	{
		Check.NotNull(items, "items");
		List<T> list = new List<T>(items);
		List<T> list2 = new List<T>();
		while (list.Any())
		{
			int random = GetRandom(0, list.Count);
			list2.Add(list[random]);
			list.RemoveAt(random);
		}
		return list2;
	}
}
