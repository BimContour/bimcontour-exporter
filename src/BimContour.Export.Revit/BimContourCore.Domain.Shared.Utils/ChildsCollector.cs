using System;
using System.Collections.Generic;
using System.Linq;

namespace BimContourCore.Domain.Shared.Utils;

internal static class ChildsCollector
{
	public static List<T> CollectChildsRecursively<T>(IEnumerable<T> parentCollection, Func<T, IEnumerable<T>> getChilds)
	{
		if (parentCollection == null)
		{
			return new List<T>();
		}
		HashSet<T> hashSet = new HashSet<T>();
		List<T> list = parentCollection.ToList();
		hashSet.UnionWith(list);
		if (getChilds == null)
		{
			return hashSet.ToList();
		}
		foreach (T item in list)
		{
			hashSet.UnionWith(CollectChildsRecursively(getChilds(item), getChilds));
		}
		return hashSet.ToList();
	}

	public static T FindChildById<T>(Guid id, Func<T, Guid> getGuid, IEnumerable<T> twigs, Func<T, IEnumerable<T>> getChilds) where T : class
	{
		T val = twigs.FirstOrDefault((T x) => getGuid(x) == id);
		if (val != null)
		{
			return val;
		}
		foreach (T twig in twigs)
		{
			val = FindChildById(id, getGuid, getChilds(twig), getChilds);
			if (val != null)
			{
				return val;
			}
		}
		return null;
	}
}
