using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class UriStringAttribute : Attribute
{
	[_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ECanBeNull]
	public string HttpVerb { get; }

	public UriStringAttribute()
	{
	}

	public UriStringAttribute(string httpVerb)
	{
		HttpVerb = httpVerb;
	}
}
