using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Volo.Abp.Validation;

internal class DynamicMaxLengthAttribute : MaxLengthAttribute
{
	private static readonly FieldInfo? MaximumLengthField;

	static DynamicMaxLengthAttribute()
	{
		MaximumLengthField = typeof(MaxLengthAttribute).GetField("<Length>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
	}

	public DynamicMaxLengthAttribute(Type sourceType, string? maximumLengthPropertyName)
	{
		Check.NotNull(sourceType, "sourceType");
		if (maximumLengthPropertyName != null)
		{
			PropertyInfo property = sourceType.GetProperty(maximumLengthPropertyName, BindingFlags.Static | BindingFlags.Public);
			MaximumLengthField?.SetValue(this, (int)property?.GetValue(null));
		}
	}
}
