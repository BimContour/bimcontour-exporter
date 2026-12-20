using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Volo.Abp.ObjectExtending;

internal class ObjectExtensionInfo
{
	public Type Type { get; }

	protected ConcurrentDictionary<string, ObjectExtensionPropertyInfo> Properties { get; }

	public ConcurrentDictionary<object, object> Configuration { get; }

	public List<Action<ObjectExtensionValidationContext>> Validators { get; }

	public ObjectExtensionInfo(Type type)
	{
		Type = Check.NotNull(type, "type");
		Properties = new ConcurrentDictionary<string, ObjectExtensionPropertyInfo>();
		Configuration = new ConcurrentDictionary<object, object>();
		Validators = new List<Action<ObjectExtensionValidationContext>>();
	}

	public virtual bool HasProperty(string propertyName)
	{
		return Properties.ContainsKey(propertyName);
	}

	public virtual ObjectExtensionInfo AddOrUpdateProperty<TProperty>(string propertyName, Action<ObjectExtensionPropertyInfo>? configureAction = null)
	{
		return AddOrUpdateProperty(typeof(TProperty), propertyName, configureAction);
	}

	public virtual ObjectExtensionInfo AddOrUpdateProperty(Type propertyType, string propertyName, Action<ObjectExtensionPropertyInfo>? configureAction = null)
	{
		Check.NotNull(propertyType, "propertyType");
		Check.NotNull<string>(propertyName, "propertyName");
		ObjectExtensionPropertyInfo orAdd = Properties.GetOrAdd(propertyName, (string _) => new ObjectExtensionPropertyInfo(this, propertyType, propertyName));
		configureAction?.Invoke(orAdd);
		return this;
	}

	public virtual ImmutableList<ObjectExtensionPropertyInfo> GetProperties()
	{
		return (from t in Properties
			orderby t.Value.UI.Order
			select t.Value).ToImmutableList();
	}

	public virtual ObjectExtensionPropertyInfo? GetPropertyOrNull(string propertyName)
	{
		Check.NotNullOrEmpty(propertyName, "propertyName");
		return Properties.GetOrDefault(propertyName);
	}
}
