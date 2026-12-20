using System;
using System.ComponentModel;

namespace CommunityToolkit.Mvvm.ComponentModel.__Internals;

[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("This type is not intended to be used directly by user code")]
internal static class __ObservableValidatorHelper
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("This method is not intended to be called directly by user code")]
	public static void ValidateProperty(ObservableValidator instance, object? value, string propertyName)
	{
		instance.ValidateProperty(value, propertyName);
	}
}
