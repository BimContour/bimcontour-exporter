using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Extensions.Hosting;

internal static class HostingAbstractionsHostBuilderExtensions
{
	public static IHost Start(this IHostBuilder hostBuilder)
	{
		return hostBuilder.StartAsync().GetAwaiter().GetResult();
	}

	public static async Task<IHost> StartAsync(this IHostBuilder hostBuilder, CancellationToken cancellationToken = default(CancellationToken))
	{
		IHost host = hostBuilder.Build();
		await host.StartAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return host;
	}
}
