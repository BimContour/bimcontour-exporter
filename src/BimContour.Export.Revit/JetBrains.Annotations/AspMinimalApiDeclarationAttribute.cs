using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Method)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class AspMinimalApiDeclarationAttribute : Attribute
{
	public string HttpVerb { get; set; }
}
