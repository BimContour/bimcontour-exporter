namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Constructor | AttributeTargets.Method, Inherited = false)]
internal sealed class _003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresUnreferencedCodeAttribute : Attribute
{
	public bool ExcludeStatics { get; set; }

	public string Message { get; }

	public string Url { get; set; }

	public _003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ERequiresUnreferencedCodeAttribute(string message)
	{
		Message = message;
	}
}
