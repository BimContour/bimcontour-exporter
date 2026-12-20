using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.Extensions.Internal;

namespace Microsoft.AspNetCore.Connections;

internal static class ConnectionBuilderExtensions
{
	public static IConnectionBuilder UseConnectionHandler<[_003Cca905a93_002Df6b4_002D42c2_002D9f86_002D0d68ec984b6b_003EDynamicallyAccessedMembers(_003Cca905a93_002Df6b4_002D42c2_002D9f86_002D0d68ec984b6b_003EDynamicallyAccessedMemberTypes.PublicConstructors)] TConnectionHandler>(this IConnectionBuilder connectionBuilder) where TConnectionHandler : ConnectionHandler
	{
		TConnectionHandler serviceOrCreateInstance = ActivatorUtilities.GetServiceOrCreateInstance<TConnectionHandler>(connectionBuilder.ApplicationServices);
		return connectionBuilder.Run(serviceOrCreateInstance.OnConnectedAsync);
	}

	public static IConnectionBuilder Use(this IConnectionBuilder connectionBuilder, Func<ConnectionContext, Func<Task>, Task> middleware)
	{
		return connectionBuilder.Use((ConnectionDelegate next) => (ConnectionContext context) =>
		{
			Func<Task> arg = () => next(context);
			return middleware(context, arg);
		});
	}

	public static IConnectionBuilder Use(this IConnectionBuilder connectionBuilder, Func<ConnectionContext, ConnectionDelegate, Task> middleware)
	{
		return connectionBuilder.Use((ConnectionDelegate next) => (ConnectionContext context) => middleware(context, next));
	}

	public static IConnectionBuilder Run(this IConnectionBuilder connectionBuilder, Func<ConnectionContext, Task> middleware)
	{
		return connectionBuilder.Use((ConnectionDelegate next) => (ConnectionContext context) => middleware(context));
	}
}
