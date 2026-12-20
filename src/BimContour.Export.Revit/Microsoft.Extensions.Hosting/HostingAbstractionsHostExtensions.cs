using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.Extensions.Hosting;

internal static class HostingAbstractionsHostExtensions
{
	public static void Start(this IHost host)
	{
		host.StartAsync().GetAwaiter().GetResult();
	}

	public static async Task StopAsync(this IHost host, TimeSpan timeout)
	{
		using CancellationTokenSource cts = new CancellationTokenSource(timeout);
		await host.StopAsync(cts.Token).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static void WaitForShutdown(this IHost host)
	{
		host.WaitForShutdownAsync().GetAwaiter().GetResult();
	}

	public static void Run(this IHost host)
	{
		host.RunAsync().GetAwaiter().GetResult();
	}

	public static async Task RunAsync(this IHost host, CancellationToken token = default(CancellationToken))
	{
		object obj = null;
		try
		{
			await host.StartAsync(token).ConfigureAwait(continueOnCapturedContext: false);
			await host.WaitForShutdownAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception obj2)
		{
			obj = obj2;
		}
		if (host is IAsyncDisposable asyncDisposable)
		{
			await asyncDisposable.DisposeAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			host.Dispose();
		}
		object obj3 = obj;
		if (obj3 != null)
		{
			ExceptionDispatchInfo.Capture((Exception)obj3).Throw();
		}
	}

	public static async Task WaitForShutdownAsync(this IHost host, CancellationToken token = default(CancellationToken))
	{
		IHostApplicationLifetime requiredService = host.Services.GetRequiredService<IHostApplicationLifetime>();
		token.Register((object state) =>
		{
			((IHostApplicationLifetime)state).StopApplication();
		}, requiredService);
		TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>(TaskCreationOptions.RunContinuationsAsynchronously);
		requiredService.ApplicationStopping.Register((object obj) =>
		{
			((TaskCompletionSource<object>)obj).TrySetResult(null);
		}, taskCompletionSource);
		await taskCompletionSource.Task.ConfigureAwait(continueOnCapturedContext: false);
		await host.StopAsync(CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
	}
}
