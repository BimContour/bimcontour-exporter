namespace Volo.Abp.Uow;

internal interface IUnitOfWorkManagerAccessor
{
	IUnitOfWorkManager UnitOfWorkManager { get; }
}
