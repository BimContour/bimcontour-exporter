using System.Data;

namespace Volo.Abp.Uow;

internal interface IAbpUnitOfWorkOptions
{
	bool IsTransactional { get; }

	IsolationLevel? IsolationLevel { get; }

	int? Timeout { get; }
}
