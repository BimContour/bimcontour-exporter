using System.Collections.Generic;
using Microsoft.AspNetCore.Shared;

namespace Microsoft.Extensions.Localization;

internal class StringLocalizer<TResourceSource> : IStringLocalizer<TResourceSource>, IStringLocalizer
{
	private readonly IStringLocalizer _localizer;

	public virtual LocalizedString this[string name]
	{
		get
		{
			_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EArgumentNullThrowHelper.ThrowIfNull(name, "name");
			return _localizer[name];
		}
	}

	public virtual LocalizedString this[string name, params object[] arguments]
	{
		get
		{
			_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EArgumentNullThrowHelper.ThrowIfNull(name, "name");
			return _localizer[name, arguments];
		}
	}

	public StringLocalizer(IStringLocalizerFactory factory)
	{
		_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EArgumentNullThrowHelper.ThrowIfNull(factory, "factory");
		_localizer = factory.Create(typeof(TResourceSource));
	}

	public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
	{
		return _localizer.GetAllStrings(includeParentCultures);
	}
}
