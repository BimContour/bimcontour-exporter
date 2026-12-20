using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Nito.AsyncEx.Synchronous;
using Nito.Disposables;

namespace Nito.AsyncEx;

[DebuggerTypeProxy(typeof(DebugView))]
internal sealed class AsyncContextThread : SingleDisposable<AsyncContext>
{
	[DebuggerNonUserCode]
	internal sealed class DebugView
	{
		private readonly AsyncContextThread _thread;

		public AsyncContext Context => _thread.Context;

		public object Thread => _thread._thread;

		public DebugView(AsyncContextThread thread)
		{
			_thread = thread;
		}
	}

	private readonly Task _thread;

	public AsyncContext Context { get; }

	public TaskFactory Factory => Context.Factory;

	private static AsyncContext CreateAsyncContext()
	{
		AsyncContext asyncContext = new AsyncContext();
		asyncContext.SynchronizationContext.OperationStarted();
		return asyncContext;
	}

	private AsyncContextThread(AsyncContext context)
		: base(context)
	{
		Context = context;
		_thread = Task.Factory.StartNew(Execute, CancellationToken.None, TaskCreationOptions.LongRunning | TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
	}

	public AsyncContextThread()
		: this(CreateAsyncContext())
	{
	}

	private void Execute()
	{
		using (Context)
		{
			Context.Execute();
		}
	}

	private void AllowThreadToExit()
	{
		Context.SynchronizationContext.OperationCompleted();
	}

	public Task JoinAsync()
	{
		Dispose();
		return _thread;
	}

	public void Join()
	{
		JoinAsync().WaitAndUnwrapException();
	}

	protected override void Dispose(AsyncContext context)
	{
		AllowThreadToExit();
	}
}
