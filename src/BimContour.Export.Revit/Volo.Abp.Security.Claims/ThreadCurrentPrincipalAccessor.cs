using System.Security.Claims;
using System.Security.Principal;
using System.Threading;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Security.Claims;

internal class ThreadCurrentPrincipalAccessor : CurrentPrincipalAccessorBase, ISingletonDependency
{
	protected override ClaimsPrincipal GetClaimsPrincipal()
	{
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		if (currentPrincipal == null)
		{
			return new ClaimsPrincipal(new ClaimsIdentity());
		}
		return (currentPrincipal as ClaimsPrincipal) ?? new ClaimsPrincipal(currentPrincipal);
	}
}
