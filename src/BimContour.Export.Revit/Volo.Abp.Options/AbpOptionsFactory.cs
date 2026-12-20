using System;
using System.Collections.Generic;
using Microsoft.Extensions.Options;

namespace Volo.Abp.Options;

internal class AbpOptionsFactory<TOptions> : IOptionsFactory<TOptions> where TOptions : class, new()
{
	private readonly IConfigureOptions<TOptions>[] _setups;

	private readonly IPostConfigureOptions<TOptions>[] _postConfigures;

	private readonly IValidateOptions<TOptions>[] _validations;

	public AbpOptionsFactory(IEnumerable<IConfigureOptions<TOptions>> setups, IEnumerable<IPostConfigureOptions<TOptions>> postConfigures)
		: this(setups, postConfigures, (IEnumerable<IValidateOptions<TOptions>>)Array.Empty<IValidateOptions<TOptions>>())
	{
	}

	public AbpOptionsFactory(IEnumerable<IConfigureOptions<TOptions>> setups, IEnumerable<IPostConfigureOptions<TOptions>> postConfigures, IEnumerable<IValidateOptions<TOptions>> validations)
	{
		_setups = (setups as IConfigureOptions<TOptions>[]) ?? new List<IConfigureOptions<TOptions>>(setups).ToArray();
		_postConfigures = (postConfigures as IPostConfigureOptions<TOptions>[]) ?? new List<IPostConfigureOptions<TOptions>>(postConfigures).ToArray();
		_validations = (validations as IValidateOptions<TOptions>[]) ?? new List<IValidateOptions<TOptions>>(validations).ToArray();
	}

	public virtual TOptions Create(string name)
	{
		TOptions val = CreateInstance(name);
		ConfigureOptions(name, val);
		PostConfigureOptions(name, val);
		ValidateOptions(name, val);
		return val;
	}

	protected virtual void ConfigureOptions(string name, TOptions options)
	{
		IConfigureOptions<TOptions>[] setups = _setups;
		foreach (IConfigureOptions<TOptions> configureOptions in setups)
		{
			if (configureOptions is IConfigureNamedOptions<TOptions> configureNamedOptions)
			{
				configureNamedOptions.Configure(name, options);
			}
			else if (name == Microsoft.Extensions.Options.Options.DefaultName)
			{
				configureOptions.Configure(options);
			}
		}
	}

	protected virtual void PostConfigureOptions(string name, TOptions options)
	{
		IPostConfigureOptions<TOptions>[] postConfigures = _postConfigures;
		for (int i = 0; i < postConfigures.Length; i++)
		{
			postConfigures[i].PostConfigure(name, options);
		}
	}

	protected virtual void ValidateOptions(string name, TOptions options)
	{
		if (_validations.Length == 0)
		{
			return;
		}
		List<string> list = new List<string>();
		IValidateOptions<TOptions>[] validations = _validations;
		for (int i = 0; i < validations.Length; i++)
		{
			ValidateOptionsResult validateOptionsResult = validations[i].Validate(name, options);
			if (validateOptionsResult.Failed)
			{
				list.AddRange(validateOptionsResult.Failures);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		throw new OptionsValidationException(name, typeof(TOptions), list);
	}

	protected virtual TOptions CreateInstance(string name)
	{
		return new TOptions();
	}
}
