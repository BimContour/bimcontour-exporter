using System.Reflection;
using System.Windows.Controls;

namespace ControlzEx.Internal;

internal static class TabItemExtensions
{
	private static readonly MethodInfo SetFocusMethodInfo = typeof(TabItem).GetMethod("SetFocus", BindingFlags.Instance | BindingFlags.NonPublic);

	internal static bool SetFocus(this TabItem tabItem)
	{
		return (bool)SetFocusMethodInfo.Invoke(tabItem, null);
	}
}
