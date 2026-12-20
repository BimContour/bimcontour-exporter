using System;

namespace Volo.Abp;

internal class AbpInitializationException : AbpException
{
	public AbpInitializationException()
	{
	}

	public AbpInitializationException(string message)
		: base(message)
	{
	}

	public AbpInitializationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
