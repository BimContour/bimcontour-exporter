using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;
using CommunityToolkit.Mvvm.Messaging.Internals;

namespace CommunityToolkit.Mvvm.Messaging;

internal sealed class StrongReferenceMessenger : IMessenger
{
	private sealed class Mapping : Dictionary2<Recipient, object?>, IMapping, IDictionary2<Recipient>, IDictionary2
	{
		public Type2 TypeArguments { get; }

		private Mapping(Type messageType)
		{
			TypeArguments = new Type2(messageType, typeof(Unit));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Mapping Create<TMessage>() where TMessage : class
		{
			return new Mapping(typeof(TMessage));
		}
	}

	private sealed class Mapping<TToken> : Dictionary2<Recipient, Dictionary2<TToken, object?>>, IMapping, IDictionary2<Recipient>, IDictionary2 where TToken : IEquatable<TToken>
	{
		public Type2 TypeArguments { get; }

		private Mapping(Type messageType)
		{
			TypeArguments = new Type2(messageType, typeof(TToken));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Mapping<TToken> Create<TMessage>() where TMessage : class
		{
			return new Mapping<TToken>(typeof(TMessage));
		}
	}

	private interface IMapping : IDictionary2<Recipient>, IDictionary2
	{
		Type2 TypeArguments { get; }
	}

	private readonly struct Recipient(object target) : IEquatable<Recipient>
	{
		public readonly object Target = target;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(Recipient other)
		{
			return Target == other.Target;
		}

		public override bool Equals(object? obj)
		{
			if (obj is Recipient other)
			{
				return Equals(other);
			}
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override int GetHashCode()
		{
			return RuntimeHelpers.GetHashCode(Target);
		}
	}

	private readonly Dictionary2<Recipient, HashSet<IMapping>> recipientsMap = new Dictionary2<Recipient, HashSet<IMapping>>();

	private readonly Dictionary2<Type2, IMapping> typesMap = new Dictionary2<Type2, IMapping>();

	public static StrongReferenceMessenger Default { get; } = new StrongReferenceMessenger();

	public bool IsRegistered<TMessage, TToken>(object recipient, TToken token) where TMessage : class where TToken : IEquatable<TToken>
	{
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		ArgumentNullException.For<TToken>.ThrowIfNull(token, "token");
		lock (recipientsMap)
		{
			if (typeof(TToken) == typeof(Unit))
			{
				if (!TryGetMapping<TMessage>(out Mapping mapping))
				{
					return false;
				}
				Recipient key = new Recipient(recipient);
				return mapping.ContainsKey(key);
			}
			if (!TryGetMapping<TMessage, TToken>(out Mapping<TToken> mapping2))
			{
				return false;
			}
			Recipient key2 = new Recipient(recipient);
			Dictionary2<TToken, object> value;
			return mapping2.TryGetValue(key2, out value) && value.ContainsKey(token);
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
			Recipient key = new Recipient(recipient);
			IMapping item;
			if (typeof(TToken) == typeof(Unit))
			{
				Mapping orAddMapping = GetOrAddMapping<TMessage>();
				ref object? orAddValueRef = ref orAddMapping.GetOrAddValueRef(key);
				if (orAddValueRef != null)
				{
					ThrowInvalidOperationExceptionForDuplicateRegistration();
				}
				orAddValueRef = dispatcher;
				item = orAddMapping;
			}
			else
			{
				Mapping<TToken> orAddMapping2 = GetOrAddMapping<TMessage, TToken>();
				ref Dictionary2<TToken, object> orAddValueRef2 = ref orAddMapping2.GetOrAddValueRef(key);
				if (orAddValueRef2 == null)
				{
					orAddValueRef2 = new Dictionary2<TToken, object>();
				}
				ref object? orAddValueRef3 = ref orAddValueRef2.GetOrAddValueRef(token);
				if (orAddValueRef3 != null)
				{
					ThrowInvalidOperationExceptionForDuplicateRegistration();
				}
				orAddValueRef3 = dispatcher;
				item = orAddMapping2;
			}
			ref HashSet<IMapping> orAddValueRef4 = ref recipientsMap.GetOrAddValueRef(key);
			if (orAddValueRef4 == null)
			{
				orAddValueRef4 = new HashSet<IMapping>();
			}
			orAddValueRef4.Add(item);
		}
	}

	public void UnregisterAll(object recipient)
	{
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		lock (recipientsMap)
		{
			Recipient key = new Recipient(recipient);
			if (!recipientsMap.TryGetValue(key, out HashSet<IMapping> value))
			{
				return;
			}
			foreach (IMapping item in value)
			{
				if (item.TryRemove(key) && item.Count == 0)
				{
					typesMap.TryRemove(item.TypeArguments);
				}
			}
			recipientsMap.TryRemove(key);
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
		bool lockTaken = false;
		object[] array = null;
		int length = 0;
		try
		{
			Monitor.Enter(recipientsMap, ref lockTaken);
			Recipient key = new Recipient(recipient);
			if (!recipientsMap.TryGetValue(key, out HashSet<IMapping> value))
			{
				return;
			}
			array = ArrayPool<object>.Shared.Rent(value.Count);
			foreach (IMapping item in value)
			{
				if (item is IDictionary2<Recipient, IDictionary2<TToken>> dictionary)
				{
					array[length++] = dictionary;
				}
			}
			Span<object> span = MemoryExtensions.AsSpan(array, 0, length);
			for (int i = 0; i < span.Length; i++)
			{
				IDictionary2<Recipient, IDictionary2<TToken>> dictionary2 = Unsafe.As<IDictionary2<Recipient, IDictionary2<TToken>>>(span[i]);
				IDictionary2<TToken> dictionary3 = dictionary2[key];
				if (dictionary3.TryRemove(token) && dictionary3.Count == 0)
				{
					dictionary2.TryRemove(key);
					IMapping mapping = Unsafe.As<IMapping>(dictionary2);
					value.Remove(mapping);
					if (value.Count == 0)
					{
						recipientsMap.TryRemove(key);
					}
					if (dictionary2.Count == 0)
					{
						typesMap.TryRemove(mapping.TypeArguments);
					}
				}
			}
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(recipientsMap);
			}
			if (array != null)
			{
				MemoryExtensions.AsSpan(array, 0, length).Clear();
				ArrayPool<object>.Shared.Return(array);
			}
		}
	}

	public void Unregister<TMessage, TToken>(object recipient, TToken token) where TMessage : class where TToken : IEquatable<TToken>
	{
		System.ExceptionPolyfills.ThrowIfNull(recipient, "recipient");
		ArgumentNullException.For<TToken>.ThrowIfNull(token, "token");
		lock (recipientsMap)
		{
			if (typeof(TToken) == typeof(Unit))
			{
				if (!TryGetMapping<TMessage>(out Mapping mapping))
				{
					return;
				}
				Recipient key = new Recipient(recipient);
				if (mapping.TryRemove(key))
				{
					mapping.TryRemove(key);
					if (mapping.Count == 0)
					{
						typesMap.TryRemove(mapping.TypeArguments);
					}
					HashSet<IMapping> hashSet = recipientsMap[key];
					hashSet.Remove(mapping);
					if (hashSet.Count == 0)
					{
						recipientsMap.TryRemove(key);
					}
				}
			}
			else
			{
				if (!TryGetMapping<TMessage, TToken>(out Mapping<TToken> mapping2))
				{
					return;
				}
				Recipient key2 = new Recipient(recipient);
				if (mapping2.TryGetValue(key2, out Dictionary2<TToken, object> value) && value.TryRemove(token) && value.Count == 0)
				{
					mapping2.TryRemove(key2);
					if (mapping2.Count == 0)
					{
						typesMap.TryRemove(mapping2.TypeArguments);
					}
					HashSet<IMapping> hashSet2 = recipientsMap[key2];
					hashSet2.Remove(mapping2);
					if (hashSet2.Count == 0)
					{
						recipientsMap.TryRemove(key2);
					}
				}
			}
		}
	}

	public TMessage Send<TMessage, TToken>(TMessage message, TToken token) where TMessage : class where TToken : IEquatable<TToken>
	{
		System.ExceptionPolyfills.ThrowIfNull(message, "message");
		ArgumentNullException.For<TToken>.ThrowIfNull(token, "token");
		int num = 0;
		Span<object> span;
		object[] array;
		lock (recipientsMap)
		{
			Mapping<TToken> mapping2;
			if (typeof(TToken) == typeof(Unit))
			{
				if (TryGetMapping<TMessage>(out Mapping mapping))
				{
					int count = mapping.Count;
					if (count != 0)
					{
						span = (array = ArrayPool<object>.Shared.Rent(2 * count));
						Dictionary2<Recipient, object>.Enumerator enumerator = mapping.GetEnumerator();
						while (enumerator.MoveNext())
						{
							span[2 * num] = enumerator.GetValue();
							span[2 * num + 1] = enumerator.GetKey().Target;
							num++;
						}
						goto IL_015d;
					}
				}
			}
			else if (TryGetMapping<TMessage, TToken>(out mapping2))
			{
				int count2 = mapping2.Count;
				if (count2 != 0)
				{
					span = (array = ArrayPool<object>.Shared.Rent(2 * count2));
					Dictionary2<Recipient, Dictionary2<TToken, object>>.Enumerator enumerator2 = mapping2.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						if (enumerator2.GetValue().TryGetValue(token, out var value))
						{
							span[2 * num] = value;
							span[2 * num + 1] = enumerator2.GetKey().Target;
							num++;
						}
					}
					goto IL_015d;
				}
			}
		}
		goto IL_0183;
		IL_015d:
		try
		{
			WeakReferenceMessenger.SendAll(span, num, message);
		}
		finally
		{
			Array.Clear(array, 0, 2 * num);
			ArrayPool<object>.Shared.Return(array);
		}
		goto IL_0183;
		IL_0183:
		return message;
	}

	void IMessenger.Cleanup()
	{
	}

	public void Reset()
	{
		lock (recipientsMap)
		{
			recipientsMap.Clear();
			typesMap.Clear();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool TryGetMapping<TMessage>([_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNullWhen(true)] out Mapping? mapping) where TMessage : class
	{
		Type2 key = new Type2(typeof(TMessage), typeof(Unit));
		if (typesMap.TryGetValue(key, out IMapping value))
		{
			mapping = Unsafe.As<Mapping>(value);
			return true;
		}
		mapping = null;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool TryGetMapping<TMessage, TToken>([_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNullWhen(true)] out Mapping<TToken>? mapping) where TMessage : class where TToken : IEquatable<TToken>
	{
		Type2 key = new Type2(typeof(TMessage), typeof(TToken));
		if (typesMap.TryGetValue(key, out IMapping value))
		{
			mapping = Unsafe.As<Mapping<TToken>>(value);
			return true;
		}
		mapping = null;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private Mapping GetOrAddMapping<TMessage>() where TMessage : class
	{
		Type2 key = new Type2(typeof(TMessage), typeof(Unit));
		ref IMapping orAddValueRef = ref typesMap.GetOrAddValueRef(key);
		if (orAddValueRef == null)
		{
			orAddValueRef = Mapping.Create<TMessage>();
		}
		return Unsafe.As<Mapping>(orAddValueRef);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private Mapping<TToken> GetOrAddMapping<TMessage, TToken>() where TMessage : class where TToken : IEquatable<TToken>
	{
		Type2 key = new Type2(typeof(TMessage), typeof(TToken));
		ref IMapping orAddValueRef = ref typesMap.GetOrAddValueRef(key);
		if (orAddValueRef == null)
		{
			orAddValueRef = Mapping<TToken>.Create<TMessage>();
		}
		return Unsafe.As<Mapping<TToken>>(orAddValueRef);
	}

	private static void ThrowInvalidOperationExceptionForDuplicateRegistration()
	{
		throw new InvalidOperationException("The target recipient has already subscribed to the target message.");
	}
}
