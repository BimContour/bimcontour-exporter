using System.Data;

namespace Volo.Abp.Uow;

internal class AbpUnitOfWorkOptions : IAbpUnitOfWorkOptions
{
	public bool IsTransactional { get; set; }

	public IsolationLevel? IsolationLevel { get; set; }

	public int? Timeout { get; set; }

	public AbpUnitOfWorkOptions()
	{
	}

	public AbpUnitOfWorkOptions(bool isTransactional = false, IsolationLevel? isolationLevel = null, int? timeout = null)
	{
		IsTransactional = isTransactional;
		IsolationLevel = isolationLevel;
		Timeout = timeout;
	}

	public AbpUnitOfWorkOptions Clone()
	{
		return new AbpUnitOfWorkOptions
		{
			IsTransactional = IsTransactional,
			IsolationLevel = IsolationLevel,
			Timeout = Timeout
		};
	}
}
