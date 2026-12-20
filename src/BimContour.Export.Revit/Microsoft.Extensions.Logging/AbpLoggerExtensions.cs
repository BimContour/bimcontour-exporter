using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Volo.Abp.ExceptionHandling;
using Volo.Abp.Logging;

namespace Microsoft.Extensions.Logging;

internal static class AbpLoggerExtensions
{
	private const int MaxDataValueLength = 4096;

	public static void LogWithLevel(this ILogger logger, LogLevel logLevel, string message)
	{
		switch (logLevel)
		{
		case LogLevel.Critical:
			logger.LogCritical(message);
			break;
		case LogLevel.Error:
			logger.LogError(message);
			break;
		case LogLevel.Warning:
			logger.LogWarning(message);
			break;
		case LogLevel.Information:
			logger.LogInformation(message);
			break;
		case LogLevel.Trace:
			logger.LogTrace(message);
			break;
		default:
			logger.LogDebug(message);
			break;
		}
	}

	public static void LogWithLevel(this ILogger logger, LogLevel logLevel, string message, Exception exception)
	{
		switch (logLevel)
		{
		case LogLevel.Critical:
			logger.LogCritical(exception, message);
			break;
		case LogLevel.Error:
			logger.LogError(exception, message);
			break;
		case LogLevel.Warning:
			logger.LogWarning(exception, message);
			break;
		case LogLevel.Information:
			logger.LogInformation(exception, message);
			break;
		case LogLevel.Trace:
			logger.LogTrace(exception, message);
			break;
		default:
			logger.LogDebug(exception, message);
			break;
		}
	}

	public static void LogException(this ILogger logger, Exception ex, LogLevel? level = null)
	{
		LogLevel logLevel = level ?? ex.GetLogLevel();
		logger.LogWithLevel(logLevel, ex.Message, ex);
		LogKnownProperties(logger, ex, logLevel);
		LogSelfLogging(logger, ex);
		LogData(logger, ex, logLevel);
	}

	private static void LogKnownProperties(ILogger logger, Exception exception, LogLevel logLevel)
	{
		if (exception is IHasErrorCode hasErrorCode && !AbpStringExtensions.IsNullOrWhiteSpace(hasErrorCode.Code))
		{
			logger.LogWithLevel(logLevel, "Code:" + hasErrorCode.Code);
		}
		if (exception is IHasErrorDetails hasErrorDetails && !AbpStringExtensions.IsNullOrWhiteSpace(hasErrorDetails.Details))
		{
			logger.LogWithLevel(logLevel, "Details:" + hasErrorDetails.Details);
		}
	}

	private static void LogData(ILogger logger, Exception exception, LogLevel logLevel)
	{
		if (exception.Data.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("---------- Exception Data ----------");
		foreach (object key in exception.Data.Keys)
		{
			stringBuilder.AppendLine($"{key} = {FormatDataValue(exception.Data[key])}");
		}
		logger.LogWithLevel(logLevel, stringBuilder.ToString());
	}

	private static string FormatDataValue(object? value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		Type type = value.GetType();
		if (value is string || type.IsPrimitive || value is decimal || value is DateTime || value is DateTimeOffset || value is Guid || type.IsEnum)
		{
			return value.ToString();
		}
		try
		{
			return JsonSerializer.Serialize(value).TruncateWithPostfix(4096, "...(truncated)");
		}
		catch
		{
			return value.ToString();
		}
	}

	private static void LogSelfLogging(ILogger logger, Exception exception)
	{
		List<IExceptionWithSelfLogging> list = new List<IExceptionWithSelfLogging>();
		if (exception is IExceptionWithSelfLogging item)
		{
			list.Add(item);
		}
		else if (exception is AggregateException { InnerException: not null } ex)
		{
			if (ex.InnerException is IExceptionWithSelfLogging item2)
			{
				list.Add(item2);
			}
			foreach (Exception innerException in ex.InnerExceptions)
			{
				if (innerException is IExceptionWithSelfLogging item3)
				{
					list.AddIfNotContains(item3);
				}
			}
		}
		foreach (IExceptionWithSelfLogging item4 in list)
		{
			item4.Log(logger);
		}
	}
}
