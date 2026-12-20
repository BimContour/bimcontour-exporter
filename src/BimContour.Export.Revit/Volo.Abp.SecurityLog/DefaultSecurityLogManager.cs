using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.SecurityLog;

internal class DefaultSecurityLogManager : ISecurityLogManager, ITransientDependency
{
	protected AbpSecurityLogOptions SecurityLogOptions { get; }

	protected ISecurityLogStore SecurityLogStore { get; }

	public DefaultSecurityLogManager(IOptions<AbpSecurityLogOptions> securityLogOptions, ISecurityLogStore securityLogStore)
	{
		SecurityLogStore = securityLogStore;
		SecurityLogOptions = securityLogOptions.Value;
	}

	public async Task SaveAsync(Action<SecurityLogInfo>? saveAction = null)
	{
		if (SecurityLogOptions.IsEnabled)
		{
			SecurityLogInfo securityLogInfo = await CreateAsync().ConfigureAwait(continueOnCapturedContext: false);
			saveAction?.Invoke(securityLogInfo);
			await SecurityLogStore.SaveAsync(securityLogInfo).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	protected virtual Task<SecurityLogInfo> CreateAsync()
	{
		return Task.FromResult(new SecurityLogInfo
		{
			ApplicationName = SecurityLogOptions.ApplicationName
		});
	}
}
