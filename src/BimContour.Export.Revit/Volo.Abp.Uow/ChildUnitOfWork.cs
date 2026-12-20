using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Uow;

internal class ChildUnitOfWork : IUnitOfWork, IDatabaseApiContainer, IServiceProviderAccessor, ITransactionApiContainer, IDisposable
{
	private readonly IUnitOfWork _parent;

	public Guid Id => _parent.Id;

	public IAbpUnitOfWorkOptions Options => _parent.Options;

	public IUnitOfWork? Outer => _parent.Outer;

	public bool IsReserved => _parent.IsReserved;

	public bool IsDisposed => _parent.IsDisposed;

	public bool IsCompleted => _parent.IsCompleted;

	public string? ReservationName => _parent.ReservationName;

	public IServiceProvider ServiceProvider => _parent.ServiceProvider;

	public Dictionary<string, object> Items => _parent.Items;

	public event EventHandler<UnitOfWorkFailedEventArgs> Failed;

	public event EventHandler<UnitOfWorkEventArgs> Disposed;

	public ChildUnitOfWork(IUnitOfWork parent)
	{
		Check.NotNull(parent, "parent");
		_parent = parent;
		_parent.Failed += (object sender, UnitOfWorkFailedEventArgs args) =>
		{
			Failed.InvokeSafely(sender, args);
		};
		_parent.Disposed += (object sender, UnitOfWorkEventArgs args) =>
		{
			Disposed.InvokeSafely(sender, args);
		};
	}

	public void SetOuter(IUnitOfWork? outer)
	{
		_parent.SetOuter(outer);
	}

	public void Initialize(AbpUnitOfWorkOptions options)
	{
		_parent.Initialize(options);
	}

	public void Reserve(string reservationName)
	{
		_parent.Reserve(reservationName);
	}

	public Task SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return _parent.SaveChangesAsync(cancellationToken);
	}

	public Task CompleteAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return Task.CompletedTask;
	}

	public Task RollbackAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return _parent.RollbackAsync(cancellationToken);
	}

	public void OnCompleted(Func<Task> handler)
	{
		_parent.OnCompleted(handler);
	}

	public void AddOrReplaceLocalEvent(UnitOfWorkEventRecord eventRecord, Predicate<UnitOfWorkEventRecord>? replacementSelector = null)
	{
		_parent.AddOrReplaceLocalEvent(eventRecord, replacementSelector);
	}

	public void AddOrReplaceDistributedEvent(UnitOfWorkEventRecord eventRecord, Predicate<UnitOfWorkEventRecord>? replacementSelector = null)
	{
		_parent.AddOrReplaceDistributedEvent(eventRecord, replacementSelector);
	}

	public IDatabaseApi? FindDatabaseApi(string key)
	{
		return _parent.FindDatabaseApi(key);
	}

	public void AddDatabaseApi(string key, IDatabaseApi api)
	{
		_parent.AddDatabaseApi(key, api);
	}

	public IDatabaseApi GetOrAddDatabaseApi(string key, Func<IDatabaseApi> factory)
	{
		return _parent.GetOrAddDatabaseApi(key, factory);
	}

	public ITransactionApi? FindTransactionApi(string key)
	{
		return _parent.FindTransactionApi(key);
	}

	public void AddTransactionApi(string key, ITransactionApi api)
	{
		_parent.AddTransactionApi(key, api);
	}

	public ITransactionApi GetOrAddTransactionApi(string key, Func<ITransactionApi> factory)
	{
		return _parent.GetOrAddTransactionApi(key, factory);
	}

	public void Dispose()
	{
	}

	public override string ToString()
	{
		return $"[UnitOfWork {Id}]";
	}
}
