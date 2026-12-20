using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Uow;

internal class NullUnitOfWorkTransactionBehaviourProvider : IUnitOfWorkTransactionBehaviourProvider, ISingletonDependency
{
	public bool? IsTransactional => null;
}
