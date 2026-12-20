namespace System.Runtime.Versioning;

[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
internal sealed class _003C21bf1609_002D54f0_002D456f_002D954f_002D4e2ea82b8019_003EUnsupportedOSPlatformAttribute : _003C21bf1609_002D54f0_002D456f_002D954f_002D4e2ea82b8019_003EOSPlatformAttribute
{
	public string Message { get; }

	public _003C21bf1609_002D54f0_002D456f_002D954f_002D4e2ea82b8019_003EUnsupportedOSPlatformAttribute(string platformName)
		: base(platformName)
	{
	}

	public _003C21bf1609_002D54f0_002D456f_002D954f_002D4e2ea82b8019_003EUnsupportedOSPlatformAttribute(string platformName, string message)
		: base(platformName)
	{
		Message = message;
	}
}
