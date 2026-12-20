using System;

namespace Microsoft.Extensions.Hosting;

[Obsolete("EnvironmentName has been deprecated. Use Microsoft.Extensions.Hosting.Environments instead.")]
internal static class EnvironmentName
{
	public static readonly string Development = "Development";

	public static readonly string Staging = "Staging";

	public static readonly string Production = "Production";
}
