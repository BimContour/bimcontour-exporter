using System;

namespace Volo.Abp.ObjectExtending;

internal class ExtensionPropertyPermissionPolicyConfiguration
{
	public string[] PermissionNames { get; set; } = Array.Empty<string>();

	public bool RequiresAll { get; set; }
}
