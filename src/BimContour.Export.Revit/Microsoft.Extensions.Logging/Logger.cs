using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Extensions.Internal;

namespace Microsoft.Extensions.Logging;

[DebuggerDisplay("{DebuggerToString(),nq}")]
internal class Logger<T> : ILogger<T>, ILogger
{
	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	private readonly ILogger _logger;

	public Logger(ILoggerFactory factory)
	{
		_003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003EExceptionPolyfills.ThrowIfNull(factory, "factory");
		_logger = factory.CreateLogger(GetCategoryName());
	}

	IDisposable ILogger.BeginScope<TState>(TState state)
	{
		return _logger.BeginScope(state);
	}

	bool ILogger.IsEnabled(LogLevel logLevel)
	{
		return _logger.IsEnabled(logLevel);
	}

	void ILogger.Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
	{
		_logger.Log(logLevel, eventId, state, exception, formatter);
	}

	private static string GetCategoryName()
	{
		return TypeNameHelper.GetTypeDisplayName(typeof(T), fullName: true, includeGenericParameterNames: false, includeGenericParameters: false, '.');
	}

	internal string DebuggerToString()
	{
		return _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003EDebuggerDisplayFormatting.DebuggerToString(GetCategoryName(), this);
	}
}
[DebuggerDisplay("{DebuggerToString(),nq}")]
[DebuggerTypeProxy(typeof(LoggerDebugView))]
internal sealed class Logger : ILogger
{
	private sealed class LoggerDebugView(Logger logger)
	{
		public string Name => logger._categoryName;

		public List<LoggerProviderDebugView> Providers
		{
			get
			{
				List<LoggerProviderDebugView> list = new List<LoggerProviderDebugView>();
				for (int i = 0; i < logger.Loggers.Length; i++)
				{
					LoggerInformation loggerInformation = logger.Loggers[i];
					string providerName = ProviderAliasUtilities.GetAlias(loggerInformation.ProviderType) ?? loggerInformation.ProviderType.Name;
					MessageLogger? messageLogger = FirstOrNull(logger.MessageLoggers, loggerInformation.Logger);
					list.Add(new LoggerProviderDebugView(providerName, messageLogger));
				}
				return list;
				static MessageLogger? FirstOrNull(MessageLogger[] messageLoggers, ILogger logger2)
				{
					if (messageLoggers == null || messageLoggers.Length == 0)
					{
						return null;
					}
					for (int j = 0; j < messageLoggers.Length; j++)
					{
						MessageLogger value = messageLoggers[j];
						if (value.Logger == logger2)
						{
							return value;
						}
					}
					return null;
				}
			}
		}

		public List<object> Scopes
		{
			get
			{
				IExternalScopeProvider externalScopeProvider = logger.ScopeLoggers?.FirstOrDefault().ExternalScopeProvider;
				if (externalScopeProvider == null)
				{
					return null;
				}
				List<object> list = new List<object>();
				externalScopeProvider.ForEachScope((object scope, List<object> scopes) =>
				{
					scopes.Add(scope);
				}, list);
				return list;
			}
		}

		public LogLevel? MinLevel => DebuggerDisplayFormatting.CalculateEnabledLogLevel(logger);

		public bool Enabled => DebuggerDisplayFormatting.CalculateEnabledLogLevel(logger).HasValue;
	}

	[DebuggerDisplay("{DebuggerToString(),nq}")]
	private sealed class LoggerProviderDebugView(string providerName, MessageLogger? messageLogger)
	{
		public string Name => providerName;

		public LogLevel LogLevel => CalculateEnabledLogLevel(messageLogger) ?? LogLevel.None;

		private static LogLevel? CalculateEnabledLogLevel(MessageLogger? logger)
		{
			if (!logger.HasValue)
			{
				return null;
			}
			ReadOnlySpan<LogLevel> readOnlySpan = new ReadOnlySpan<LogLevel>((LogLevel[])(object)new int[6] { 5, 4, 3, 2, 1, 0 });
			LogLevel? result = null;
			ReadOnlySpan<LogLevel> readOnlySpan2 = readOnlySpan;
			for (int i = 0; i < readOnlySpan2.Length; i++)
			{
				LogLevel logLevel = readOnlySpan2[i];
				if (!logger.Value.IsEnabled(logLevel))
				{
					break;
				}
				result = logLevel;
			}
			return result;
		}

		private string DebuggerToString()
		{
			return $"Name = \"{providerName}\", LogLevel = {LogLevel}";
		}
	}

	private sealed class Scope : IDisposable
	{
		private bool _isDisposed;

		private IDisposable _disposable0;

		private IDisposable _disposable1;

		private readonly IDisposable[] _disposable;

		public Scope(int count)
		{
			if (count > 2)
			{
				_disposable = new IDisposable[count - 2];
			}
		}

		public void SetDisposable(int index, IDisposable disposable)
		{
			switch (index)
			{
			case 0:
				_disposable0 = disposable;
				break;
			case 1:
				_disposable1 = disposable;
				break;
			default:
				_disposable[index - 2] = disposable;
				break;
			}
		}

		public void Dispose()
		{
			if (_isDisposed)
			{
				return;
			}
			_disposable0?.Dispose();
			_disposable1?.Dispose();
			if (_disposable != null)
			{
				int num = _disposable.Length;
				for (int i = 0; i != num; i++)
				{
					_disposable[i]?.Dispose();
				}
			}
			_isDisposed = true;
		}
	}

	private readonly string _categoryName;

	public LoggerInformation[] Loggers { get; set; }

	public MessageLogger[] MessageLoggers { get; set; }

	public ScopeLogger[] ScopeLoggers { get; set; }

	public Logger(string categoryName, LoggerInformation[] loggers)
	{
		_categoryName = categoryName;
		Loggers = loggers;
	}

	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
	{
		MessageLogger[] messageLoggers = MessageLoggers;
		if (messageLoggers == null)
		{
			return;
		}
		List<Exception> exceptions = null;
		for (int i = 0; i < messageLoggers.Length; i++)
		{
			ref MessageLogger reference = ref messageLoggers[i];
			if (reference.IsEnabled(logLevel))
			{
				LoggerLog(logLevel, eventId, reference.Logger, exception, formatter, ref exceptions, in state);
			}
		}
		if (exceptions != null && exceptions.Count > 0)
		{
			ThrowLoggingError(exceptions);
		}
		static void LoggerLog(LogLevel logLevel2, EventId eventId2, ILogger logger, Exception exception2, Func<TState, Exception, string> formatter2, ref List<Exception> reference3, in TState reference2)
		{
			try
			{
				logger.Log(logLevel2, eventId2, reference2, exception2, formatter2);
			}
			catch (Exception item)
			{
				if (reference3 == null)
				{
					reference3 = new List<Exception>();
				}
				reference3.Add(item);
			}
		}
	}

	public bool IsEnabled(LogLevel logLevel)
	{
		MessageLogger[] messageLoggers = MessageLoggers;
		if (messageLoggers == null)
		{
			return false;
		}
		List<Exception> exceptions = null;
		int i;
		for (i = 0; i < messageLoggers.Length; i++)
		{
			ref MessageLogger reference = ref messageLoggers[i];
			if (reference.IsEnabled(logLevel) && LoggerIsEnabled(logLevel, reference.Logger, ref exceptions))
			{
				break;
			}
		}
		if (exceptions != null && exceptions.Count > 0)
		{
			ThrowLoggingError(exceptions);
		}
		return i < messageLoggers.Length;
		static bool LoggerIsEnabled(LogLevel logLevel2, ILogger logger, ref List<Exception> reference2)
		{
			try
			{
				if (logger.IsEnabled(logLevel2))
				{
					return true;
				}
			}
			catch (Exception item)
			{
				if (reference2 == null)
				{
					reference2 = new List<Exception>();
				}
				reference2.Add(item);
			}
			return false;
		}
	}

	public IDisposable BeginScope<TState>(TState state)
	{
		ScopeLogger[] scopeLoggers = ScopeLoggers;
		if (scopeLoggers == null)
		{
			return NullScope.Instance;
		}
		if (scopeLoggers.Length == 1)
		{
			return scopeLoggers[0].CreateScope(state);
		}
		Scope scope = new Scope(scopeLoggers.Length);
		List<Exception> list = null;
		for (int i = 0; i < scopeLoggers.Length; i++)
		{
			ref ScopeLogger reference = ref scopeLoggers[i];
			try
			{
				scope.SetDisposable(i, reference.CreateScope(state));
			}
			catch (Exception item)
			{
				if (list == null)
				{
					list = new List<Exception>();
				}
				list.Add(item);
			}
		}
		if (list != null && list.Count > 0)
		{
			ThrowLoggingError(list);
		}
		return scope;
	}

	private static void ThrowLoggingError(List<Exception> exceptions)
	{
		throw new AggregateException("An error occurred while writing to logger(s).", exceptions);
	}

	internal string DebuggerToString()
	{
		return DebuggerDisplayFormatting.DebuggerToString(_categoryName, this);
	}
}
