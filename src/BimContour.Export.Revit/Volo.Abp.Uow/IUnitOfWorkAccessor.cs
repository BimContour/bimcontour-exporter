namespace Volo.Abp.Uow;

internal interface IUnitOfWorkAccessor
{
	IUnitOfWork? UnitOfWork { get; }

	void SetUnitOfWork(IUnitOfWork? unitOfWork);
}
