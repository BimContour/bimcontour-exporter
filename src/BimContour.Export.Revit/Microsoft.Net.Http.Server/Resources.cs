using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Net.Http.Server;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (resourceMan == null)
			{
				resourceMan = new ResourceManager("Microsoft.Net.Http.Server.Resources", typeof(Resources).GetTypeInfo().Assembly);
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static string Exception_ArrayTooSmall => ResourceManager.GetString("Exception_ArrayTooSmall", resourceCulture);

	internal static string Exception_EndCalledMultipleTimes => ResourceManager.GetString("Exception_EndCalledMultipleTimes", resourceCulture);

	internal static string Exception_InvalidStatusCode => ResourceManager.GetString("Exception_InvalidStatusCode", resourceCulture);

	internal static string Exception_NoSeek => ResourceManager.GetString("Exception_NoSeek", resourceCulture);

	internal static string Exception_PrefixAlreadyRegistered => ResourceManager.GetString("Exception_PrefixAlreadyRegistered", resourceCulture);

	internal static string Exception_ReadOnlyStream => ResourceManager.GetString("Exception_ReadOnlyStream", resourceCulture);

	internal static string Exception_TooMuchWritten => ResourceManager.GetString("Exception_TooMuchWritten", resourceCulture);

	internal static string Exception_UnsupportedScheme => ResourceManager.GetString("Exception_UnsupportedScheme", resourceCulture);

	internal static string Exception_WriteOnlyStream => ResourceManager.GetString("Exception_WriteOnlyStream", resourceCulture);

	internal static string Exception_WrongIAsyncResult => ResourceManager.GetString("Exception_WrongIAsyncResult", resourceCulture);

	internal static string Warning_ExceptionInOnResponseCompletedAction => ResourceManager.GetString("Warning_ExceptionInOnResponseCompletedAction");

	internal Resources()
	{
	}
}
