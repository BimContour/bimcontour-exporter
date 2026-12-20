using System;

namespace Microsoft.Extensions.Options;

internal class ConfigureOptions<TOptions> : IConfigureOptions<TOptions> where TOptions : class
{
	public Action<TOptions>? Action { get; }

	public ConfigureOptions(Action<TOptions>? action)
	{
		Action = action;
	}

	public virtual void Configure(TOptions options)
	{
		_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EExceptionPolyfills.ThrowIfNull(options, "options");
		Action?.Invoke(options);
	}
}
