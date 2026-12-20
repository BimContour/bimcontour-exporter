using System;

namespace Microsoft.Extensions.DependencyInjection;

internal static class ServiceDescriptorExtensions
{
	public static object? NormalizedImplementationInstance(this ServiceDescriptor descriptor)
	{
		if (!descriptor.IsKeyedService)
		{
			return descriptor.ImplementationInstance;
		}
		return descriptor.KeyedImplementationInstance;
	}

	public static Type? NormalizedImplementationType(this ServiceDescriptor descriptor)
	{
		if (!descriptor.IsKeyedService)
		{
			return descriptor.ImplementationType;
		}
		return descriptor.KeyedImplementationType;
	}
}
