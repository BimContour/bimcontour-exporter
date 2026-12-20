using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Shared;

namespace Microsoft.Extensions.Localization;

internal class LocalizedString
{
	public string Name { get; }

	public string Value { get; }

	public bool ResourceNotFound { get; }

	public string? SearchedLocation { get; }

	public LocalizedString(string name, string value)
		: this(name, value, resourceNotFound: false)
	{
	}

	public LocalizedString(string name, string value, bool resourceNotFound)
		: this(name, value, resourceNotFound, null)
	{
	}

	public LocalizedString(string name, string value, bool resourceNotFound, string? searchedLocation)
	{
		_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EArgumentNullThrowHelper.ThrowIfNull(name, "name");
		_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EArgumentNullThrowHelper.ThrowIfNull(value, "value");
		Name = name;
		Value = value;
		ResourceNotFound = resourceNotFound;
		SearchedLocation = searchedLocation;
	}

	[return: _003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003ENotNullIfNotNull("localizedString")]
	public static implicit operator string?(LocalizedString localizedString)
	{
		return localizedString?.Value;
	}

	public override string ToString()
	{
		return Value;
	}
}
