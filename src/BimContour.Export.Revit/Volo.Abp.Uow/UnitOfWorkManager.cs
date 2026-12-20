using System;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Uow;

internal class UnitOfWorkManager : IUnitOfWorkManager, ISingletonDependency
{
	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly IAmbientUnitOfWork _ambientUnitOfWork;

	[Obsolete("This will be removed in next versions.")]
	public static AsyncLocal<bool> DisableObsoleteDbContextCreationWarning { get; } = new AsyncLocal<bool>();

	public IUnitOfWork? Current => _ambientUnitOfWork.GetCurrentByChecking();

	public UnitOfWorkManager(IAmbientUnitOfWork ambientUnitOfWork, IServiceScopeFactory serviceScopeFactory)
	{
		_ambientUnitOfWork = ambientUnitOfWork;
		_serviceScopeFactory = serviceScopeFactory;
	}

	public IUnitOfWork Begin(AbpUnitOfWorkOptions options, bool requiresNew = false)
	{
		Check.NotNull(options, "options");
		IUnitOfWork current = Current;
		if (current != null && !requiresNew)
		{
			return new ChildUnitOfWork(current);
		}
		IUnitOfWork unitOfWork = CreateNewUnitOfWork();
		unitOfWork.Initialize(options);
		return unitOfWork;
	}

	public IUnitOfWork Reserve(string reservationName, bool requiresNew = false)
	{
		Check.NotNull<string>(reservationName, "reservationName");
		if (!requiresNew && _ambientUnitOfWork.UnitOfWork != null && _ambientUnitOfWork.UnitOfWork.IsReservedFor(reservationName))
		{
			return new ChildUnitOfWork(_ambientUnitOfWork.UnitOfWork);
		}
		IUnitOfWork unitOfWork = CreateNewUnitOfWork();
		unitOfWork.Reserve(reservationName);
		return unitOfWork;
	}

	public void BeginReserved(string reservationName, AbpUnitOfWorkOptions options)
	{
		if (!TryBeginReserved(reservationName, options))
		{
			throw new AbpException("Could not find a reserved unit of work with reservation name: " + reservationName);
		}
	}

	public bool TryBeginReserved(string reservationName, AbpUnitOfWorkOptions options)
	{
		Check.NotNull<string>(reservationName, "reservationName");
		IUnitOfWork unitOfWork = _ambientUnitOfWork.UnitOfWork;
		while (unitOfWork != null && !unitOfWork.IsReservedFor(reservationName))
		{
			unitOfWork = unitOfWork.Outer;
		}
		if (unitOfWork == null)
		{
			return false;
		}
		unitOfWork.Initialize(options);
		return true;
	}

	private IUnitOfWork CreateNewUnitOfWork()
	{
		IServiceScope scope = _serviceScopeFactory.CreateScope();
		try
		{
			IUnitOfWork outerUow = _ambientUnitOfWork.UnitOfWork;
			IUnitOfWork requiredService = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
			requiredService.SetOuter(outerUow);
			_ambientUnitOfWork.SetUnitOfWork(requiredService);
			requiredService.Disposed += (object sender, UnitOfWorkEventArgs args) =>
			{
				_ambientUnitOfWork.SetUnitOfWork(outerUow);
				scope.Dispose();
			};
			return requiredService;
		}
		catch
		{
			scope.Dispose();
			throw;
		}
	}
}
