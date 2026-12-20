using System;
using System.Collections.Generic;

namespace Microsoft.Extensions.Options;

internal class OptionsValidationException : Exception
{
	public string OptionsName { get; }

	public Type OptionsType { get; }

	public IEnumerable<string> Failures { get; }

	public override string Message => string.Join("; ", Failures);

	public OptionsValidationException(string optionsName, Type optionsType, IEnumerable<string>? failureMessages)
	{
		_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EExceptionPolyfills.ThrowIfNull(optionsName, "optionsName");
		_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EExceptionPolyfills.ThrowIfNull(optionsType, "optionsType");
		Failures = failureMessages ?? new List<string>();
		OptionsType = optionsType;
		OptionsName = optionsName;
	}
}
