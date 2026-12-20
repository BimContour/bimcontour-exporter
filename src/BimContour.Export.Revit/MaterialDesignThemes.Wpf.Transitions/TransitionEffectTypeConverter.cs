using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Markup;

namespace MaterialDesignThemes.Wpf.Transitions;

internal class TransitionEffectTypeConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
	{
		if (!(sourceType == typeof(string)))
		{
			return typeof(TransitionEffectKind).IsAssignableFrom(sourceType);
		}
		return true;
	}

	public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
	{
		TransitionEffectBase transitionEffectBase = ((!(value is string value2) || !Enum.TryParse<TransitionEffectKind>(value2, out var result)) ? (value as TransitionEffectBase) : new TransitionEffect(result));
		if (transitionEffectBase == null)
		{
			throw new XamlParseException("Could not parse to type " + typeof(TransitionEffectKind).FullName + " or " + typeof(TransitionEffectBase).FullName + ".");
		}
		return transitionEffectBase;
	}
}
