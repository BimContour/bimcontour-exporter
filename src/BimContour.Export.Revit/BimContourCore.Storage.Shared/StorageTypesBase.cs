using System.Collections.Generic;
using System.Reflection;

namespace BimContourCore.Storage.Shared;

internal abstract class StorageTypesBase<T> where T : StorageTypesBase<T>, new()
{
	private static readonly T Instance = new T();

	public static IEnumerable<string> GetAll()
	{
		PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetProperty);
		foreach (PropertyInfo property in properties)
		{
			if (property.GetCustomAttributes(typeof(StorageTypeAttribute), inherit: false).Length != 0 && !(property.PropertyType != typeof(string)))
			{
				yield return property.GetValue(Instance).ToString();
			}
		}
	}
}
