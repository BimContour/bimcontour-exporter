using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Autodesk.Revit.UI;
using Revit.Async.Entities;
using Revit.Async.Extensions;
using Revit.Async.ExternalEvents;
using Revit.Async.Interfaces;
using Revit.Async.Utils;

namespace Revit.Async;

internal class RevitTask : IRevitTask, IDisposable
{
	private static ConcurrentDictionary<Type, ExternalEventPair> _asyncDelegateExternalEvents;

	private static ConcurrentDictionary<Type, ExternalEventPair> _syncDelegateExternalEvents;

	private static ConcurrentDictionary<Type, ExternalEventPair> _registeredExternalEvents;

	private ConcurrentDictionary<Type, ExternalEventPair> _scopedRegisteredExternalEvents;

	private static ConcurrentDictionary<Type, ExternalEventPair> AsyncDelegateExternalEvents => _asyncDelegateExternalEvents ?? (_asyncDelegateExternalEvents = new ConcurrentDictionary<Type, ExternalEventPair>());

	private static ExternalEventPair ExternalEventCreator { get; set; }

	private static ConcurrentDictionary<Type, ExternalEventPair> RegisteredExternalEvents => _registeredExternalEvents ?? (_registeredExternalEvents = new ConcurrentDictionary<Type, ExternalEventPair>());

	private static ConcurrentDictionary<Type, ExternalEventPair> SyncDelegateExternalEvents => _syncDelegateExternalEvents ?? (_syncDelegateExternalEvents = new ConcurrentDictionary<Type, ExternalEventPair>());

	private ConcurrentDictionary<Type, ExternalEventPair> ScopedRegisteredExternalEvents => _scopedRegisteredExternalEvents ?? (_scopedRegisteredExternalEvents = new ConcurrentDictionary<Type, ExternalEventPair>());

	public void Dispose()
	{
		_scopedRegisteredExternalEvents.Clear();
		_scopedRegisteredExternalEvents = null;
	}

	public Task<TResult> Raise<THandler, TParameter, TResult>(TParameter parameter) where THandler : IGenericExternalEventHandler<TParameter, TResult>
	{
		if (ScopedRegisteredExternalEvents.TryGetValue(typeof(THandler), out var value))
		{
			return value.RunAsync<TParameter, TResult>(parameter);
		}
		return TaskUtils.FromResult<TResult>(default);
	}

	public void Register<TParameter, TResult>(IGenericExternalEventHandler<TParameter, TResult> handler)
	{
		ScopedRegisteredExternalEvents.TryAdd(handler.GetType(), new ExternalEventPair(handler, () => CreateExternalEvent(handler)));
	}

	public static void Initialize()
	{
		if (ExternalEventCreator == null)
		{
			ExternalEventCreator = new ExternalEventPair(new SyncDelegateExternalEventHandler<ExternalEvent>());
		}
	}

	public static Task<TResult> RaiseGlobal<THandler, TParameter, TResult>(TParameter parameter) where THandler : IGenericExternalEventHandler<TParameter, TResult>
	{
		if (RegisteredExternalEvents.TryGetValue(typeof(THandler), out var value))
		{
			return value.RunAsync<TParameter, TResult>(parameter);
		}
		return TaskUtils.FromResult<TResult>(default);
	}

	public static void RegisterGlobal<TParameter, TResult>(IGenericExternalEventHandler<TParameter, TResult> handler)
	{
		RegisteredExternalEvents.TryAdd(handler.GetType(), new ExternalEventPair(handler));
	}

	public static Task<TResult> RunAsync<TResult>(Func<TResult> function)
	{
		return RunAsync((UIApplication app) => function());
	}

	public static Task<TResult> RunAsync<TResult>(Func<UIApplication, TResult> function)
	{
		return SyncDelegateExternalEvents.GetOrAdd(typeof(TResult), (Type _) =>
		{
			SyncDelegateExternalEventHandler<TResult> handler = new SyncDelegateExternalEventHandler<TResult>();
			return new ExternalEventPair(handler, () => CreateExternalEvent(handler));
		}).RunAsync<Func<UIApplication, TResult>, TResult>(function);
	}

	public static Task<TResult> RunAsync<TResult>(Func<Task<TResult>> function)
	{
		return RunAsync((UIApplication _) => function());
	}

	public static Task<TResult> RunAsync<TResult>(Func<UIApplication, Task<TResult>> function)
	{
		return AsyncDelegateExternalEvents.GetOrAdd(typeof(TResult), (Type _) =>
		{
			AsyncDelegateExternalEventHandler<TResult> handler = new AsyncDelegateExternalEventHandler<TResult>();
			return new ExternalEventPair(handler, () => CreateExternalEvent(handler));
		}).RunAsync<Func<UIApplication, Task<TResult>>, TResult>(function);
	}

	public static Task RunAsync(Action action)
	{
		return RunAsync((UIApplication _) =>
		{
			action();
		});
	}

	public static Task RunAsync(Action<UIApplication> action)
	{
		return RunAsync((UIApplication app) =>
		{
			action(app);
			return (object)null;
		});
	}

	public static Task RunAsync(Func<Task> function)
	{
		return RunAsync((UIApplication _) => function());
	}

	public static Task RunAsync(Func<UIApplication, Task> function)
	{
		return RunAsync((UIApplication app) => function(app).ContinueWith((Task task) => (object)null));
	}

	private static Task<ExternalEvent> CreateExternalEvent(IExternalEventHandler handler)
	{
		return ExternalEventCreator.RunAsync<Func<UIApplication, ExternalEvent>, ExternalEvent>((UIApplication app) => ExternalEvent.Create(handler));
	}
}
