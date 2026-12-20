using System;
using Microsoft.AspNetCore.Shared;

namespace Microsoft.Extensions.Localization;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
internal class RootNamespaceAttribute : Attribute
{
	public string RootNamespace { get; }

	public RootNamespaceAttribute(string rootNamespace)
	{
		ArgumentThrowHelper.ThrowIfNullOrEmpty(rootNamespace, "rootNamespace");
		RootNamespace = rootNamespace;
	}
}
