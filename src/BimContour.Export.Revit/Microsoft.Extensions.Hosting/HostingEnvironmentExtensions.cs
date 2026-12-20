using System;

namespace Microsoft.Extensions.Hosting;

internal static class HostingEnvironmentExtensions
{
	public static bool IsDevelopment(this IHostingEnvironment hostingEnvironment)
	{
		_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EExceptionPolyfills.ThrowIfNull(hostingEnvironment, "hostingEnvironment");
		return hostingEnvironment.IsEnvironment(EnvironmentName.Development);
	}

	public static bool IsStaging(this IHostingEnvironment hostingEnvironment)
	{
		_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EExceptionPolyfills.ThrowIfNull(hostingEnvironment, "hostingEnvironment");
		return hostingEnvironment.IsEnvironment(EnvironmentName.Staging);
	}

	public static bool IsProduction(this IHostingEnvironment hostingEnvironment)
	{
		_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EExceptionPolyfills.ThrowIfNull(hostingEnvironment, "hostingEnvironment");
		return hostingEnvironment.IsEnvironment(EnvironmentName.Production);
	}

	public static bool IsEnvironment(this IHostingEnvironment hostingEnvironment, string environmentName)
	{
		_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EExceptionPolyfills.ThrowIfNull(hostingEnvironment, "hostingEnvironment");
		return string.Equals(hostingEnvironment.EnvironmentName, environmentName, StringComparison.OrdinalIgnoreCase);
	}
}
