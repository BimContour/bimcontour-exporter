using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace CommunityToolkit.Mvvm.Messaging.Messages;

internal class AsyncCollectionRequestMessage<T> : IAsyncEnumerable<T>
{
	private readonly List<(Task<T>?, Func<CancellationToken, Task<T>>?)> responses = new List<(Task<T>, Func<CancellationToken, Task<T>>)>();

	private readonly CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

	public CancellationToken CancellationToken => cancellationTokenSource.Token;

	public void Reply(T response)
	{
		Reply(Task.FromResult(response));
	}

	public void Reply(Task<T> response)
	{
		System.ExceptionPolyfills.ThrowIfNull(response, "response");
		responses.Add((response, null));
	}

	public void Reply(Func<CancellationToken, Task<T>> response)
	{
		System.ExceptionPolyfills.ThrowIfNull(response, "response");
		responses.Add((null, response));
	}

	public async Task<IReadOnlyCollection<T>> GetResponsesAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (cancellationToken.CanBeCanceled)
		{
			cancellationToken.Register(cancellationTokenSource.Cancel);
		}
		List<T> results = new List<T>(responses.Count);
		ConfiguredCancelableAsyncEnumerable<T>.Enumerator asyncEnumerator = this.WithCancellation(cancellationToken).ConfigureAwait(continueOnCapturedContext: false).GetAsyncEnumerator();
		object obj = null;
		try
		{
			while (await asyncEnumerator.MoveNextAsync())
			{
				T current = asyncEnumerator.Current;
				results.Add(current);
			}
		}
		catch (Exception obj2)
		{
			obj = obj2;
		}
		await asyncEnumerator.DisposeAsync();
		object obj3 = obj;
		if (obj3 != null)
		{
			ExceptionDispatchInfo.Capture((Exception)obj3).Throw();
		}
		return results;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public async IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (cancellationToken.CanBeCanceled)
		{
			cancellationToken.Register(cancellationTokenSource.Cancel);
		}
		foreach (var (task, func) in responses)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				yield break;
			}
			if (task != null)
			{
				yield return await task.ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				yield return await func(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}
}
