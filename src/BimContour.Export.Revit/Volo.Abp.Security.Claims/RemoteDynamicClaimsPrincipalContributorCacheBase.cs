using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Volo.Abp.Security.Claims;

internal abstract class RemoteDynamicClaimsPrincipalContributorCacheBase<TContributorCache>
{
	public ILogger<TContributorCache> Logger { get; set; }

	protected IOptions<AbpClaimsPrincipalFactoryOptions> AbpClaimsPrincipalFactoryOptions { get; }

	protected RemoteDynamicClaimsPrincipalContributorCacheBase(IOptions<AbpClaimsPrincipalFactoryOptions> abpClaimsPrincipalFactoryOptions)
	{
		AbpClaimsPrincipalFactoryOptions = abpClaimsPrincipalFactoryOptions;
		Logger = NullLogger<TContributorCache>.Instance;
	}

	public async Task<AbpDynamicClaimCacheItem> GetAsync(Guid userId, Guid? tenantId = null)
	{
		Logger.LogDebug($"Get dynamic claims cache for user: {userId}");
		AbpDynamicClaimCacheItem abpDynamicClaimCacheItem = await GetCacheAsync(userId, tenantId).ConfigureAwait(continueOnCapturedContext: false);
		if (abpDynamicClaimCacheItem != null)
		{
			return abpDynamicClaimCacheItem;
		}
		Logger.LogDebug($"Refresh dynamic claims for user: {userId} from remote service.");
		try
		{
			await RefreshAsync(userId, tenantId).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception exception)
		{
			Logger.LogWarning(exception, $"Failed to refresh remote claims for user: {userId}");
			throw;
		}
		abpDynamicClaimCacheItem = await GetCacheAsync(userId, tenantId).ConfigureAwait(continueOnCapturedContext: false);
		if (abpDynamicClaimCacheItem == null)
		{
			throw new AbpException($"Failed to get dynamic claims for user: {userId} from cache after refreshing, " + "Ensure all applications use the same distributed cache and the same cache key prefix.");
		}
		return abpDynamicClaimCacheItem;
	}

	protected abstract Task<AbpDynamicClaimCacheItem?> GetCacheAsync(Guid userId, Guid? tenantId = null);

	protected abstract Task RefreshAsync(Guid userId, Guid? tenantId = null);
}
