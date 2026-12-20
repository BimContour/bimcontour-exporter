using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.Options;

internal class OptionsWrapper<[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMembers(_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] TOptions> : IOptions<TOptions> where TOptions : class
{
	public TOptions Value { get; }

	public OptionsWrapper(TOptions options)
	{
		Value = options;
	}
}
