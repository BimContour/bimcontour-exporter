using System;
using Microsoft.Extensions.Logging;

namespace Volo.Abp.ExceptionHandling;

internal class ExceptionNotificationContext
{
	public Exception Exception { get; }

	public LogLevel LogLevel { get; }

	public bool Handled { get; }

	public ExceptionNotificationContext(Exception exception, LogLevel? logLevel = null, bool handled = true)
	{
		Exception = Check.NotNull(exception, "exception");
		LogLevel = logLevel ?? exception.GetLogLevel();
		Handled = handled;
	}
}
