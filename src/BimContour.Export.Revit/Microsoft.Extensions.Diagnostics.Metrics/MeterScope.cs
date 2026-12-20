using System;

namespace Microsoft.Extensions.Diagnostics.Metrics;

[Flags]
internal enum MeterScope
{
	None = 0,
	Global = 1,
	Local = 2
}
