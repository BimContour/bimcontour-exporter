using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Volo.Abp.Validation;

internal class DynamicStringLengthAttribute : StringLengthAttribute
{
	private static readonly FieldInfo? MaximumLengthField;

	static DynamicStringLengthAttribute()
	{
		MaximumLengthField = typeof(StringLengthAttribute).GetField("<MaximumLength>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
	}

	public DynamicStringLengthAttribute(Type sourceType, string? maximumLengthPropertyName, string? minimumLengthPropertyName = null)
		: base(0)
	{
		Check.NotNull(sourceType, "sourceType");
		if (maximumLengthPropertyName != null)
		{
			PropertyInfo property = sourceType.GetProperty(maximumLengthPropertyName, BindingFlags.Static | BindingFlags.Public);
			MaximumLengthField?.SetValue(this, (int)property?.GetValue(null));
		}
		if (minimumLengthPropertyName != null)
		{
			MinimumLength = (int)sourceType.GetProperty(minimumLengthPropertyName, BindingFlags.Static | BindingFlags.Public)?.GetValue(null);
		}
	}
}
