using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.Messaging.Internals;

namespace CommunityToolkit.Mvvm.Messaging;

internal static class IMessengerExtensions
{
	private static class MethodInfos
	{
		public static readonly MethodInfo RegisterIRecipient = new Action<IMessenger, IRecipient<object>, Unit>(Register).Method.GetGenericMethodDefinition();
	}

	private static class DiscoveredRecipients
	{
		public static readonly ConditionalWeakTable<Type, Action<IMessenger, object>?> RegistrationMethods = new ConditionalWeakTable<Type, Action<IMessenger, object>>();
	}

	private static class DiscoveredRecipients<TToken> where TToken : IEquatable<TToken>
	{
		public static readonly ConditionalWeakTable<Type, Action<IMessenger, object, TToken>> RegistrationMethods = new ConditionalWeakTable<Type, Action<IMessenger, object, TToken>>();
	}

	private sealed class Observable<TMessage> : IObservable<TMessage> where TMessage : class
	{
		private sealed class Recipient : IRecipient<TMessage>, IDisposable
		{
			private readonly IMessenger messenger;

			private readonly IObserver<TMessage> observer;

			public Recipient(IMessenger messenger, IObserver<TMessage> observer)
			{
				this.messenger = messenger;
				this.observer = observer;
				messenger.Register(this);
			}

			public void Receive(TMessage message)
			{
				observer.OnNext(message);
			}

			public void Dispose()
			{
				messenger.Unregister<TMessage>(this);
			}
		}

		private readonly IMessenger messenger;

		public Observable(IMessenger messenger)
		{
			this.messenger = messenger;
		}

		public IDisposable Subscribe(IObserver<TMessage> observer)
		{
			return new Recipient(messenger, observer);
		}
	}

	private sealed class Observable<TMessage, TToken> : IObservable<TMessage> where TMessage : class where TToken : IEquatable<TToken>
	{
		private sealed class Recipient : IRecipient<TMessage>, IDisposable
		{
			private readonly IMessenger messenger;

			private readonly IObserver<TMessage> observer;

			private readonly TToken token;

			public Recipient(IMessenger messenger, IObserver<TMessage> observer, TToken token)
			{
				this.messenger = messenger;
				this.observer = observer;
				this.token = token;
				messenger.Register(this, token);
			}

			public void Receive(TMessage message)
			{
				observer.OnNext(message);
			}

			public void Dispose()
			{
				messenger.Unregister<TMessage, TToken>(this, token);
			}
		}

		private readonly IMessenger messenger;

		private readonly TToken token;

		public Observable(IMessenger messenger, TToken token)
		{
			this.messenger = messenger;
			this.token = token;
		}

		public IDisposable Subscribe(IObserver<TMessage> observer)
		{
			return new Recipient(messenger, observer, token);
		}
	}

	public static bool IsRegistered<TMessage>(this IMessenger messenger, object recipient) where TMessage : class
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		return messenger.IsRegistered<TMessage, Unit>(recipient, default);
	}

	public static void RegisterAll(this IMessenger messenger, object recipient)
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		Action<IMessenger, object> value = DiscoveredRecipients.RegistrationMethods.GetValue(recipient.GetType(), LoadRegistrationMethodsForType);
		if (value != null)
		{
			value(messenger, recipient);
		}
		else
		{
			messenger.RegisterAll<Unit>(recipient, default);
		}
		static Action<IMessenger, object>? LoadRegistrationMethodsForType(Type recipientType)
		{
			Type type = recipientType.Assembly.GetType("CommunityToolkit.Mvvm.Messaging.__Internals.__IMessengerExtensions");
			if ((object)type != null)
			{
				MethodInfo method = type.GetMethod("CreateAllMessagesRegistrator", new Type[1] { recipientType });
				if ((object)method != null)
				{
					return (Action<IMessenger, object>)method.Invoke(null, new object[1]);
				}
			}
			return null;
		}
	}

	public static void RegisterAll<TToken>(this IMessenger messenger, object recipient, TToken token) where TToken : IEquatable<TToken>
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		ArgumentNullException.For<TToken>.ThrowIfNull(token, "token");
		DiscoveredRecipients<TToken>.RegistrationMethods.GetValue(recipient.GetType(), LoadRegistrationMethodsForType)(messenger, recipient, token);
		static Action<IMessenger, object, TToken> LoadRegistrationMethodsForType(Type recipientType)
		{
			Type type = recipientType.Assembly.GetType("CommunityToolkit.Mvvm.Messaging.__Internals.__IMessengerExtensions");
			if ((object)type != null)
			{
				MethodInfo method = type.GetMethod("CreateAllMessagesRegistratorWithToken", new Type[1] { recipientType });
				if ((object)method != null)
				{
					return (Action<IMessenger, object, TToken>)method.MakeGenericMethod(typeof(TToken)).Invoke(null, new object[1]);
				}
			}
			return LoadRegistrationMethodsForTypeFallback(recipientType);
		}
		static Action<IMessenger, object, TToken> LoadRegistrationMethodsForTypeFallback(Type recipientType)
		{
			MethodInfo[] array = (from interfaceType in recipientType.GetInterfaces()
				where interfaceType.IsGenericType && interfaceType.GetGenericTypeDefinition() == typeof(IRecipient<>)
				let messageType = interfaceType.GenericTypeArguments[0]
				select MethodInfos.RegisterIRecipient.MakeGenericMethod(messageType, typeof(TToken))).ToArray();
			if (array.Length == 0)
			{
				return (IMessenger _, object _, TToken _) =>
				{
				};
			}
			ParameterExpression arg0 = Expression.Parameter(typeof(IMessenger));
			ParameterExpression parameterExpression = Expression.Parameter(typeof(object));
			ParameterExpression arg2 = Expression.Parameter(typeof(TToken));
			UnaryExpression inst1 = Expression.Convert(parameterExpression, recipientType);
			return Expression.Lambda<Action<IMessenger, object, TToken>>(Expression.Block(array.Select((MethodInfo registrationMethod) => Expression.Call(registrationMethod, new Expression[3] { arg0, inst1, arg2 }))), new ParameterExpression[3] { arg0, parameterExpression, arg2 }).Compile();
		}
	}

	public static void Register<TMessage>(this IMessenger messenger, IRecipient<TMessage> recipient) where TMessage : class
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		if (messenger is WeakReferenceMessenger weakReferenceMessenger)
		{
			weakReferenceMessenger.Register<TMessage, Unit>(recipient, default);
			return;
		}
		if (messenger is StrongReferenceMessenger strongReferenceMessenger)
		{
			strongReferenceMessenger.Register<TMessage, Unit>(recipient, default);
			return;
		}
		messenger.Register<IRecipient<TMessage>, TMessage, Unit>(recipient, default, (IRecipient<TMessage> r, TMessage m) =>
		{
			r.Receive(m);
		});
	}

	public static void Register<TMessage, TToken>(this IMessenger messenger, IRecipient<TMessage> recipient, TToken token) where TMessage : class where TToken : IEquatable<TToken>
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		ArgumentNullException.For<TToken>.ThrowIfNull(token, "token");
		if (messenger is WeakReferenceMessenger weakReferenceMessenger)
		{
			weakReferenceMessenger.Register(recipient, token);
			return;
		}
		if (messenger is StrongReferenceMessenger strongReferenceMessenger)
		{
			strongReferenceMessenger.Register(recipient, token);
			return;
		}
		messenger.Register(recipient, token, (IRecipient<TMessage> r, TMessage m) =>
		{
			r.Receive(m);
		});
	}

	public static void Register<TMessage>(this IMessenger messenger, object recipient, MessageHandler<object, TMessage> handler) where TMessage : class
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		System.ExceptionPolyfills.ThrowIfNull(handler, "handler");
		messenger.Register<object, TMessage, Unit>(recipient, default, handler);
	}

	public static void Register<TRecipient, TMessage>(this IMessenger messenger, TRecipient recipient, MessageHandler<TRecipient, TMessage> handler) where TRecipient : class where TMessage : class
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		System.ExceptionPolyfills.ThrowIfNull(handler, "handler");
		messenger.Register<TRecipient, TMessage, Unit>(recipient, default, handler);
	}

	public static void Register<TMessage, TToken>(this IMessenger messenger, object recipient, TToken token, MessageHandler<object, TMessage> handler) where TMessage : class where TToken : IEquatable<TToken>
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		ArgumentNullException.For<TToken>.ThrowIfNull(token, "token");
		System.ExceptionPolyfills.ThrowIfNull(handler, "handler");
		messenger.Register(recipient, token, handler);
	}

	public static void Unregister<TMessage>(this IMessenger messenger, object recipient) where TMessage : class
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		messenger.Unregister<TMessage, Unit>(recipient, default);
	}

	public static TMessage Send<TMessage>(this IMessenger messenger) where TMessage : class, new()
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		return messenger.Send<TMessage, Unit>(new TMessage(), default);
	}

	public static TMessage Send<TMessage>(this IMessenger messenger, TMessage message) where TMessage : class
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		System.ExceptionPolyfills.ThrowIfNull(message, "message");
		return messenger.Send<TMessage, Unit>(message, default);
	}

	public static TMessage Send<TMessage, TToken>(this IMessenger messenger, TToken token) where TMessage : class, new() where TToken : IEquatable<TToken>
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		ArgumentNullException.For<TToken>.ThrowIfNull(token, "token");
		return messenger.Send(new TMessage(), token);
	}

	public static IObservable<TMessage> CreateObservable<TMessage>(this IMessenger messenger) where TMessage : class
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		return new Observable<TMessage>(messenger);
	}

	public static IObservable<TMessage> CreateObservable<TMessage, TToken>(this IMessenger messenger, TToken token) where TMessage : class where TToken : IEquatable<TToken>
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		ArgumentNullException.For<TToken>.ThrowIfNull(token, "token");
		return new Observable<TMessage, TToken>(messenger, token);
	}
}
