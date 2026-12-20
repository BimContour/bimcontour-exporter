using System;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.Mvvm.Messaging.Internals;

internal readonly struct Type2(Type tMessage, Type tToken) : IEquatable<Type2>
{
	public readonly Type TMessage = tMessage;

	public readonly Type TToken = tToken;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(Type2 other)
	{
		if (TMessage == other.TMessage)
		{
			return TToken == other.TToken;
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is Type2 other)
		{
			return Equals(other);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override int GetHashCode()
	{
		int hashCode = TMessage.GetHashCode();
		hashCode = (hashCode << 5) + hashCode;
		return hashCode + TToken.GetHashCode();
	}
}
