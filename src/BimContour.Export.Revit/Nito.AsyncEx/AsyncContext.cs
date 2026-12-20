using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Nito.AsyncEx.Synchronous;

namespace Nito.AsyncEx;

[DebuggerDisplay("Id = {Id}, OperationCount = {_outstandingOperations}")]
[DebuggerTypeProxy(typeof(DebugView))]
internal sealed class AsyncContext : IDisposable
{
	[DebuggerNonUserCode]
	internal sealed class DebugView
	{
		private readonly AsyncContext _context;

		public TaskScheduler TaskScheduler => _context._taskScheduler;

		public DebugView(AsyncContext context)
		{
			_context = context;
		}
	}

	private sealed class AsyncContextSynchronizationContext : SynchronizationContext
	{
		private readonly AsyncContext _context;

		public AsyncContext Context => _context;

		public AsyncContextSynchronizationContext(AsyncContext context)
		{
			_context = context;
		}

		public override void Post(SendOrPostCallback d, object state)
		{
			_context.Enqueue(_context._taskFactory.Run(() =>
			{
				d(state);
			}), propagateExceptions: true);
		}

		public override void Send(SendOrPostCallback d, object state)
		{
			if (AsyncContext.Current == _context)
			{
				d(state);
				return;
			}
			_context._taskFactory.Run(() =>
			{
				d(state);
			}).WaitAndUnwrapException();
		}

		public override void OperationStarted()
		{
			_context.OperationStarted();
		}

		public override void OperationCompleted()
		{
			_context.OperationCompleted();
		}

		public override SynchronizationContext CreateCopy()
		{
			return new AsyncContextSynchronizationContext(_context);
		}

		public override int GetHashCode()
		{
			return _context.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (!(obj is AsyncContextSynchronizationContext asyncContextSynchronizationContext))
			{
				return false;
			}
			return _context == asyncContextSynchronizationContext._context;
		}
	}

	private sealed class TaskQueue : IDisposable
	{
		private readonly BlockingCollection<Tuple<Task, bool>> _queue;

		public TaskQueue()
		{
			_queue = new BlockingCollection<Tuple<Task, bool>>();
		}

		public IEnumerable<Tuple<Task, bool>> GetConsumingEnumerable()
		{
			return _queue.GetConsumingEnumerable();
		}

		[DebuggerNonUserCode]
		internal IEnumerable<Task> GetScheduledTasks()
		{
			foreach (Tuple<Task, bool> item in (IEnumerable<Tuple<Task, bool>>)_queue)
			{
				yield return item.Item1;
			}
		}

		public bool TryAdd(Task item, bool propagateExceptions)
		{
			try
			{
				return _queue.TryAdd(Tuple.Create(item, propagateExceptions));
			}
			catch (InvalidOperationException)
			{
				return false;
			}
		}

		public void CompleteAdding()
		{
			_queue.CompleteAdding();
		}

		public void Dispose()
		{
			_queue.Dispose();
		}
	}

	private sealed class AsyncContextTaskScheduler : TaskScheduler
	{
		private readonly AsyncContext _context;

		public override int MaximumConcurrencyLevel => 1;

		public AsyncContextTaskScheduler(AsyncContext context)
		{
			_context = context;
		}

		[DebuggerNonUserCode]
		protected override IEnumerable<Task> GetScheduledTasks()
		{
			return _context._queue.GetScheduledTasks();
		}

		protected override void QueueTask(Task task)
		{
			_context.Enqueue(task, propagateExceptions: false);
		}

		protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
		{
			if (AsyncContext.Current == _context)
			{
				return TryExecuteTask(task);
			}
			return false;
		}

		public void DoTryExecuteTask(Task task)
		{
			TryExecuteTask(task);
		}
	}

	private readonly TaskQueue _queue;

	private readonly AsyncContextSynchronizationContext _synchronizationContext;

	private readonly AsyncContextTaskScheduler _taskScheduler;

	private readonly TaskFactory _taskFactory;

	private int _outstandingOperations;

	public int Id => _taskScheduler.Id;

	public static AsyncContext? Current => (System.Threading.SynchronizationContext.Current as AsyncContextSynchronizationContext)?.Context;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SynchronizationContext SynchronizationContext => _synchronizationContext;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public TaskScheduler Scheduler => _taskScheduler;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public TaskFactory Factory => _taskFactory;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public AsyncContext()
	{
		_queue = new TaskQueue();
		_synchronizationContext = new AsyncContextSynchronizationContext(this);
		_taskScheduler = new AsyncContextTaskScheduler(this);
		_taskFactory = new TaskFactory(CancellationToken.None, TaskCreationOptions.HideScheduler, TaskContinuationOptions.HideScheduler, _taskScheduler);
	}

	private void OperationStarted()
	{
		Interlocked.Increment(ref _outstandingOperations);
	}

	private void OperationCompleted()
	{
		if (Interlocked.Decrement(ref _outstandingOperations) == 0)
		{
			_queue.CompleteAdding();
		}
	}

	private void Enqueue(Task task, bool propagateExceptions)
	{
		OperationStarted();
		task.ContinueWith((Task _) =>
		{
			OperationCompleted();
		}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, _taskScheduler);
		_queue.TryAdd(task, propagateExceptions);
	}

	public void Dispose()
	{
		_queue.Dispose();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Execute()
	{
		SynchronizationContextSwitcher.ApplyContext(_synchronizationContext, () =>
		{
			foreach (Tuple<Task, bool> item in _queue.GetConsumingEnumerable())
			{
				_taskScheduler.DoTryExecuteTask(item.Item1);
				if (item.Item2)
				{
					item.Item1.WaitAndUnwrapException();
				}
			}
		});
	}

	public static void Run(Action action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		using AsyncContext asyncContext = new AsyncContext();
		Task task = asyncContext._taskFactory.Run(action);
		asyncContext.Execute();
		task.WaitAndUnwrapException();
	}

	public static TResult Run<TResult>(Func<TResult> action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		using AsyncContext asyncContext = new AsyncContext();
		Task<TResult> task = asyncContext._taskFactory.Run(action);
		asyncContext.Execute();
		return task.WaitAndUnwrapException();
	}

	public static void Run(Func<Task> action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		AsyncContext context = new AsyncContext();
		try
		{
			context.OperationStarted();
			Task task = context._taskFactory.Run(action).ContinueWith((Task t) =>
			{
				context.OperationCompleted();
				t.WaitAndUnwrapException();
			}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, context._taskScheduler);
			context.Execute();
			task.WaitAndUnwrapException();
		}
		finally
		{
			if (context != null)
			{
				((IDisposable)context).Dispose();
			}
		}
	}

	public static TResult Run<TResult>(Func<Task<TResult>> action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		AsyncContext context = new AsyncContext();
		try
		{
			context.OperationStarted();
			Task<TResult> task = context._taskFactory.Run(action).ContinueWith((Task<TResult> t) =>
			{
				context.OperationCompleted();
				return t.WaitAndUnwrapException();
			}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, context._taskScheduler);
			context.Execute();
			return task.WaitAndUnwrapException();
		}
		finally
		{
			if (context != null)
			{
				((IDisposable)context).Dispose();
			}
		}
	}
}
