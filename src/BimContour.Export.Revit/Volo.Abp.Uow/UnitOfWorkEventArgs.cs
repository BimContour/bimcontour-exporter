using System;

namespace Volo.Abp.Uow;

internal class UnitOfWorkEventArgs : EventArgs
{
	public IUnitOfWork UnitOfWork { get; }

	public UnitOfWorkEventArgs(IUnitOfWork unitOfWork)
	{
		Check.NotNull(unitOfWork, "unitOfWork");
		UnitOfWork = unitOfWork;
	}
}
