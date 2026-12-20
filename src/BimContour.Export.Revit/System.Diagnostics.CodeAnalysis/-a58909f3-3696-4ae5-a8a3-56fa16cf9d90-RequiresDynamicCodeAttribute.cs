namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Constructor | AttributeTargets.Method, Inherited = false)]
internal sealed class _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003ERequiresDynamicCodeAttribute : Attribute
{
	public bool ExcludeStatics { get; set; }

	public string Message { get; }

	public string? Url { get; set; }

	public _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003ERequiresDynamicCodeAttribute(string message)
	{
		Message = message;
	}
}
