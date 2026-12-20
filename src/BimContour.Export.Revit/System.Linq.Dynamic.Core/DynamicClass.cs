using System.Collections.Generic;
using System.Dynamic;
using System.Reflection;

namespace System.Linq.Dynamic.Core;

internal abstract class DynamicClass : DynamicObject
{
	private Dictionary<string, object?>? _propertiesDictionary;

	private Dictionary<string, object?> Properties
	{
		get
		{
			if (_propertiesDictionary == null)
			{
				_propertiesDictionary = new Dictionary<string, object>();
				PropertyInfo[] properties = GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
				foreach (PropertyInfo propertyInfo in properties)
				{
					if (propertyInfo.GetIndexParameters().Length <= 0)
					{
						_propertiesDictionary.Add(propertyInfo.Name, propertyInfo.GetValue(this, null));
					}
				}
			}
			return _propertiesDictionary;
		}
	}

	public object? this[string name]
	{
		get
		{
			if (!Properties.TryGetValue(name, out object value))
			{
				return null;
			}
			return value;
		}
		set
		{
			if (Properties.ContainsKey(name))
			{
				Properties[name] = value;
			}
			else
			{
				Properties.Add(name, value);
			}
		}
	}

	public T? GetDynamicPropertyValue<T>(string propertyName)
	{
		return (T)(GetType().GetProperty(propertyName)?.GetValue(this, null));
	}

	public object? GetDynamicPropertyValue(string propertyName)
	{
		return GetDynamicPropertyValue<object>(propertyName);
	}

	public void SetDynamicPropertyValue<T>(string propertyName, T value)
	{
		GetType().GetProperty(propertyName)?.SetValue(this, value, null);
	}

	public void SetDynamicPropertyValue(string propertyName, object value)
	{
		this.SetDynamicPropertyValue<object>(propertyName, value);
	}

	public override IEnumerable<string> GetDynamicMemberNames()
	{
		return Properties.Keys;
	}

	public override bool TryGetMember(GetMemberBinder binder, out object? result)
	{
		return Properties.TryGetValue(binder.Name, out result);
	}

	public override bool TrySetMember(SetMemberBinder binder, object? value)
	{
		string name = binder.Name;
		if (Properties.ContainsKey(name))
		{
			Properties[name] = value;
		}
		else
		{
			Properties.Add(name, value);
		}
		return true;
	}
}
