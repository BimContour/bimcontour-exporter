namespace System.Runtime.Versioning;

[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
internal sealed class _003C5b044b0a_002D1fe1_002D44b3_002Db1a8_002D83bb71b5f2c7_003EObsoletedOSPlatformAttribute : _003C5b044b0a_002D1fe1_002D44b3_002Db1a8_002D83bb71b5f2c7_003EOSPlatformAttribute
{
	public string? Message { get; }

	public string? Url { get; set; }

	public _003C5b044b0a_002D1fe1_002D44b3_002Db1a8_002D83bb71b5f2c7_003EObsoletedOSPlatformAttribute(string platformName)
		: base(platformName)
	{
	}

	public _003C5b044b0a_002D1fe1_002D44b3_002Db1a8_002D83bb71b5f2c7_003EObsoletedOSPlatformAttribute(string platformName, string? message)
		: base(platformName)
	{
		Message = message;
	}
}
