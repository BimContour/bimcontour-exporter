using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace Volo.Abp.ObjectExtending;

internal class ObjectExtensionManager
{
	public static ObjectExtensionManager Instance { get; protected set; } = new ObjectExtensionManager();

	public ConcurrentDictionary<object, object> Configuration { get; }

	protected ConcurrentDictionary<Type, ObjectExtensionInfo> ObjectsExtensions { get; }

	protected internal ObjectExtensionManager()
	{
		ObjectsExtensions = new ConcurrentDictionary<Type, ObjectExtensionInfo>();
		Configuration = new ConcurrentDictionary<object, object>();
	}

	public virtual ObjectExtensionManager AddOrUpdate<TObject>(Action<ObjectExtensionInfo>? configureAction = null)
	{
		return AddOrUpdate(typeof(TObject), configureAction);
	}

	public virtual ObjectExtensionManager AddOrUpdate(Type[] types, Action<ObjectExtensionInfo>? configureAction = null)
	{
		Check.NotNull(types, "types");
		foreach (Type type in types)
		{
			AddOrUpdate(type, configureAction);
		}
		return this;
	}

	public virtual ObjectExtensionManager AddOrUpdate(Type type, Action<ObjectExtensionInfo>? configureAction = null)
	{
		ObjectExtensionInfo orAdd = ObjectsExtensions.GetOrAdd(type, (Type _) => new ObjectExtensionInfo(type));
		configureAction?.Invoke(orAdd);
		return this;
	}

	public virtual ObjectExtensionInfo? GetOrNull<TObject>()
	{
		return GetOrNull(typeof(TObject));
	}

	public virtual ObjectExtensionInfo? GetOrNull(Type type)
	{
		return ObjectsExtensions.GetOrDefault(type);
	}

	public virtual ImmutableList<ObjectExtensionInfo> GetExtendedObjects()
	{
		return ObjectsExtensions.Values.ToImmutableList();
	}
}
