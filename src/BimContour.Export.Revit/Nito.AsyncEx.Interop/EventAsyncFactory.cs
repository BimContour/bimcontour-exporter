using System;
using System.Threading;
using System.Threading.Tasks;

namespace Nito.AsyncEx.Interop;

internal static class EventAsyncFactory
{
	public static async Task<TEventArguments> FromAnyEvent<TDelegate, TEventArguments>(Func<Action<TEventArguments>, TDelegate> convert, Action<TDelegate> subscribe, Action<TDelegate> unsubscribe, CancellationToken cancellationToken, bool unsubscribeOnCapturedContext)
	{
		if (convert == null)
		{
			throw new ArgumentNullException("convert");
		}
		if (subscribe == null)
		{
			throw new ArgumentNullException("subscribe");
		}
		if (unsubscribe == null)
		{
			throw new ArgumentNullException("unsubscribe");
		}
		cancellationToken.ThrowIfCancellationRequested();
		TaskCompletionSource<TEventArguments> tcs = TaskCompletionSourceExtensions.CreateAsyncTaskSource<TEventArguments>();
		TDelegate subscription = convert((TEventArguments result) =>
		{
			tcs.TrySetResult(result);
		});
		try
		{
			using (cancellationToken.Register(() =>
			{
				tcs.TrySetCanceled();
			}, useSynchronizationContext: false))
			{
				subscribe(subscription);
				return await tcs.Task.ConfigureAwait(unsubscribeOnCapturedContext);
			}
		}
		finally
		{
			unsubscribe(subscription);
		}
	}

	public static Task<TEventArguments> FromAnyEvent<TDelegate, TEventArguments>(Func<Action<TEventArguments>, TDelegate> convert, Action<TDelegate> subscribe, Action<TDelegate> unsubscribe, CancellationToken cancellationToken)
	{
		return FromAnyEvent(convert, subscribe, unsubscribe, cancellationToken, unsubscribeOnCapturedContext: true);
	}

	public static Task<TEventArguments> FromAnyEvent<TDelegate, TEventArguments>(Func<Action<TEventArguments>, TDelegate> convert, Action<TDelegate> subscribe, Action<TDelegate> unsubscribe)
	{
		return FromAnyEvent(convert, subscribe, unsubscribe, CancellationToken.None, unsubscribeOnCapturedContext: true);
	}

	public static Task<EventArguments<object, EventArgs>> FromEvent(Action<EventHandler> subscribe, Action<EventHandler> unsubscribe, CancellationToken cancellationToken, bool unsubscribeOnCapturedContext)
	{
		return FromAnyEvent<EventHandler, EventArguments<object, EventArgs>>((Action<EventArguments<object, EventArgs>> x) => (object sender, EventArgs args) =>
		{
			x(CreateEventArguments(sender, args));
		}, subscribe, unsubscribe, cancellationToken, unsubscribeOnCapturedContext);
	}

	public static Task<EventArguments<object, EventArgs>> FromEvent(Action<EventHandler> subscribe, Action<EventHandler> unsubscribe, CancellationToken cancellationToken)
	{
		return FromEvent(subscribe, unsubscribe, cancellationToken, unsubscribeOnCapturedContext: true);
	}

	public static Task<EventArguments<object, EventArgs>> FromEvent(Action<EventHandler> subscribe, Action<EventHandler> unsubscribe)
	{
		return FromEvent(subscribe, unsubscribe, CancellationToken.None, unsubscribeOnCapturedContext: true);
	}

	public static Task<EventArguments<object, TEventArgs>> FromEvent<TEventArgs>(Action<EventHandler<TEventArgs>> subscribe, Action<EventHandler<TEventArgs>> unsubscribe, CancellationToken cancellationToken, bool unsubscribeOnCapturedContext)
	{
		return FromAnyEvent<EventHandler<TEventArgs>, EventArguments<object, TEventArgs>>((Action<EventArguments<object, TEventArgs>> x) => (object sender, TEventArgs args) =>
		{
			x(CreateEventArguments(sender, args));
		}, subscribe, unsubscribe, cancellationToken, unsubscribeOnCapturedContext);
	}

	public static Task<EventArguments<object, TEventArgs>> FromEvent<TEventArgs>(Action<EventHandler<TEventArgs>> subscribe, Action<EventHandler<TEventArgs>> unsubscribe, CancellationToken cancellationToken)
	{
		return FromEvent(subscribe, unsubscribe, cancellationToken, unsubscribeOnCapturedContext: true);
	}

	public static Task<EventArguments<object, TEventArgs>> FromEvent<TEventArgs>(Action<EventHandler<TEventArgs>> subscribe, Action<EventHandler<TEventArgs>> unsubscribe)
	{
		return FromEvent(subscribe, unsubscribe, CancellationToken.None, unsubscribeOnCapturedContext: true);
	}

	public static Task<EventArguments<object, TEventArgs>> FromEvent<TDelegate, TEventArgs>(Func<EventHandler<TEventArgs>, TDelegate> convert, Action<TDelegate> subscribe, Action<TDelegate> unsubscribe, CancellationToken cancellationToken, bool unsubscribeOnCapturedContext)
	{
		return FromAnyEvent((Action<EventArguments<object, TEventArgs>> x) => convert((object sender, TEventArgs args) =>
		{
			x(CreateEventArguments(sender, args));
		}), subscribe, unsubscribe, cancellationToken, unsubscribeOnCapturedContext);
	}

	public static Task<EventArguments<object, TEventArgs>> FromEvent<TDelegate, TEventArgs>(Func<EventHandler<TEventArgs>, TDelegate> convert, Action<TDelegate> subscribe, Action<TDelegate> unsubscribe, CancellationToken cancellationToken)
	{
		return FromEvent(convert, subscribe, unsubscribe, cancellationToken, unsubscribeOnCapturedContext: true);
	}

	public static Task<EventArguments<object, TEventArgs>> FromEvent<TDelegate, TEventArgs>(Func<EventHandler<TEventArgs>, TDelegate> convert, Action<TDelegate> subscribe, Action<TDelegate> unsubscribe)
	{
		return FromEvent(convert, subscribe, unsubscribe, CancellationToken.None, unsubscribeOnCapturedContext: true);
	}

	public static Task<EventArguments<TSender, TEventArgs>> FromActionEvent<TSender, TEventArgs>(Action<Action<TSender, TEventArgs>> subscribe, Action<Action<TSender, TEventArgs>> unsubscribe, CancellationToken cancellationToken, bool unsubscribeOnCapturedContext)
	{
		return FromAnyEvent<Action<TSender, TEventArgs>, EventArguments<TSender, TEventArgs>>((Action<EventArguments<TSender, TEventArgs>> x) => (TSender sender, TEventArgs args) =>
		{
			x(CreateEventArguments(sender, args));
		}, subscribe, unsubscribe, cancellationToken, unsubscribeOnCapturedContext);
	}

	public static Task<EventArguments<TSender, TEventArgs>> FromActionEvent<TSender, TEventArgs>(Action<Action<TSender, TEventArgs>> subscribe, Action<Action<TSender, TEventArgs>> unsubscribe, CancellationToken cancellationToken)
	{
		return FromActionEvent(subscribe, unsubscribe, cancellationToken, unsubscribeOnCapturedContext: true);
	}

	public static Task<EventArguments<TSender, TEventArgs>> FromActionEvent<TSender, TEventArgs>(Action<Action<TSender, TEventArgs>> subscribe, Action<Action<TSender, TEventArgs>> unsubscribe)
	{
		return FromActionEvent(subscribe, unsubscribe, CancellationToken.None, unsubscribeOnCapturedContext: true);
	}

	public static Task<TEventArgs> FromActionEvent<TEventArgs>(Action<Action<TEventArgs>> subscribe, Action<Action<TEventArgs>> unsubscribe, CancellationToken cancellationToken, bool unsubscribeOnCapturedContext)
	{
		return FromAnyEvent((Action<TEventArgs> x) => x, subscribe, unsubscribe, cancellationToken, unsubscribeOnCapturedContext);
	}

	public static Task<TEventArgs> FromActionEvent<TEventArgs>(Action<Action<TEventArgs>> subscribe, Action<Action<TEventArgs>> unsubscribe, CancellationToken cancellationToken)
	{
		return FromActionEvent(subscribe, unsubscribe, cancellationToken, unsubscribeOnCapturedContext: true);
	}

	public static Task<TEventArgs> FromActionEvent<TEventArgs>(Action<Action<TEventArgs>> subscribe, Action<Action<TEventArgs>> unsubscribe)
	{
		return FromActionEvent(subscribe, unsubscribe, CancellationToken.None, unsubscribeOnCapturedContext: true);
	}

	public static Task FromActionEvent(Action<Action> subscribe, Action<Action> unsubscribe, CancellationToken cancellationToken, bool unsubscribeOnCapturedContext)
	{
		return FromAnyEvent<Action, object>((Action<object?> x) => () =>
		{
			x(null);
		}, subscribe, unsubscribe, cancellationToken, unsubscribeOnCapturedContext);
	}

	public static Task FromActionEvent(Action<Action> subscribe, Action<Action> unsubscribe, CancellationToken cancellationToken)
	{
		return FromActionEvent(subscribe, unsubscribe, cancellationToken, unsubscribeOnCapturedContext: true);
	}

	public static Task FromActionEvent(Action<Action> subscribe, Action<Action> unsubscribe)
	{
		return FromActionEvent(subscribe, unsubscribe, CancellationToken.None, unsubscribeOnCapturedContext: true);
	}

	private static EventArguments<TSender, TEventArgs> CreateEventArguments<TSender, TEventArgs>(TSender sender, TEventArgs eventArgs)
	{
		return new EventArguments<TSender, TEventArgs>
		{
			Sender = sender,
			EventArgs = eventArgs
		};
	}
}
