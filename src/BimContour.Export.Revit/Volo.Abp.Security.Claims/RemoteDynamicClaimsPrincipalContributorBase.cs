using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Volo.Abp.Security.Claims;

internal abstract class RemoteDynamicClaimsPrincipalContributorBase<TContributor, TContributorCache> : AbpDynamicClaimsPrincipalContributorBase where TContributor : class where TContributorCache : RemoteDynamicClaimsPrincipalContributorCacheBase<TContributorCache>
{
	public override async Task ContributeAsync(AbpClaimsPrincipalContributorContext context)
	{
		ClaimsIdentity identity = context.ClaimsPrincipal.Identities.FirstOrDefault();
		if (identity == null)
		{
			return;
		}
		Guid? userId = identity.FindUserId();
		if (userId.HasValue)
		{
			TContributorCache val = context.GetRequiredService<TContributorCache>().As<TContributorCache>();
			AbpDynamicClaimCacheItem abpDynamicClaimCacheItem;
			try
			{
				abpDynamicClaimCacheItem = await val.GetAsync(userId.Value, identity.FindTenantId()).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception exception)
			{
				context.ClaimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity());
				context.GetRequiredService<ILogger<TContributor>>().LogWarning(exception, $"Failed to refresh remote dynamic claims cache for user: {userId.Value}");
				return;
			}
			if (!abpDynamicClaimCacheItem.Claims.IsNullOrEmpty())
			{
				await AddDynamicClaimsAsync(context, identity, abpDynamicClaimCacheItem.Claims).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}
}
