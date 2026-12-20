using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EUnconditionalSuppressMessage("ReflectionAnalysis", "IL2091:UnrecognizedReflectionPattern", Justification = "Workaround for https://github.com/mono/linker/issues/1416. Outer method has been annotated with DynamicallyAccessedMembers.")]
internal static class OptionsBuilderExtensions
{
	public static OptionsBuilder<TOptions> ValidateOnStart<[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMembers(_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] TOptions>(this OptionsBuilder<TOptions> optionsBuilder) where TOptions : class
	{
		_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EExceptionPolyfills.ThrowIfNull(optionsBuilder, "optionsBuilder");
		optionsBuilder.Services.TryAddTransient<IStartupValidator, StartupValidator>();
		optionsBuilder.Services.AddOptions<StartupValidatorOptions>().Configure((StartupValidatorOptions vo, IOptionsMonitor<TOptions> options) =>
		{
			vo._validators[(typeof(TOptions), optionsBuilder.Name)] = () =>
			{
				options.Get(optionsBuilder.Name);
			};
		});
		return optionsBuilder;
	}
}
