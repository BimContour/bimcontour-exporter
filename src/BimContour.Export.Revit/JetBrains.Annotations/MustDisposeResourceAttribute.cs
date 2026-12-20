using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Parameter)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class MustDisposeResourceAttribute : Attribute
{
	public bool Value { get; }

	public MustDisposeResourceAttribute()
	{
		Value = true;
	}

	public MustDisposeResourceAttribute(bool value)
	{
		Value = value;
	}
}
