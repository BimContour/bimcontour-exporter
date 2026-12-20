using System;
using System.Collections.Generic;
using System.Reflection;

namespace PdfSharp.Pdf;

internal class DictionaryMeta
{
	private readonly Dictionary<string, KeyDescriptor> _keyDescriptors = new Dictionary<string, KeyDescriptor>();

	private readonly KeyDescriptor? _defaultContentKeyDescriptor;

	public KeyDescriptor? this[string key]
	{
		get
		{
			_keyDescriptors.TryGetValue(key, out KeyDescriptor value);
			return value ?? _defaultContentKeyDescriptor;
		}
	}

	public DictionaryMeta(Type type)
	{
		FieldInfo[] fields = type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
		foreach (FieldInfo fieldInfo in fields)
		{
			object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(KeyInfoAttribute), inherit: false);
			if (customAttributes.Length == 1)
			{
				KeyDescriptor keyDescriptor = new KeyDescriptor((KeyInfoAttribute)customAttributes[0])
				{
					KeyValue = (string)fieldInfo.GetValue(null)
				};
				_keyDescriptors[keyDescriptor.KeyValue] = keyDescriptor;
			}
		}
	}

	public DictionaryMeta(Type type, KeyType defaultContentKeyType, Type defaultContentType)
		: this(type)
	{
		_defaultContentKeyDescriptor = new KeyDescriptor(new KeyInfoAttribute(defaultContentKeyType, defaultContentType));
	}
}
