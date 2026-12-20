using System;
using Microsoft.Extensions.Internal;

namespace Microsoft.Extensions.Logging;

internal static class LoggerFactoryExtensions
{
	public static ILogger<T> CreateLogger<T>(this ILoggerFactory factory)
	{
		_003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003EExceptionPolyfills.ThrowIfNull(factory, "factory");
		return new Logger<T>(factory);
	}

	public static ILogger CreateLogger(this ILoggerFactory factory, Type type)
	{
		_003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003EExceptionPolyfills.ThrowIfNull(factory, "factory");
		_003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003EExceptionPolyfills.ThrowIfNull(type, "type");
		return factory.CreateLogger(TypeNameHelper.GetTypeDisplayName(type, fullName: true, includeGenericParameterNames: false, includeGenericParameters: false, '.'));
	}
}
