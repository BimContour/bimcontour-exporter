using System.Collections.Generic;

namespace Volo.Abp.Settings;

internal interface ISettingValueProviderManager
{
	List<ISettingValueProvider> Providers { get; }
}
