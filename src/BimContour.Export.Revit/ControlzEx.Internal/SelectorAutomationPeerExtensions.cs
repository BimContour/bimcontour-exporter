using System.Reflection;
using System.Windows.Automation.Peers;
using System.Windows.Controls;

namespace ControlzEx.Internal;

internal static class SelectorAutomationPeerExtensions
{
	private static readonly MethodInfo RaiseSelectionEventsMethodInfo = typeof(SelectorAutomationPeer).GetMethod("RaiseSelectionEvents", BindingFlags.Instance | BindingFlags.NonPublic);

	internal static void RaiseSelectionEvents(this SelectorAutomationPeer selectorAutomationPeer, SelectionChangedEventArgs e)
	{
		RaiseSelectionEventsMethodInfo.Invoke(selectorAutomationPeer, new object[1] { e });
	}
}
