using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.Options;

internal static class Options
{
	internal const _003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes DynamicallyAccessedMembers = _003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicParameterlessConstructor;

	public static readonly string DefaultName = string.Empty;

	public static IOptions<TOptions> Create<[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMembers(_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] TOptions>(TOptions options) where TOptions : class
	{
		return new OptionsWrapper<TOptions>(options);
	}
}
