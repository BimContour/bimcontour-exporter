using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Volo.Abp.ExceptionHandling;

internal static class ExceptionNotifierExtensions
{
	public static Task NotifyAsync(this IExceptionNotifier exceptionNotifier, Exception exception, LogLevel? logLevel = null, bool handled = true)
	{
		Check.NotNull(exceptionNotifier, "exceptionNotifier");
		return exceptionNotifier.NotifyAsync(new ExceptionNotificationContext(exception, logLevel, handled));
	}
}
