using System;

namespace BimContourCore.Storage.Shared;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class OmitWhenNullAttribute : Attribute
{
	public string? TypeNamespacePrefix { get; }

	public OmitWhenNullAttribute(string? typeNamespacePrefix = null)
	{
		TypeNamespacePrefix = typeNamespacePrefix;
	}
}
