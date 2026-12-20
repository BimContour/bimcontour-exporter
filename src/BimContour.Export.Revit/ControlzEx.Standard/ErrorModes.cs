using System;

namespace ControlzEx.Standard;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
[Flags]
internal enum ErrorModes
{
	Default = 0,
	FailCriticalErrors = 1,
	NoGpFaultErrorBox = 2,
	NoAlignmentFaultExcept = 4,
	NoOpenFileErrorBox = 0x8000
}
