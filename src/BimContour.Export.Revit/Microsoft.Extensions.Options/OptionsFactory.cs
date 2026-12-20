using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.Options;

internal class OptionsFactory<[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMembers(_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] TOptions> : IOptionsFactory<TOptions> where TOptions : class
{
	private readonly IConfigureOptions<TOptions>[] _setups;

	private readonly IPostConfigureOptions<TOptions>[] _postConfigures;

	private readonly IValidateOptions<TOptions>[] _validations;

	public OptionsFactory(IEnumerable<IConfigureOptions<TOptions>> setups, IEnumerable<IPostConfigureOptions<TOptions>> postConfigures)
		: this(setups, postConfigures, (IEnumerable<IValidateOptions<TOptions>>)Array.Empty<IValidateOptions<TOptions>>())
	{
	}

	public OptionsFactory(IEnumerable<IConfigureOptions<TOptions>> setups, IEnumerable<IPostConfigureOptions<TOptions>> postConfigures, IEnumerable<IValidateOptions<TOptions>> validations)
	{
		_setups = (setups as IConfigureOptions<TOptions>[]) ?? new List<IConfigureOptions<TOptions>>(setups).ToArray();
		_postConfigures = (postConfigures as IPostConfigureOptions<TOptions>[]) ?? new List<IPostConfigureOptions<TOptions>>(postConfigures).ToArray();
		_validations = (validations as IValidateOptions<TOptions>[]) ?? new List<IValidateOptions<TOptions>>(validations).ToArray();
	}

	public TOptions Create(string name)
	{
		TOptions val = CreateInstance(name);
		IConfigureOptions<TOptions>[] setups = _setups;
		foreach (IConfigureOptions<TOptions> configureOptions in setups)
		{
			if (configureOptions is IConfigureNamedOptions<TOptions> configureNamedOptions)
			{
				configureNamedOptions.Configure(name, val);
			}
			else if (name == Options.DefaultName)
			{
				configureOptions.Configure(val);
			}
		}
		IPostConfigureOptions<TOptions>[] postConfigures = _postConfigures;
		for (int i = 0; i < postConfigures.Length; i++)
		{
			postConfigures[i].PostConfigure(name, val);
		}
		if (_validations.Length != 0)
		{
			List<string> list = new List<string>();
			IValidateOptions<TOptions>[] validations = _validations;
			for (int i = 0; i < validations.Length; i++)
			{
				ValidateOptionsResult validateOptionsResult = validations[i].Validate(name, val);
				if (validateOptionsResult != null && validateOptionsResult.Failed)
				{
					list.AddRange(validateOptionsResult.Failures);
				}
			}
			if (list.Count > 0)
			{
				throw new OptionsValidationException(name, typeof(TOptions), list);
			}
		}
		return val;
	}

	protected virtual TOptions CreateInstance(string name)
	{
		return Activator.CreateInstance<TOptions>();
	}
}
