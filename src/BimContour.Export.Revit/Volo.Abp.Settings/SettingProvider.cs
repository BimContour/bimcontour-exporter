using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Settings;

internal class SettingProvider : ISettingProvider, ITransientDependency
{
	protected ISettingDefinitionManager SettingDefinitionManager { get; }

	protected ISettingEncryptionService SettingEncryptionService { get; }

	protected ISettingValueProviderManager SettingValueProviderManager { get; }

	public SettingProvider(ISettingDefinitionManager settingDefinitionManager, ISettingEncryptionService settingEncryptionService, ISettingValueProviderManager settingValueProviderManager)
	{
		SettingDefinitionManager = settingDefinitionManager;
		SettingEncryptionService = settingEncryptionService;
		SettingValueProviderManager = settingValueProviderManager;
	}

	public virtual async Task<string?> GetOrNullAsync(string name)
	{
		SettingDefinition setting = await SettingDefinitionManager.GetOrNullAsync(name).ConfigureAwait(continueOnCapturedContext: false);
		if (setting == null)
		{
			return null;
		}
		IEnumerable<ISettingValueProvider> enumerable = Enumerable.Reverse(SettingValueProviderManager.Providers);
		if (setting.Providers.Any())
		{
			enumerable = enumerable.Where((ISettingValueProvider p) => setting.Providers.Contains(p.Name));
		}
		string text = await GetOrNullValueFromProvidersAsync(enumerable, setting).ConfigureAwait(continueOnCapturedContext: false);
		if (text != null && setting.IsEncrypted)
		{
			text = SettingEncryptionService.Decrypt(setting, text);
		}
		return text;
	}

	public virtual async Task<List<SettingValue>> GetAllAsync(string[] names)
	{
		Dictionary<string, SettingValue> result = new Dictionary<string, SettingValue>();
		List<SettingDefinition> settingDefinitions = (await SettingDefinitionManager.GetAllAsync().ConfigureAwait(continueOnCapturedContext: false)).Where((SettingDefinition x) => names.Contains(x.Name)).ToList();
		foreach (SettingDefinition item in settingDefinitions)
		{
			result.Add(item.Name, new SettingValue(item.Name, null));
		}
		foreach (ISettingValueProvider provider in Enumerable.Reverse(SettingValueProviderManager.Providers))
		{
			List<SettingValue> notNullValues = (await provider.GetAllAsync(settingDefinitions.Where((SettingDefinition x) => !x.Providers.Any() || x.Providers.Contains(provider.Name)).ToArray()).ConfigureAwait(continueOnCapturedContext: false)).Where((SettingValue x) => x.Value != null).ToList();
			foreach (SettingValue settingValue in notNullValues)
			{
				SettingDefinition settingDefinition = settingDefinitions.First((SettingDefinition x) => x.Name == settingValue.Name);
				if (settingDefinition.IsEncrypted)
				{
					settingValue.Value = SettingEncryptionService.Decrypt(settingDefinition, settingValue.Value);
				}
				if (result.ContainsKey(settingValue.Name) && result[settingValue.Name].Value == null)
				{
					result[settingValue.Name].Value = settingValue.Value;
				}
			}
			settingDefinitions.RemoveAll((SettingDefinition x) => notNullValues.Any((SettingValue v) => v.Name == x.Name));
			if (!settingDefinitions.Any())
			{
				break;
			}
		}
		return result.Values.ToList();
	}

	public virtual async Task<List<SettingValue>> GetAllAsync()
	{
		List<SettingValue> settingValues = new List<SettingValue>();
		foreach (SettingDefinition item in await SettingDefinitionManager.GetAllAsync().ConfigureAwait(continueOnCapturedContext: false))
		{
			List<SettingValue> list = settingValues;
			string name = item.Name;
			list.Add(new SettingValue(name, await GetOrNullAsync(item.Name).ConfigureAwait(continueOnCapturedContext: false)));
		}
		return settingValues;
	}

	protected virtual async Task<string?> GetOrNullValueFromProvidersAsync(IEnumerable<ISettingValueProvider> providers, SettingDefinition setting)
	{
		foreach (ISettingValueProvider provider in providers)
		{
			string text = await provider.GetOrNullAsync(setting).ConfigureAwait(continueOnCapturedContext: false);
			if (text != null)
			{
				return text;
			}
		}
		return null;
	}
}
