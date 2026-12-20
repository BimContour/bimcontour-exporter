using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.Options;

internal static class OptionsMonitorExtensions
{
	public static IDisposable? OnChange<[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMembers(_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] TOptions>(this IOptionsMonitor<TOptions> monitor, Action<TOptions> listener)
	{
		return monitor.OnChange((TOptions o, string _) =>
		{
			listener(o);
		});
	}
}
