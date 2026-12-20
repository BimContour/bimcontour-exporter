using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal static class ThrowHelper
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDoesNotReturn]
	internal static void ThrowObjectDisposedException()
	{
		throw new ObjectDisposedException("IServiceProvider");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDoesNotReturn]
	internal static void ThrowInvalidOperationException_KeyedServiceAnyKeyUsedToResolveService()
	{
		throw new InvalidOperationException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.KeyedServiceAnyKeyUsedToResolveService, "IServiceProvider", "IServiceScopeFactory"));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDoesNotReturn]
	internal static void ThrowInvalidOperationException_NoServiceRegistered(Type serviceType)
	{
		throw new InvalidOperationException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.NoServiceRegistered, serviceType));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDoesNotReturn]
	internal static void ThrowInvalidOperationException_NoKeyedServiceRegistered(Type serviceType, Type keyType)
	{
		throw new InvalidOperationException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.NoKeyedServiceRegistered, serviceType, keyType));
	}
}
