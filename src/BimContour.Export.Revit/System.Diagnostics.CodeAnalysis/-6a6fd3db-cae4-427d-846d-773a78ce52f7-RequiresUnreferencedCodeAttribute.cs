namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Constructor | AttributeTargets.Method, Inherited = false)]
internal sealed class _003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003ERequiresUnreferencedCodeAttribute : Attribute
{
	public bool ExcludeStatics { get; set; }

	public string Message { get; }

	public string Url { get; set; }

	public _003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003ERequiresUnreferencedCodeAttribute(string message)
	{
		Message = message;
	}
}
