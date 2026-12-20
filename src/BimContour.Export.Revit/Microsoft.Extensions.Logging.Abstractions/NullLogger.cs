using System;

namespace Microsoft.Extensions.Logging.Abstractions;

internal sealed class NullLogger : ILogger
{
	public static NullLogger Instance { get; } = new NullLogger();

	private NullLogger()
	{
	}

	public IDisposable BeginScope<TState>(TState state) where TState : notnull
	{
		return _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003ENullScope.Instance;
	}

	public bool IsEnabled(LogLevel logLevel)
	{
		return false;
	}

	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
	{
	}
}
internal class NullLogger<T> : ILogger<T>, ILogger
{
	public static readonly NullLogger<T> Instance = new NullLogger<T>();

	public IDisposable BeginScope<TState>(TState state) where TState : notnull
	{
		return _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003ENullScope.Instance;
	}

	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
	{
	}

	public bool IsEnabled(LogLevel logLevel)
	{
		return false;
	}
}
