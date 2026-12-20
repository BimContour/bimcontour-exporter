using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class AspMinimalApiImplicitEndpointDeclarationAttribute : Attribute
{
	public string HttpVerb { get; set; }

	public string RouteTemplate { get; set; }

	public Type BodyType { get; set; }

	public string QueryParameters { get; set; }
}
