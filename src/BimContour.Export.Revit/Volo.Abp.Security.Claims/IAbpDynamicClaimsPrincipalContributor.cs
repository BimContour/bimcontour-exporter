using System.Threading.Tasks;

namespace Volo.Abp.Security.Claims;

internal interface IAbpDynamicClaimsPrincipalContributor
{
	Task ContributeAsync(AbpClaimsPrincipalContributorContext context);
}
