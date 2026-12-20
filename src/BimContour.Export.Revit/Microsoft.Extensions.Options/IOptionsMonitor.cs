using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.Options;

internal interface IOptionsMonitor<[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMembers(_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] out TOptions>
{
	TOptions CurrentValue { get; }

	TOptions Get(string? name);

	IDisposable? OnChange(Action<TOptions, string?> listener);
}
