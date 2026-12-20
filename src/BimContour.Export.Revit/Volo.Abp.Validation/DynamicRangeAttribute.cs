using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Volo.Abp.Validation;

internal class DynamicRangeAttribute : RangeAttribute
{
	private static readonly FieldInfo? MaximumField;

	private static readonly FieldInfo? MinimumField;

	static DynamicRangeAttribute()
	{
		MaximumField = typeof(RangeAttribute).GetField("<Maximum>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
		MinimumField = typeof(RangeAttribute).GetField("<Minimum>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
	}

	public DynamicRangeAttribute(Type sourceType, Type operandType, string? minimumPropertyName, string? maximumPropertyName)
		: base(operandType, string.Empty, string.Empty)
	{
		Check.NotNull(sourceType, "sourceType");
		if (minimumPropertyName != null)
		{
			PropertyInfo property = sourceType.GetProperty(minimumPropertyName, BindingFlags.Static | BindingFlags.Public);
			MinimumField?.SetValue(this, property?.GetValue(null));
		}
		if (maximumPropertyName != null)
		{
			PropertyInfo property2 = sourceType.GetProperty(maximumPropertyName, BindingFlags.Static | BindingFlags.Public);
			MaximumField?.SetValue(this, property2?.GetValue(null));
		}
	}
}
