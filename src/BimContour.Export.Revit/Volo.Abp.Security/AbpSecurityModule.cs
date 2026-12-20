using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Modularity;
using Volo.Abp.Security.Claims;
using Volo.Abp.Security.Encryption;
using Volo.Abp.SecurityLog;

namespace Volo.Abp.Security;

internal class AbpSecurityModule : AbpModule
{
	public override void PostConfigureServices(ServiceConfigurationContext context)
	{
		AutoAddClaimsPrincipalContributors(context.Services);
	}

	public override void ConfigureServices(ServiceConfigurationContext context)
	{
		string applicationName = context.Services.GetApplicationName();
		if (!applicationName.IsNullOrEmpty())
		{
			Configure((AbpSecurityLogOptions options) =>
			{
				options.ApplicationName = applicationName;
			});
		}
		IConfiguration configuration = context.Services.GetConfiguration();
		context.Services.Configure((AbpStringEncryptionOptions options) =>
		{
			string text = configuration["StringEncryption:KeySize"];
			if (!AbpStringExtensions.IsNullOrWhiteSpace(text) && int.TryParse(text, out var result))
			{
				options.Keysize = result;
			}
			string text2 = configuration["StringEncryption:DefaultPassPhrase"];
			if (!AbpStringExtensions.IsNullOrWhiteSpace(text2))
			{
				options.DefaultPassPhrase = text2;
			}
			string text3 = configuration["StringEncryption:InitVectorBytes"];
			if (!AbpStringExtensions.IsNullOrWhiteSpace(text3))
			{
				options.InitVectorBytes = Encoding.ASCII.GetBytes(text3);
			}
			string text4 = configuration["StringEncryption:DefaultSalt"];
			if (!AbpStringExtensions.IsNullOrWhiteSpace(text4))
			{
				options.DefaultSalt = Encoding.ASCII.GetBytes(text4);
			}
		});
	}

	private static void AutoAddClaimsPrincipalContributors(IServiceCollection services)
	{
		List<Type> contributorTypes = new List<Type>();
		List<Type> dynamicContributorTypes = new List<Type>();
		services.OnRegistered((IOnServiceRegistredContext context) =>
		{
			if (typeof(IAbpClaimsPrincipalContributor).IsAssignableFrom(context.ImplementationType))
			{
				contributorTypes.Add(context.ImplementationType);
			}
			if (typeof(IAbpDynamicClaimsPrincipalContributor).IsAssignableFrom(context.ImplementationType))
			{
				dynamicContributorTypes.Add(context.ImplementationType);
			}
		});
		services.Configure((AbpClaimsPrincipalFactoryOptions options) =>
		{
			options.Contributors.AddIfNotContains(contributorTypes);
			options.DynamicContributors.AddIfNotContains(dynamicContributorTypes);
		});
	}
}
