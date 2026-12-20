using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Class)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class AspAttributeRoutingAttribute : Attribute
{
	public string HttpVerb { get; set; }
}
