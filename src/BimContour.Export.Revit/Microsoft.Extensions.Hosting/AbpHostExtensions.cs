using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp;
using Volo.Abp.Threading;

namespace Microsoft.Extensions.Hosting;

internal static class AbpHostExtensions
{
	public static async Task InitializeAsync(this IHost host)
	{
		IAbpApplicationWithExternalServiceProvider application = host.Services.GetRequiredService<IAbpApplicationWithExternalServiceProvider>();
		IHostApplicationLifetime requiredService = host.Services.GetRequiredService<IHostApplicationLifetime>();
		requiredService.ApplicationStopping.Register(() =>
		{
			AsyncHelper.RunSync(() => application.ShutdownAsync());
		});
		requiredService.ApplicationStopped.Register(() =>
		{
			application.Dispose();
		});
		await application.InitializeAsync(host.Services).ConfigureAwait(continueOnCapturedContext: false);
	}
}
