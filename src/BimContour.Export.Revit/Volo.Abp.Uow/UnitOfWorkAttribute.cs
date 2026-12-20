using System;
using System.Data;

namespace Volo.Abp.Uow;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Interface)]
internal class UnitOfWorkAttribute : Attribute
{
	public bool? IsTransactional { get; set; }

	public int? Timeout { get; set; }

	public IsolationLevel? IsolationLevel { get; set; }

	public bool IsDisabled { get; set; }

	public UnitOfWorkAttribute()
	{
	}

	public UnitOfWorkAttribute(bool isTransactional)
	{
		IsTransactional = isTransactional;
	}

	public UnitOfWorkAttribute(bool isTransactional, IsolationLevel isolationLevel)
	{
		IsTransactional = isTransactional;
		IsolationLevel = isolationLevel;
	}

	public UnitOfWorkAttribute(bool isTransactional, IsolationLevel isolationLevel, int timeout)
	{
		IsTransactional = isTransactional;
		IsolationLevel = isolationLevel;
		Timeout = timeout;
	}

	public virtual void SetOptions(AbpUnitOfWorkOptions options)
	{
		if (IsTransactional.HasValue)
		{
			options.IsTransactional = IsTransactional.Value;
		}
		if (Timeout.HasValue)
		{
			options.Timeout = Timeout;
		}
		if (IsolationLevel.HasValue)
		{
			options.IsolationLevel = IsolationLevel;
		}
	}
}
