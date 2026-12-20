namespace Volo.Abp.Uow;

internal interface IAmbientUnitOfWork : IUnitOfWorkAccessor
{
	IUnitOfWork? GetCurrentByChecking();
}
