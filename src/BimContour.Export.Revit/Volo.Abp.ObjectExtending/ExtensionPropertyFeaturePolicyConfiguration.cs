using System;

namespace Volo.Abp.ObjectExtending;

internal class ExtensionPropertyFeaturePolicyConfiguration
{
	public string[] Features { get; set; } = Array.Empty<string>();

	public bool RequiresAll { get; set; }
}
