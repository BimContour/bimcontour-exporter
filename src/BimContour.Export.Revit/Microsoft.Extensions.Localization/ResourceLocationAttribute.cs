using System;
using Microsoft.AspNetCore.Shared;

namespace Microsoft.Extensions.Localization;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
internal class ResourceLocationAttribute : Attribute
{
	public string ResourceLocation { get; }

	public ResourceLocationAttribute(string resourceLocation)
	{
		ArgumentThrowHelper.ThrowIfNullOrEmpty(resourceLocation, "resourceLocation");
		ResourceLocation = resourceLocation;
	}
}
