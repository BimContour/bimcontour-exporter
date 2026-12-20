using System;
using System.Threading.Tasks;

namespace Volo.Abp.Data;

internal static class ConnectionStringResolverExtensions
{
	[Obsolete("Use ResolveAsync method")]
	public static string Resolve<T>(this IConnectionStringResolver resolver)
	{
		return resolver.Resolve(typeof(T));
	}

	public static Task<string> ResolveAsync<T>(this IConnectionStringResolver resolver)
	{
		return resolver.ResolveAsync(typeof(T));
	}

	[Obsolete("Use ResolveAsync method")]
	public static string Resolve(this IConnectionStringResolver resolver, Type type)
	{
		return resolver.Resolve(ConnectionStringNameAttribute.GetConnStringName(type));
	}

	public static Task<string> ResolveAsync(this IConnectionStringResolver resolver, Type type)
	{
		return resolver.ResolveAsync(ConnectionStringNameAttribute.GetConnStringName(type));
	}
}
