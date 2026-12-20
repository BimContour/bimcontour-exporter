using System;

namespace Volo.Abp.Data;

internal class AbpDbConcurrencyException : AbpException
{
	public AbpDbConcurrencyException()
	{
	}

	public AbpDbConcurrencyException(string message)
		: base(message)
	{
	}

	public AbpDbConcurrencyException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
