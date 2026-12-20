using System;
using System.Threading;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Uow;

[ExposeServices(new Type[]
{
	typeof(IAmbientUnitOfWork),
	typeof(IUnitOfWorkAccessor)
})]
internal class AmbientUnitOfWork : IAmbientUnitOfWork, IUnitOfWorkAccessor, ISingletonDependency
{
	private readonly AsyncLocal<IUnitOfWork?> _currentUow;

	public IUnitOfWork? UnitOfWork => _currentUow.Value;

	public AmbientUnitOfWork()
	{
		_currentUow = new AsyncLocal<IUnitOfWork>();
	}

	public void SetUnitOfWork(IUnitOfWork? unitOfWork)
	{
		_currentUow.Value = unitOfWork;
	}

	public IUnitOfWork? GetCurrentByChecking()
	{
		IUnitOfWork unitOfWork = UnitOfWork;
		while (unitOfWork != null && (unitOfWork.IsReserved || unitOfWork.IsDisposed || unitOfWork.IsCompleted))
		{
			unitOfWork = unitOfWork.Outer;
		}
		return unitOfWork;
	}
}
