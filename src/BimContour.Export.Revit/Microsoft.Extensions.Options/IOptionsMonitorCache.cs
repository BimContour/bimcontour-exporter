using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.Options;

internal interface IOptionsMonitorCache<[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMembers(_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] TOptions> where TOptions : class
{
	TOptions GetOrAdd(string? name, Func<TOptions> createOptions);

	bool TryAdd(string? name, TOptions options);

	bool TryRemove(string? name);

	void Clear();
}
