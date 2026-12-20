using System;

namespace Microsoft.Extensions.Diagnostics.Metrics;

internal class InstrumentRule
{
	public string? MeterName { get; }

	public string? InstrumentName { get; }

	public string? ListenerName { get; }

	public MeterScope Scopes { get; }

	public bool Enable { get; }

	public InstrumentRule(string? meterName, string? instrumentName, string? listenerName, MeterScope scopes, bool enable)
	{
		MeterName = meterName;
		InstrumentName = instrumentName;
		ListenerName = listenerName;
		if (scopes == MeterScope.None)
		{
			throw new ArgumentOutOfRangeException("scopes", scopes, "The MeterScope must be Global, Local, or both.");
		}
		Scopes = scopes;
		Enable = enable;
	}
}
