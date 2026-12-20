using System;
using Microsoft.Extensions.Logging;
using Volo.Abp.ExceptionHandling;
using Volo.Abp.Logging;

namespace Volo.Abp.Authorization;

internal class AbpAuthorizationException : AbpException, IHasLogLevel, IHasErrorCode
{
	public LogLevel LogLevel { get; set; }

	public string? Code { get; }

	public AbpAuthorizationException()
	{
		LogLevel = LogLevel.Warning;
	}

	public AbpAuthorizationException(string message)
		: base(message)
	{
		LogLevel = LogLevel.Warning;
	}

	public AbpAuthorizationException(string message, Exception innerException)
		: base(message, innerException)
	{
		LogLevel = LogLevel.Warning;
	}

	public AbpAuthorizationException(string? message = null, string? code = null, Exception? innerException = null)
		: base(message, innerException)
	{
		Code = code;
		LogLevel = LogLevel.Warning;
	}

	public AbpAuthorizationException WithData(string name, object value)
	{
		Data[name] = value;
		return this;
	}
}
