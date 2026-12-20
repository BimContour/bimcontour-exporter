using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace BimContour.Domain.Shared.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Localization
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
				ResourceManager resourceManager = new ResourceManager("BimContour.Domain.Shared.Properties.Localization", typeof(Localization).Assembly);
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

	internal static string Auditor => ResourceManager.GetString("Auditor", resourceCulture);

	internal static string Editor => ResourceManager.GetString("Editor", resourceCulture);

	internal static string Manager => ResourceManager.GetString("Manager", resourceCulture);

	internal static string None => ResourceManager.GetString("None", resourceCulture);

	internal Localization()
	{
	}
}
