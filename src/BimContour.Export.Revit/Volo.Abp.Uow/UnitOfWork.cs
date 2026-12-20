using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Uow;

internal class UnitOfWork : IUnitOfWork, IDatabaseApiContainer, IServiceProviderAccessor, ITransactionApiContainer, IDisposable, ITransientDependency
{
	public const string UnitOfWorkReservationName = "_AbpActionUnitOfWork";

	private readonly Dictionary<string, IDatabaseApi> _databaseApis;

	private readonly Dictionary<string, ITransactionApi> _transactionApis;

	private readonly AbpUnitOfWorkDefaultOptions _defaultOptions;

	private Exception? _exception;

	private bool _isCompleting;

	private bool _isRolledback;

	public static bool EnableObsoleteDbContextCreationWarning { get; }

	public Guid Id { get; } = Guid.NewGuid();

	public IAbpUnitOfWorkOptions Options { get; private set; }

	public IUnitOfWork? Outer { get; private set; }

	public bool IsReserved { get; set; }

	public bool IsDisposed { get; private set; }

	public bool IsCompleted { get; private set; }

	public string? ReservationName { get; set; }

	protected List<Func<Task>> CompletedHandlers { get; } = new List<Func<Task>>();

	protected List<KeyValuePair<UnitOfWorkEventRecord, Predicate<UnitOfWorkEventRecord>?>> DistributedEventWithPredicates { get; } = new List<KeyValuePair<UnitOfWorkEventRecord, Predicate<UnitOfWorkEventRecord>>>();

	protected List<UnitOfWorkEventRecord> DistributedEvents { get; } = new List<UnitOfWorkEventRecord>();

	protected List<KeyValuePair<UnitOfWorkEventRecord, Predicate<UnitOfWorkEventRecord>?>> LocalEventWithPredicates { get; } = new List<KeyValuePair<UnitOfWorkEventRecord, Predicate<UnitOfWorkEventRecord>>>();

	protected List<UnitOfWorkEventRecord> LocalEvents { get; } = new List<UnitOfWorkEventRecord>();

	public IServiceProvider ServiceProvider { get; }

	protected IUnitOfWorkEventPublisher UnitOfWorkEventPublisher { get; }

	public Dictionary<string, object> Items { get; }

	public event EventHandler<UnitOfWorkFailedEventArgs> Failed;

	public event EventHandler<UnitOfWorkEventArgs> Disposed;

	public UnitOfWork(IServiceProvider serviceProvider, IUnitOfWorkEventPublisher unitOfWorkEventPublisher, IOptions<AbpUnitOfWorkDefaultOptions> options)
	{
		ServiceProvider = serviceProvider;
		UnitOfWorkEventPublisher = unitOfWorkEventPublisher;
		_defaultOptions = options.Value;
		_databaseApis = new Dictionary<string, IDatabaseApi>();
		_transactionApis = new Dictionary<string, ITransactionApi>();
		Items = new Dictionary<string, object>();
	}

	public virtual void Initialize(AbpUnitOfWorkOptions options)
	{
		Check.NotNull(options, "options");
		if (Options != null)
		{
			throw new AbpException("This unit of work has already been initialized.");
		}
		Options = _defaultOptions.Normalize(options.Clone());
		IsReserved = false;
	}

	public virtual void Reserve(string reservationName)
	{
		Check.NotNullOrWhiteSpace(reservationName, "reservationName");
		ReservationName = reservationName;
		IsReserved = true;
	}

	public virtual void SetOuter(IUnitOfWork? outer)
	{
		Outer = outer;
	}

	public virtual async Task SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (_isRolledback)
		{
			return;
		}
		foreach (IDatabaseApi allActiveDatabaseApi in GetAllActiveDatabaseApis())
		{
			if (allActiveDatabaseApi is ISupportsSavingChanges supportsSavingChanges)
			{
				await supportsSavingChanges.SaveChangesAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	public virtual IReadOnlyList<IDatabaseApi> GetAllActiveDatabaseApis()
	{
		return _databaseApis.Values.ToImmutableList();
	}

	public virtual IReadOnlyList<ITransactionApi> GetAllActiveTransactionApis()
	{
		return _transactionApis.Values.ToImmutableList();
	}

	public virtual async Task CompleteAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (_isRolledback)
		{
			return;
		}
		PreventMultipleComplete();
		try
		{
			_isCompleting = true;
			await SaveChangesAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			LocalEvents.AddRange(GetEventsRecords(LocalEventWithPredicates));
			LocalEventWithPredicates.Clear();
			DistributedEvents.AddRange(GetEventsRecords(DistributedEventWithPredicates));
			DistributedEventWithPredicates.Clear();
			while (LocalEvents.Any() || DistributedEvents.Any())
			{
				if (LocalEvents.Any())
				{
					UnitOfWorkEventRecord[] localEvents = LocalEvents.OrderBy((UnitOfWorkEventRecord e) => e.EventOrder).ToArray();
					LocalEvents.Clear();
					await UnitOfWorkEventPublisher.PublishLocalEventsAsync(localEvents).ConfigureAwait(continueOnCapturedContext: false);
				}
				if (DistributedEvents.Any())
				{
					UnitOfWorkEventRecord[] distributedEvents = DistributedEvents.OrderBy((UnitOfWorkEventRecord e) => e.EventOrder).ToArray();
					DistributedEvents.Clear();
					await UnitOfWorkEventPublisher.PublishDistributedEventsAsync(distributedEvents).ConfigureAwait(continueOnCapturedContext: false);
				}
				await SaveChangesAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				LocalEvents.AddRange(GetEventsRecords(LocalEventWithPredicates));
				LocalEventWithPredicates.Clear();
				DistributedEvents.AddRange(GetEventsRecords(DistributedEventWithPredicates));
				DistributedEventWithPredicates.Clear();
			}
			await CommitTransactionsAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			IsCompleted = true;
			await OnCompletedAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception exception)
		{
			_exception = exception;
			throw;
		}
	}

	public virtual async Task RollbackAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isRolledback)
		{
			_isRolledback = true;
			await RollbackAllAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public virtual IDatabaseApi? FindDatabaseApi(string key)
	{
		return _databaseApis.GetOrDefault(key);
	}

	public virtual void AddDatabaseApi(string key, IDatabaseApi api)
	{
		Check.NotNullOrWhiteSpace(key, "key");
		Check.NotNull(api, "api");
		if (_databaseApis.ContainsKey(key))
		{
			throw new AbpException("This unit of work already contains a database API for the given key.");
		}
		_databaseApis.Add(key, api);
	}

	public virtual IDatabaseApi GetOrAddDatabaseApi(string key, Func<IDatabaseApi> factory)
	{
		Check.NotNullOrWhiteSpace(key, "key");
		Check.NotNull(factory, "factory");
		return _databaseApis.GetOrAdd(key, factory);
	}

	public virtual ITransactionApi? FindTransactionApi(string key)
	{
		Check.NotNullOrWhiteSpace(key, "key");
		return _transactionApis.GetOrDefault(key);
	}

	public virtual void AddTransactionApi(string key, ITransactionApi api)
	{
		Check.NotNullOrWhiteSpace(key, "key");
		Check.NotNull(api, "api");
		if (_transactionApis.ContainsKey(key))
		{
			throw new AbpException("This unit of work already contains a transaction API for the given key.");
		}
		_transactionApis.Add(key, api);
	}

	public virtual ITransactionApi GetOrAddTransactionApi(string key, Func<ITransactionApi> factory)
	{
		Check.NotNullOrWhiteSpace(key, "key");
		Check.NotNull(factory, "factory");
		return _transactionApis.GetOrAdd(key, factory);
	}

	public virtual void OnCompleted(Func<Task> handler)
	{
		CompletedHandlers.Add(handler);
	}

	public virtual void AddOrReplaceLocalEvent(UnitOfWorkEventRecord eventRecord, Predicate<UnitOfWorkEventRecord>? replacementSelector = null)
	{
		LocalEventWithPredicates.Add(new KeyValuePair<UnitOfWorkEventRecord, Predicate<UnitOfWorkEventRecord>>(eventRecord, replacementSelector));
	}

	public virtual void AddOrReplaceDistributedEvent(UnitOfWorkEventRecord eventRecord, Predicate<UnitOfWorkEventRecord>? replacementSelector = null)
	{
		DistributedEventWithPredicates.Add(new KeyValuePair<UnitOfWorkEventRecord, Predicate<UnitOfWorkEventRecord>>(eventRecord, replacementSelector));
	}

	protected virtual List<UnitOfWorkEventRecord> GetEventsRecords(List<KeyValuePair<UnitOfWorkEventRecord, Predicate<UnitOfWorkEventRecord>?>> eventWithPredicates)
	{
		List<UnitOfWorkEventRecord> list = new List<UnitOfWorkEventRecord>();
		foreach (KeyValuePair<UnitOfWorkEventRecord, Predicate<UnitOfWorkEventRecord>> eventWithPredicate in eventWithPredicates)
		{
			UnitOfWorkEventRecord key = eventWithPredicate.Key;
			Predicate<UnitOfWorkEventRecord> value = eventWithPredicate.Value;
			if (value == null)
			{
				list.Add(key);
				continue;
			}
			int num = list.FindIndex(value);
			if (num < 0)
			{
				list.Add(key);
				continue;
			}
			key.SetOrder(list[num].EventOrder);
			list[num] = key;
		}
		return list;
	}

	protected virtual async Task OnCompletedAsync()
	{
		foreach (Func<Task> completedHandler in CompletedHandlers)
		{
			await completedHandler().ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	protected virtual void OnFailed()
	{
		Failed.InvokeSafely(this, new UnitOfWorkFailedEventArgs(this, _exception, _isRolledback));
	}

	protected virtual void OnDisposed()
	{
		Disposed.InvokeSafely(this, new UnitOfWorkEventArgs(this));
	}

	public virtual void Dispose()
	{
		if (!IsDisposed)
		{
			IsDisposed = true;
			DisposeTransactions();
			if (!IsCompleted || _exception != null)
			{
				OnFailed();
			}
			OnDisposed();
		}
	}

	private void DisposeTransactions()
	{
		foreach (ITransactionApi allActiveTransactionApi in GetAllActiveTransactionApis())
		{
			try
			{
				allActiveTransactionApi.Dispose();
			}
			catch
			{
			}
		}
	}

	private void PreventMultipleComplete()
	{
		if (IsCompleted || _isCompleting)
		{
			throw new AbpException("Completion has already been requested for this unit of work.");
		}
	}

	protected virtual async Task RollbackAllAsync(CancellationToken cancellationToken)
	{
		foreach (IDatabaseApi allActiveDatabaseApi in GetAllActiveDatabaseApis())
		{
			if (allActiveDatabaseApi is ISupportsRollback supportsRollback)
			{
				try
				{
					await supportsRollback.RollbackAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
				}
			}
		}
		foreach (ITransactionApi allActiveTransactionApi in GetAllActiveTransactionApis())
		{
			if (allActiveTransactionApi is ISupportsRollback supportsRollback2)
			{
				try
				{
					await supportsRollback2.RollbackAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
				}
			}
		}
	}

	protected virtual async Task CommitTransactionsAsync(CancellationToken cancellationToken)
	{
		foreach (ITransactionApi allActiveTransactionApi in GetAllActiveTransactionApis())
		{
			await allActiveTransactionApi.CommitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public override string ToString()
	{
		return $"[UnitOfWork {Id}]";
	}
}
