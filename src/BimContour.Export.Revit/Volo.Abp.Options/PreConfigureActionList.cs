using System;
using System.Collections.Generic;

namespace Volo.Abp.Options;

internal class PreConfigureActionList<TOptions> : List<Action<TOptions>>
{
	public void Configure(TOptions options)
	{
		using List<Action<TOptions>>.Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current(options);
		}
	}

	public TOptions Configure()
	{
		TOptions val = Activator.CreateInstance<TOptions>();
		Configure(val);
		return val;
	}
}
