using System;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Localization;

internal class LocalizableStringSerializer : ILocalizableStringSerializer, ITransientDependency
{
	protected AbpLocalizationOptions LocalizationOptions { get; }

	public LocalizableStringSerializer(IOptions<AbpLocalizationOptions> localizationOptions)
	{
		LocalizationOptions = localizationOptions.Value;
	}

	public virtual string? Serialize(ILocalizableString? localizableString)
	{
		if (localizableString == null)
		{
			return null;
		}
		if (localizableString is LocalizableString localizableString2)
		{
			return "L:" + localizableString2.ResourceName + "," + localizableString2.Name;
		}
		if (localizableString is FixedLocalizableString fixedLocalizableString)
		{
			return "F:" + fixedLocalizableString.Value;
		}
		throw new AbpException("Unknown ILocalizableString type: " + localizableString.GetType().FullName);
	}

	public virtual ILocalizableString Deserialize(string value)
	{
		if (value == null)
		{
			throw new AbpException("value can not be null!");
		}
		if (AbpStringExtensions.IsNullOrWhiteSpace(value) || value.Length < 3 || value[1] != ':')
		{
			return new FixedLocalizableString(value);
		}
		switch (value[0])
		{
		case 'F':
			return new FixedLocalizableString(value.Substring(2));
		case 'L':
		{
			int num = value.IndexOf(',', 2);
			if (num == -1)
			{
				throw new AbpException("Invalid LocalizableString value: " + value);
			}
			string resourceName = value.Substring(2, num - 2);
			string text = value.Substring(num + 1);
			if (AbpStringExtensions.IsNullOrWhiteSpace(text))
			{
				throw new AbpException("Invalid LocalizableString value: " + value);
			}
			return LocalizableString.Create(text, resourceName);
		}
		default:
			return new FixedLocalizableString(value);
		}
	}
}
