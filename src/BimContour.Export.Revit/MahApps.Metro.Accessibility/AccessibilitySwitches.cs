using System;
using System.Runtime.CompilerServices;

namespace MahApps.Metro.Accessibility;

internal static class AccessibilitySwitches
{
	internal const string UseLegacyAccessibilityFeatures3SwitchName = "Switch.UseLegacyAccessibilityFeatures.3";

	public static bool UseNetFx472CompatibleAccessibilityFeatures
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			if (AppContext.TryGetSwitch("Switch.UseLegacyAccessibilityFeatures.3", out var isEnabled))
			{
				return isEnabled;
			}
			return false;
		}
	}
}
