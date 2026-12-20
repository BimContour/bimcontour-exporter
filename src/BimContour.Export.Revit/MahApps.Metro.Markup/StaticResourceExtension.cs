using System.Windows;
using System.Windows.Markup;

namespace MahApps.Metro.Markup;

[MarkupExtensionReturnType(typeof(object))]
[Localizability(LocalizationCategory.NeverLocalize)]
internal class StaticResourceExtension : System.Windows.StaticResourceExtension
{
	public StaticResourceExtension()
	{
	}

	public StaticResourceExtension(object resourceKey)
		: base(resourceKey)
	{
	}
}
