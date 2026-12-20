using System.Reflection;
using System.Windows.Controls;

namespace ControlzEx.Internal;

internal static class FrameworkAppContextSwitches
{
	private static readonly PropertyInfo SelectionPropertiesCanLagBehindSelectionChangedEventPropertyInfo = typeof(TabControl).Assembly.GetType("MS.Internal.FrameworkAppContextSwitches")?.GetProperty("SelectionPropertiesCanLagBehindSelectionChangedEvent", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

	private const bool SelectionPropertiesCanLagBehindSelectionChangedEventDefaultValue = true;

	internal static bool SelectionPropertiesCanLagBehindSelectionChangedEvent => ((bool?)SelectionPropertiesCanLagBehindSelectionChangedEventPropertyInfo?.GetValue(null)) ?? true;
}
