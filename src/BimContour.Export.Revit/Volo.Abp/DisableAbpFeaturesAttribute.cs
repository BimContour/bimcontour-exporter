using System;

namespace Volo.Abp;

[AttributeUsage(AttributeTargets.Class)]
internal class DisableAbpFeaturesAttribute : Attribute
{
	public bool DisableInterceptors { get; set; } = true;

	public bool DisableMiddleware { get; set; } = true;

	public bool DisableMvcFilters { get; set; } = true;
}
