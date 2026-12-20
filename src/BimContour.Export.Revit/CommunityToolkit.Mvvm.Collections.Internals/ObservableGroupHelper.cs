using System.ComponentModel;

namespace CommunityToolkit.Mvvm.Collections.Internals;

internal static class ObservableGroupHelper
{
	public static readonly PropertyChangedEventArgs KeyChangedEventArgs = new PropertyChangedEventArgs("Key");
}
