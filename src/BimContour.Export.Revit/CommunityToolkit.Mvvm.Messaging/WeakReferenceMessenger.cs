using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CommunityToolkit.Mvvm.Messaging.Internals;

namespace CommunityToolkit.Mvvm.Messaging;

internal sealed class WeakReferenceMessenger : IMessenger
{
	private readonly Dictionary2<Type2, ConditionalWeakTable2<object, object?>> recipientsMap = new Dictionary2<Type2, ConditionalWeakTable2<object, object>>();

	public static WeakReferenceMessenger Default { get; } = new WeakReferenceMessenger();

	public WeakReferenceMessenger()
	{
		Gen2GcCallback.Register(Gen2GcCallbackProxy, this);
		static void Gen2GcCallbackProxy(object target)
		{
			((WeakReferenceMessenger)target).CleanupWithNonBlockingLock();
		}
	}

	public bool IsRegistered<TMessage, TToken>(object recipient, TToken token) where TMessage : class where TToken : IEquatable<TToken>
	{
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		ArgumentNullException.For<TToken>.ThrowIfNull(token, "token");
		lock (recipientsMap)
		{
			Type2 key = new Type2(typeof(TMessage), typeof(TToken));
			if (!recipientsMap.TryGetValue(key, out ConditionalWeakTable2<object, object> value))
			{
				return false;
			}
			object value2;
			if (typeof(TToken) == typeof(Unit))
			{
				return value.TryGetValue(recipient, out value2);
			}
			object value3;
			return value.TryGetValue(recipient, out value3) && Unsafe.As<Dictionary2<TToken, object>>(value3).ContainsKey(token);
		}
	}

	public void Register<TRecipient, TMessage, TToken>(TRecipient recipient, TToken token, MessageHandler<TRecipient, TMessage> handler) where TRecipient : class where TMessage : class where TToken : IEquatable<TToken>
	{
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		ArgumentNullException.For<TToken>.ThrowIfNull(token, "token");
		System.ExceptionPolyfills.ThrowIfNull(handler, "handler");
		Register<TMessage, TToken>(recipient, token, new MessageHandlerDispatcher.For<TRecipient, TMessage>(handler));
	}

	internal void Register<TMessage, TToken>(IRecipient<TMessage> recipient, TToken token) where TMessage : class where TToken : IEquatable<TToken>
	{
		Register<TMessage, TToken>(recipient, token, null);
	}

	private void Register<TMessage, TToken>(object recipient, TToken token, MessageHandlerDispatcher? dispatcher) where TMessage : class where TToken : IEquatable<TToken>
	{
		lock (recipientsMap)
		{
			Type2 key = new Type2(typeof(TMessage), typeof(TToken));
			ref ConditionalWeakTable2<object, object> orAddValueRef = ref recipientsMap.GetOrAddValueRef(key);
			if (orAddValueRef == null)
			{
				orAddValueRef = new ConditionalWeakTable2<object, object>();
			}
			if (typeof(TToken) == typeof(Unit))
			{
				if (!orAddValueRef.TryAdd(recipient, dispatcher))
				{
					ThrowInvalidOperationExceptionForDuplicateRegistration();
				}
				return;
			}
			ref object? orAddValueRef2 = ref Unsafe.As<Dictionary2<TToken, object>>(orAddValueRef.GetValue(recipient, (object _) => new Dictionary2<TToken, object>())).GetOrAddValueRef(token);
			if (orAddValueRef2 != null)
			{
				ThrowInvalidOperationExceptionForDuplicateRegistration();
			}
			orAddValueRef2 = dispatcher;
		}
	}

	public void UnregisterAll(object recipient)
	{
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		lock (recipientsMap)
		{
			Dictionary2<Type2, ConditionalWeakTable2<object, object>>.Enumerator enumerator = recipientsMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.GetValue().Remove(recipient);
			}
		}
	}

	public void UnregisterAll<TToken>(object recipient, TToken token) where TToken : IEquatable<TToken>
	{
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		ArgumentNullException.For<TToken>.ThrowIfNull(token, "token");
		if (typeof(TToken) == typeof(Unit))
		{
			throw new NotImplementedException();
		}
		lock (recipientsMap)
		{
			Dictionary2<Type2, ConditionalWeakTable2<object, object>>.Enumerator enumerator = recipientsMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.GetKey().TToken == typeof(TToken) && enumerator.GetValue().TryGetValue(recipient, out object value))
				{
					Unsafe.As<Dictionary2<TToken, object>>(value).TryRemove(token);
				}
			}
		}
	}

	public void Unregister<TMessage, TToken>(object recipient, TToken token) where TMessage : class where TToken : IEquatable<TToken>
	{
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		ArgumentNullException.For<TToken>.ThrowIfNull(token, "token");
		lock (recipientsMap)
		{
			Type2 key = new Type2(typeof(TMessage), typeof(TToken));
			if (recipientsMap.TryGetValue(key, out ConditionalWeakTable2<object, object> value))
			{
				object value2;
				if (typeof(TToken) == typeof(Unit))
				{
					value.Remove(recipient);
				}
				else if (value.TryGetValue(recipient, out value2))
				{
					Unsafe.As<Dictionary2<TToken, object>>(value2).TryRemove(token);
				}
			}
		}
	}

	public TMessage Send<TMessage, TToken>(TMessage message, TToken token) where TMessage : class where TToken : IEquatable<TToken>
	{
		System.ExceptionPolyfills.ThrowIfNull(message, "message");
		ArgumentNullException.For<TToken>.ThrowIfNull(token, "token");
		int num = 0;
		ArrayPoolBufferWriter<object> arrayPoolBufferWriter;
		lock (recipientsMap)
		{
			Type2 key = new Type2(typeof(TMessage), typeof(TToken));
			if (!recipientsMap.TryGetValue(key, out ConditionalWeakTable2<object, object> value))
			{
				return message;
			}
			arrayPoolBufferWriter = ArrayPoolBufferWriter<object>.Create();
			ConditionalWeakTable2<object, object>.Enumerator enumerator = value.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object value2;
					if (typeof(TToken) == typeof(Unit))
					{
						arrayPoolBufferWriter.Add(enumerator.GetValue());
						arrayPoolBufferWriter.Add(enumerator.GetKey());
						num++;
					}
					else if (Unsafe.As<Dictionary2<TToken, object>>(enumerator.GetValue()).TryGetValue(token, out value2))
					{
						arrayPoolBufferWriter.Add(value2);
						arrayPoolBufferWriter.Add(enumerator.GetKey());
						num++;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}
		try
		{
			SendAll(arrayPoolBufferWriter.Span, num, message);
			return message;
		}
		finally
		{
			arrayPoolBufferWriter.Dispose();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void SendAll<TMessage>(ReadOnlySpan<object?> pairs, int i, TMessage message) where TMessage : class
	{
		ReadOnlySpan<object> span = pairs.Slice(0, 2 * i);
		ref object reference = ref MemoryMarshal.GetReference(span);
		ref object right = ref Unsafe.Add(ref reference, span.Length);
		while (Unsafe.IsAddressLessThan(ref reference, ref right))
		{
			object obj = reference;
			object obj2 = Unsafe.Add(ref reference, 1);
			if (obj == null)
			{
				Unsafe.As<IRecipient<TMessage>>(obj2).Receive(message);
			}
			else
			{
				Unsafe.As<MessageHandlerDispatcher>(obj).Invoke(obj2, message);
			}
			reference = ref Unsafe.Add(ref reference, 2);
		}
	}

	public void Cleanup()
	{
		lock (recipientsMap)
		{
			CleanupWithoutLock();
		}
	}

	public void Reset()
	{
		lock (recipientsMap)
		{
			recipientsMap.Clear();
		}
	}

	private void CleanupWithNonBlockingLock()
	{
		object obj = recipientsMap;
		bool lockTaken = false;
		try
		{
			Monitor.TryEnter(obj, ref lockTaken);
			if (lockTaken)
			{
				CleanupWithoutLock();
			}
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(obj);
			}
		}
	}

	private void CleanupWithoutLock()
	{
		ArrayPoolBufferWriter<Type2> arrayPoolBufferWriter = ArrayPoolBufferWriter<Type2>.Create();
		try
		{
			ArrayPoolBufferWriter<object> arrayPoolBufferWriter2 = ArrayPoolBufferWriter<object>.Create();
			try
			{
				Dictionary2<Type2, ConditionalWeakTable2<object, object>>.Enumerator enumerator = recipientsMap.GetEnumerator();
				while (enumerator.MoveNext())
				{
					arrayPoolBufferWriter2.Reset();
					bool flag = false;
					if (enumerator.GetKey().TToken == typeof(Unit))
					{
						ConditionalWeakTable2<object, object>.Enumerator enumerator2 = enumerator.GetValue().GetEnumerator();
						try
						{
							if (enumerator2.MoveNext())
							{
								flag = true;
							}
						}
						finally
						{
							enumerator2.Dispose();
						}
					}
					else
					{
						ConditionalWeakTable2<object, object>.Enumerator enumerator3 = enumerator.GetValue().GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								if (Unsafe.As<IDictionary2>(enumerator3.GetValue()).Count == 0)
								{
									arrayPoolBufferWriter2.Add(enumerator3.GetKey());
								}
								else
								{
									flag = true;
								}
							}
						}
						finally
						{
							enumerator3.Dispose();
						}
						ReadOnlySpan<object> span = arrayPoolBufferWriter2.Span;
						for (int i = 0; i < span.Length; i++)
						{
							object key = span[i];
							enumerator.GetValue().Remove(key);
						}
					}
					if (!flag)
					{
						arrayPoolBufferWriter.Add(enumerator.GetKey());
					}
				}
				ReadOnlySpan<Type2> span2 = arrayPoolBufferWriter.Span;
				for (int i = 0; i < span2.Length; i++)
				{
					Type2 key2 = span2[i];
					recipientsMap.TryRemove(key2);
				}
			}
			finally
			{
				arrayPoolBufferWriter2.Dispose();
			}
		}
		finally
		{
			arrayPoolBufferWriter.Dispose();
		}
	}

	private static void ThrowInvalidOperationExceptionForDuplicateRegistration()
	{
		throw new InvalidOperationException("The target recipient has already subscribed to the target message.");
	}
}
