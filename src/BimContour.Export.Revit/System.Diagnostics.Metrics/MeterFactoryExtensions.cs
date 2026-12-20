using System.Collections.Generic;

namespace System.Diagnostics.Metrics;

internal static class MeterFactoryExtensions
{
	public static Meter Create(this IMeterFactory meterFactory, string name, string? version = null, IEnumerable<KeyValuePair<string, object?>>? tags = null)
	{
		_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EExceptionPolyfills.ThrowIfNull(meterFactory, "meterFactory");
		return meterFactory.Create(new MeterOptions(name)
		{
			Version = version,
			Tags = tags,
			Scope = meterFactory
		});
	}
}
