using System;
using System.Windows.Markup;

namespace MaterialDesignThemes.Wpf.Transitions;

[MarkupExtensionReturnType(typeof(TransitionEffectBase))]
internal class TransitionEffectExtension : MarkupExtension
{
	[ConstructorArgument("kind")]
	public TransitionEffectKind Kind { get; set; }

	[ConstructorArgument("duration")]
	public TimeSpan? Duration { get; set; }

	public TransitionEffectExtension()
	{
		Kind = TransitionEffectKind.None;
	}

	public TransitionEffectExtension(TransitionEffectKind kind)
	{
		Kind = kind;
	}

	public TransitionEffectExtension(TransitionEffectKind kind, TimeSpan duration)
	{
		Kind = kind;
		Duration = duration;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		if (!Duration.HasValue)
		{
			return new TransitionEffect(Kind);
		}
		return new TransitionEffect(Kind, Duration.Value);
	}
}
