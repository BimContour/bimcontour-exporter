using System;

namespace Volo.Abp.Settings;

[Serializable]
internal class SettingValue : NameValue<string?>
{
	public SettingValue()
	{
	}

	public SettingValue(string name, string? value)
	{
		Name = name;
		Value = value;
	}
}
