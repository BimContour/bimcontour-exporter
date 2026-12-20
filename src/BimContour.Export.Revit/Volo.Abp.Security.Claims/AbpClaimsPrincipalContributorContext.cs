using System;
using System.Security.Claims;
using Microsoft.Extensions.DependencyInjection;

namespace Volo.Abp.Security.Claims;

internal class AbpClaimsPrincipalContributorContext
{
	public ClaimsPrincipal ClaimsPrincipal { get; set; }

	public IServiceProvider ServiceProvider { get; }

	public AbpClaimsPrincipalContributorContext(ClaimsPrincipal claimsIdentity, IServiceProvider serviceProvider)
	{
		ClaimsPrincipal = claimsIdentity;
		ServiceProvider = serviceProvider;
	}

	public virtual T GetRequiredService<T>() where T : notnull
	{
		Check.NotNull(ServiceProvider, "ServiceProvider");
		return ServiceProvider.GetRequiredService<T>();
	}
}
