using System;
using System.Threading.Tasks;

namespace Volo.Abp.Settings;

internal static class SettingProviderExtensions
{
	public static async Task<bool> IsTrueAsync(this ISettingProvider settingProvider, string name)
	{
		Check.NotNull(settingProvider, "settingProvider");
		Check.NotNull<string>(name, "name");
		return string.Equals(await settingProvider.GetOrNullAsync(name).ConfigureAwait(continueOnCapturedContext: false), "true", StringComparison.OrdinalIgnoreCase);
	}

	public static async Task<T> GetAsync<T>(this ISettingProvider settingProvider, string name, T defaultValue = default(T)) where T : struct
	{
		Check.NotNull(settingProvider, "settingProvider");
		Check.NotNull<string>(name, "name");
		return (await settingProvider.GetOrNullAsync(name).ConfigureAwait(continueOnCapturedContext: false))?.To<T>() ?? defaultValue;
	}
}
