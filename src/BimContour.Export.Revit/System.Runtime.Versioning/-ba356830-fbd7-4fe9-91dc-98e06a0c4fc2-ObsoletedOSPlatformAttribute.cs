namespace System.Runtime.Versioning;

[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EObsoletedOSPlatformAttribute : _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EOSPlatformAttribute
{
	public string? Message { get; }

	public string? Url { get; set; }

	public _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EObsoletedOSPlatformAttribute(string platformName)
		: base(platformName)
	{
	}

	public _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EObsoletedOSPlatformAttribute(string platformName, string? message)
		: base(platformName)
	{
		Message = message;
	}
}
