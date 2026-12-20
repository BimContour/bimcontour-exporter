using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Uow;

internal interface IUnitOfWork : IDatabaseApiContainer, IServiceProviderAccessor, ITransactionApiContainer, IDisposable
{
	Guid Id { get; }

	Dictionary<string, object> Items { get; }

	IAbpUnitOfWorkOptions Options { get; }

	IUnitOfWork? Outer { get; }

	bool IsReserved { get; }

	bool IsDisposed { get; }

	bool IsCompleted { get; }

	string? ReservationName { get; }

	event EventHandler<UnitOfWorkFailedEventArgs> Failed;

	event EventHandler<UnitOfWorkEventArgs> Disposed;

	void SetOuter(IUnitOfWork? outer);

	void Initialize(AbpUnitOfWorkOptions options);

	void Reserve(string reservationName);

	Task SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task CompleteAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task RollbackAsync(CancellationToken cancellationToken = default(CancellationToken));

	void OnCompleted(Func<Task> handler);

	void AddOrReplaceLocalEvent(UnitOfWorkEventRecord eventRecord, Predicate<UnitOfWorkEventRecord>? replacementSelector = null);

	void AddOrReplaceDistributedEvent(UnitOfWorkEventRecord eventRecord, Predicate<UnitOfWorkEventRecord>? replacementSelector = null);
}
