namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Constructor | AttributeTargets.Method, Inherited = false)]
[ExcludeFromCodeCoverage]
[Conditional("MULTI_TARGETING_SUPPORT_ATTRIBUTES")]
internal sealed class _003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ERequiresUnreferencedCodeAttribute : Attribute
{
	public string Message { get; }

	public string? Url { get; set; }

	public _003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ERequiresUnreferencedCodeAttribute(string message)
	{
		Message = message;
	}
}
