using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace PdfSharp.Logging;

internal static class LogHost
{
	private static ILoggerFactory? _loggerFactory;

	private static ILogger? _logger;

	public static ILoggerFactory Factory
	{
		get
		{
			return _loggerFactory ?? (_loggerFactory = new NullLoggerFactory());
		}
		set
		{
			_loggerFactory = value;
			_logger = null;
		}
	}

	public static ILogger Logger => _logger ?? (_logger = CreateLogger("PDFsharp"));

	public static ILogger CreateLogger(string name)
	{
		return Factory.CreateLogger(name);
	}

	public static ILogger<T> CreateLogger<T>()
	{
		return Factory.CreateLogger<T>();
	}

	public static void ResetLogging()
	{
		_loggerFactory = null;
		_logger = null;
	}
}
