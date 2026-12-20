namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Constructor | AttributeTargets.Method, Inherited = false)]
internal sealed class _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003ERequiresUnreferencedCodeAttribute : Attribute
{
	public bool ExcludeStatics { get; set; }

	public string Message { get; }

	public string Url { get; set; }

	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003ERequiresUnreferencedCodeAttribute(string message)
	{
		Message = message;
	}
}
