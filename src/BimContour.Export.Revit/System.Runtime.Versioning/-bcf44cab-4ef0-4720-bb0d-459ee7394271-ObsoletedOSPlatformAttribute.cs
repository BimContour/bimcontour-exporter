namespace System.Runtime.Versioning;

[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003EObsoletedOSPlatformAttribute : _003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003EOSPlatformAttribute
{
	public string Message { get; }

	public string Url { get; set; }

	public _003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003EObsoletedOSPlatformAttribute(string platformName)
		: base(platformName)
	{
	}

	public _003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003EObsoletedOSPlatformAttribute(string platformName, string message)
		: base(platformName)
	{
		Message = message;
	}
}
