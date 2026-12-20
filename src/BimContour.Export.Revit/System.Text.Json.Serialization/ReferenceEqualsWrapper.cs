using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization;

internal readonly struct ReferenceEqualsWrapper(object obj) : IEquatable<ReferenceEqualsWrapper>
{
	private readonly object _object = obj;

	public override bool Equals([_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ENotNullWhen(true)] object obj)
	{
		if (obj is ReferenceEqualsWrapper obj2)
		{
			return Equals(obj2);
		}
		return false;
	}

	public bool Equals(ReferenceEqualsWrapper obj)
	{
		return _object == obj._object;
	}

	public override int GetHashCode()
	{
		return RuntimeHelpers.GetHashCode(_object);
	}
}
