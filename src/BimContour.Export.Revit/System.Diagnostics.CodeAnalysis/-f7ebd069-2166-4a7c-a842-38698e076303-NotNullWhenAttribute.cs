namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
[ExcludeFromCodeCoverage]
internal sealed class _003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
