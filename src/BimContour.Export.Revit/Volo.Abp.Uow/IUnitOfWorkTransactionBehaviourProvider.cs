namespace Volo.Abp.Uow;

internal interface IUnitOfWorkTransactionBehaviourProvider
{
	bool? IsTransactional { get; }
}
