using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Settings;

internal class SettingValueProviderManager : ISettingValueProviderManager, ISingletonDependency
{
	private readonly Lazy<List<ISettingValueProvider>> _lazyProviders;

	public List<ISettingValueProvider> Providers => _lazyProviders.Value;

	protected AbpSettingOptions Options { get; }

	protected IServiceProvider ServiceProvider { get; }

	public SettingValueProviderManager(IServiceProvider serviceProvider, IOptions<AbpSettingOptions> options)
	{
		Options = options.Value;
		ServiceProvider = serviceProvider;
		_lazyProviders = new Lazy<List<ISettingValueProvider>>(GetProviders, isThreadSafe: true);
	}

	protected virtual List<ISettingValueProvider> GetProviders()
	{
		List<ISettingValueProvider> list = Options.ValueProviders.Select((Type type) => ServiceProvider.GetRequiredService(type) as ISettingValueProvider).ToList();
		IGrouping<string, ISettingValueProvider> grouping = (from p in list
			group p by p.Name).FirstOrDefault((IGrouping<string, ISettingValueProvider> x) => x.Count() > 1);
		if (grouping != null)
		{
			throw new AbpException("Duplicate setting value provider name detected: " + grouping.Key + ". Providers:" + Environment.NewLine + grouping.Select((ISettingValueProvider p) => p.GetType().FullName).JoinAsString(Environment.NewLine));
		}
		return list;
	}
}
