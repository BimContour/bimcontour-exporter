using System;
using System.Collections.Generic;
using Microsoft.Extensions.Localization;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Localization;

internal class AbpEnumLocalizer : IAbpEnumLocalizer, ITransientDependency
{
	protected readonly IStringLocalizerFactory StringLocalizerFactory;

	public AbpEnumLocalizer(IStringLocalizerFactory stringLocalizerFactory)
	{
		StringLocalizerFactory = stringLocalizerFactory;
	}

	public virtual string GetString(Type enumType, object enumValue)
	{
		return GetStringInternal(enumType, enumValue, StringLocalizerFactory.CreateDefaultOrNull());
	}

	public virtual string GetString(Type enumType, object enumValue, params IStringLocalizer?[] specifyLocalizers)
	{
		return GetStringInternal(enumType, enumValue, specifyLocalizers);
	}

	protected virtual string GetStringInternal(Type enumType, object enumValue, params IStringLocalizer?[] specifyLocalizers)
	{
		string enumName = enumType.GetEnumName(enumValue);
		return GetStringOrNull(specifyLocalizers, new string[5]
		{
			$"Enum:{enumType.Name}.{enumValue}",
			"Enum:" + enumType.Name + "." + enumName,
			$"{enumType.Name}.{enumValue}",
			enumType.Name + "." + enumName,
			enumName
		}) ?? enumName;
	}

	protected virtual string? GetStringOrNull(IStringLocalizer?[] localizers, IEnumerable<string> keys)
	{
		foreach (string key in keys)
		{
			foreach (IStringLocalizer stringLocalizer in localizers)
			{
				if (stringLocalizer != null)
				{
					LocalizedString localizedString = stringLocalizer[key];
					if (!localizedString.ResourceNotFound)
					{
						return localizedString.Value;
					}
				}
			}
		}
		return null;
	}
}
