using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace BimContour.Export.Domain.Resources.Localization;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class LocalizationStrings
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
				ResourceManager resourceManager = new ResourceManager("BimContour.Export.Domain.Resources.Localization.LocalizationStrings", typeof(LocalizationStrings).Assembly);
				resourceMan = resourceManager;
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

	internal static string ExtractingData => ResourceManager.GetString("ExtractingData", resourceCulture);

	internal static string PreparingData => ResourceManager.GetString("PreparingData", resourceCulture);

	internal static string Sending => ResourceManager.GetString("Sending", resourceCulture);

	internal LocalizationStrings()
	{
	}
}
