using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Security.Claims;

internal abstract class AbpDynamicClaimsPrincipalContributorBase : IAbpDynamicClaimsPrincipalContributor, ITransientDependency
{
	public abstract Task ContributeAsync(AbpClaimsPrincipalContributorContext context);

	protected virtual async Task AddDynamicClaimsAsync(AbpClaimsPrincipalContributorContext context, ClaimsIdentity identity, List<AbpDynamicClaim> dynamicClaims)
	{
		AbpClaimsPrincipalFactoryOptions value = context.GetRequiredService<IOptions<AbpClaimsPrincipalFactoryOptions>>().Value;
		foreach (KeyValuePair<string, List<string>> item in value.ClaimsMap)
		{
			await MapClaimAsync(identity, dynamicClaims, item.Key, item.Value.ToArray()).ConfigureAwait(continueOnCapturedContext: false);
		}
		foreach (IGrouping<string, AbpDynamicClaim> claimGroup in from x in dynamicClaims
			group x by x.Type)
		{
			identity.RemoveAll(claimGroup.First().Type);
			identity.AddClaims(from c in claimGroup
				where c.Value != null
				select new Claim(claimGroup.First().Type, c.Value));
		}
	}

	protected virtual Task MapClaimAsync(ClaimsIdentity identity, List<AbpDynamicClaim> dynamicClaims, string targetClaimType, params string[] sourceClaimTypes)
	{
		List<AbpDynamicClaim> list = dynamicClaims.Where((AbpDynamicClaim c) => sourceClaimTypes.Contains(c.Type)).ToList();
		if (list.IsNullOrEmpty())
		{
			return Task.CompletedTask;
		}
		dynamicClaims.RemoveAll(list);
		identity.RemoveAll(targetClaimType);
		identity.AddClaims(from c in list
			where c.Value != null
			select new Claim(targetClaimType, c.Value));
		return Task.CompletedTask;
	}
}
