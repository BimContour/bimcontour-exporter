using System;
using System.Windows.Markup;

namespace MaterialDesignThemes.Wpf;

[MarkupExtensionReturnType(typeof(PackIcon))]
internal class PackIconExtension : MarkupExtension
{
	[ConstructorArgument("kind")]
	public PackIconKind Kind { get; set; }

	[ConstructorArgument("size")]
	public double? Size { get; set; }

	public PackIconExtension()
	{
	}

	public PackIconExtension(PackIconKind kind)
	{
		Kind = kind;
	}

	public PackIconExtension(PackIconKind kind, double size)
	{
		Kind = kind;
		Size = size;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		PackIcon packIcon = new PackIcon
		{
			Kind = Kind
		};
		if (Size.HasValue)
		{
			packIcon.Height = Size.Value;
			packIcon.Width = Size.Value;
		}
		return packIcon;
	}
}
