using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Security.Claims;

internal class AbpClaimsPrincipalFactory : IAbpClaimsPrincipalFactory, ITransientDependency
{
	public static string AuthenticationType => "Abp.Application";

	protected IServiceProvider ServiceProvider { get; }

	protected AbpClaimsPrincipalFactoryOptions Options { get; }

	public AbpClaimsPrincipalFactory(IServiceProvider serviceProvider, IOptions<AbpClaimsPrincipalFactoryOptions> abpClaimOptions)
	{
		ServiceProvider = serviceProvider;
		Options = abpClaimOptions.Value;
	}

	public virtual async Task<ClaimsPrincipal> CreateAsync(ClaimsPrincipal? existsClaimsPrincipal = null)
	{
		return await InternalCreateAsync(Options, existsClaimsPrincipal).ConfigureAwait(continueOnCapturedContext: false);
	}

	public virtual async Task<ClaimsPrincipal> CreateDynamicAsync(ClaimsPrincipal? existsClaimsPrincipal = null)
	{
		return await InternalCreateAsync(Options, existsClaimsPrincipal, isDynamic: true).ConfigureAwait(continueOnCapturedContext: false);
	}

	public virtual async Task<ClaimsPrincipal> InternalCreateAsync(AbpClaimsPrincipalFactoryOptions options, ClaimsPrincipal? existsClaimsPrincipal = null, bool isDynamic = false)
	{
		ClaimsPrincipal claimsIdentity = existsClaimsPrincipal ?? new ClaimsPrincipal(new ClaimsIdentity(AuthenticationType, AbpClaimTypes.UserName, AbpClaimTypes.Role));
		AbpClaimsPrincipalContributorContext context = new AbpClaimsPrincipalContributorContext(claimsIdentity, ServiceProvider);
		if (!isDynamic)
		{
			foreach (Type contributor in options.Contributors)
			{
				await ((IAbpClaimsPrincipalContributor)ServiceProvider.GetRequiredService(contributor)).ContributeAsync(context).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		else
		{
			foreach (Type dynamicContributor in options.DynamicContributors)
			{
				await ((IAbpDynamicClaimsPrincipalContributor)ServiceProvider.GetRequiredService(dynamicContributor)).ContributeAsync(context).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		return context.ClaimsPrincipal;
	}
}
