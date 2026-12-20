using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.FileSystemGlobbing.Util;

namespace Microsoft.Extensions.FileSystemGlobbing.Internal.PathSegments;

internal class LiteralPathSegment : IPathSegment
{
	private readonly StringComparison _comparisonType;

	public bool CanProduceStem => false;

	public string Value { get; }

	public LiteralPathSegment(string value, StringComparison comparisonType)
	{
		_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EExceptionPolyfills.ThrowIfNull(value, "value");
		Value = value;
		_comparisonType = comparisonType;
	}

	public bool Match(string value)
	{
		return string.Equals(Value, value, _comparisonType);
	}

	public override bool Equals([_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003ENotNullWhen(true)] object? obj)
	{
		if (obj is LiteralPathSegment literalPathSegment && _comparisonType == literalPathSegment._comparisonType)
		{
			return string.Equals(literalPathSegment.Value, Value, _comparisonType);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return StringComparisonHelper.GetStringComparer(_comparisonType).GetHashCode(Value);
	}
}
