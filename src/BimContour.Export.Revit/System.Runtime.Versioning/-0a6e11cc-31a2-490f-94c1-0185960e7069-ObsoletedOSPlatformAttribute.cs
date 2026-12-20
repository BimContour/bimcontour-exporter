namespace System.Runtime.Versioning;

[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
internal sealed class _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EObsoletedOSPlatformAttribute : _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EOSPlatformAttribute
{
	public string Message { get; }

	public string Url { get; set; }

	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EObsoletedOSPlatformAttribute(string platformName)
		: base(platformName)
	{
	}

	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EObsoletedOSPlatformAttribute(string platformName, string message)
		: base(platformName)
	{
		Message = message;
	}
}
