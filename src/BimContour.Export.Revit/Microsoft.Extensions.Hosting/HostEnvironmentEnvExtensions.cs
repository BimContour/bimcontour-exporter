using System;

namespace Microsoft.Extensions.Hosting;

internal static class HostEnvironmentEnvExtensions
{
	public static bool IsDevelopment(this IHostEnvironment hostEnvironment)
	{
		_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EExceptionPolyfills.ThrowIfNull(hostEnvironment, "hostEnvironment");
		return hostEnvironment.IsEnvironment(Environments.Development);
	}

	public static bool IsStaging(this IHostEnvironment hostEnvironment)
	{
		_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EExceptionPolyfills.ThrowIfNull(hostEnvironment, "hostEnvironment");
		return hostEnvironment.IsEnvironment(Environments.Staging);
	}

	public static bool IsProduction(this IHostEnvironment hostEnvironment)
	{
		_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EExceptionPolyfills.ThrowIfNull(hostEnvironment, "hostEnvironment");
		return hostEnvironment.IsEnvironment(Environments.Production);
	}

	public static bool IsEnvironment(this IHostEnvironment hostEnvironment, string environmentName)
	{
		_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EExceptionPolyfills.ThrowIfNull(hostEnvironment, "hostEnvironment");
		return string.Equals(hostEnvironment.EnvironmentName, environmentName, StringComparison.OrdinalIgnoreCase);
	}
}
