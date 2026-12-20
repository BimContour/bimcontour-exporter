using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Users;

namespace Volo.Abp.Settings;

internal class UserSettingValueProvider : SettingValueProvider
{
	public const string ProviderName = "U";

	public override string Name => "U";

	protected ICurrentUser CurrentUser { get; }

	public UserSettingValueProvider(ISettingStore settingStore, ICurrentUser currentUser)
		: base(settingStore)
	{
		CurrentUser = currentUser;
	}

	public override async Task<string?> GetOrNullAsync(SettingDefinition setting)
	{
		if (!CurrentUser.Id.HasValue)
		{
			return null;
		}
		return await SettingStore.GetOrNullAsync(setting.Name, Name, CurrentUser.Id.ToString()).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override async Task<List<SettingValue>> GetAllAsync(SettingDefinition[] settings)
	{
		if (!CurrentUser.Id.HasValue)
		{
			return settings.Select((SettingDefinition x) => new SettingValue(x.Name, null)).ToList();
		}
		return await SettingStore.GetAllAsync(settings.Select((SettingDefinition x) => x.Name).ToArray(), Name, CurrentUser.Id.ToString()).ConfigureAwait(continueOnCapturedContext: false);
	}
}
