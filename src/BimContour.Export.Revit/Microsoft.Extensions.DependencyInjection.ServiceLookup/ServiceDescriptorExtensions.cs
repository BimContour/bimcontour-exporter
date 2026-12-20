using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal static class ServiceDescriptorExtensions
{
	public static bool HasImplementationInstance(this ServiceDescriptor serviceDescriptor)
	{
		return serviceDescriptor.GetImplementationInstance() != null;
	}

	public static bool HasImplementationFactory(this ServiceDescriptor serviceDescriptor)
	{
		return serviceDescriptor.GetImplementationFactory() != null;
	}

	public static bool HasImplementationType(this ServiceDescriptor serviceDescriptor)
	{
		return GetImplementationType(serviceDescriptor) != null;
	}

	public static object? GetImplementationInstance(this ServiceDescriptor serviceDescriptor)
	{
		if (!serviceDescriptor.IsKeyedService)
		{
			return serviceDescriptor.ImplementationInstance;
		}
		return serviceDescriptor.KeyedImplementationInstance;
	}

	public static object? GetImplementationFactory(this ServiceDescriptor serviceDescriptor)
	{
		if (!serviceDescriptor.IsKeyedService)
		{
			return serviceDescriptor.ImplementationFactory;
		}
		return serviceDescriptor.KeyedImplementationFactory;
	}

	[return: _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMembers(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMemberTypes.PublicConstructors)]
	public static Type? GetImplementationType(this ServiceDescriptor serviceDescriptor)
	{
		if (!serviceDescriptor.IsKeyedService)
		{
			return serviceDescriptor.ImplementationType;
		}
		return serviceDescriptor.KeyedImplementationType;
	}

	public static bool TryGetImplementationType(this ServiceDescriptor serviceDescriptor, out Type? type)
	{
		type = GetImplementationType(serviceDescriptor);
		return type != null;
	}
}
