using System;
using System.ComponentModel;
using System.Resources;

namespace BimContour.Domain.Shared;

internal class LocalizedDescriptionAttribute : DescriptionAttribute
{
	private ResourceManager _resourceManager;

	private string _resourceKey;

	public override string Description
	{
		get
		{
			string text = _resourceManager.GetString(_resourceKey);
			return string.IsNullOrWhiteSpace(text) ? $"[[{_resourceKey}]]" : text;
		}
	}

	public LocalizedDescriptionAttribute(string resourceKey, Type resourceType)
	{
		_resourceManager = new ResourceManager(resourceType);
		_resourceKey = resourceKey;
	}
}
