using System.Threading.Tasks;

namespace Volo.Abp.Security.Claims;

internal interface IAbpClaimsPrincipalContributor
{
	Task ContributeAsync(AbpClaimsPrincipalContributorContext context);
}
