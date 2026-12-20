using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.Security;

namespace Volo.Abp.Settings;

[DependsOn(new Type[]
{
	typeof(AbpLocalizationAbstractionsModule),
	typeof(AbpSecurityModule),
	typeof(AbpDataModule)
})]
internal class AbpSettingsModule : AbpModule
{
	public override void PreConfigureServices(ServiceConfigurationContext context)
	{
		AutoAddDefinitionProviders(context.Services);
	}

	public override void ConfigureServices(ServiceConfigurationContext context)
	{
		Configure((AbpSettingOptions options) =>
		{
			options.ValueProviders.Add<DefaultValueSettingValueProvider>();
			options.ValueProviders.Add<ConfigurationSettingValueProvider>();
			options.ValueProviders.Add<GlobalSettingValueProvider>();
			options.ValueProviders.Add<UserSettingValueProvider>();
		});
	}

	private static void AutoAddDefinitionProviders(IServiceCollection services)
	{
		List<Type> definitionProviders = new List<Type>();
		services.OnRegistered((IOnServiceRegistredContext context) =>
		{
			if (typeof(ISettingDefinitionProvider).IsAssignableFrom(context.ImplementationType))
			{
				definitionProviders.Add(context.ImplementationType);
			}
		});
		services.Configure((AbpSettingOptions options) =>
		{
			options.DefinitionProviders.AddIfNotContains(definitionProviders);
		});
	}
}
