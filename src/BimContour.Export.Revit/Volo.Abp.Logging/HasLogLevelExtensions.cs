using Microsoft.Extensions.Logging;

namespace Volo.Abp.Logging;

internal static class HasLogLevelExtensions
{
	public static TException WithLogLevel<TException>(this TException exception, LogLevel logLevel) where TException : IHasLogLevel
	{
		Check.NotNull(exception, "exception");
		exception.LogLevel = logLevel;
		return exception;
	}
}
