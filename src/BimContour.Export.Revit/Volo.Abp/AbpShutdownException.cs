using System;

namespace Volo.Abp;

internal class AbpShutdownException : AbpException
{
	public AbpShutdownException()
	{
	}

	public AbpShutdownException(string message)
		: base(message)
	{
	}

	public AbpShutdownException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
