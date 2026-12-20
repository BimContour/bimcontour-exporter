using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Volo.Abp.Data;
using Volo.Abp.DynamicProxy;
using Volo.Abp.Validation;

namespace Volo.Abp.ObjectExtending;

internal static class ExtensibleObjectValidator
{
	public static void CheckValue(IHasExtraProperties extensibleObject, string propertyName, object? value)
	{
		List<ValidationResult> validationErrors = GetValidationErrors(extensibleObject, propertyName, value);
		if (validationErrors.Any())
		{
			throw new AbpValidationException(validationErrors);
		}
	}

	public static bool IsValid(IHasExtraProperties extensibleObject, ValidationContext? objectValidationContext = null)
	{
		return GetValidationErrors(extensibleObject, objectValidationContext).Any();
	}

	public static bool IsValid(IHasExtraProperties extensibleObject, string propertyName, object? value, ValidationContext? objectValidationContext = null)
	{
		return GetValidationErrors(extensibleObject, propertyName, value, objectValidationContext).Any();
	}

	public static List<ValidationResult> GetValidationErrors(IHasExtraProperties extensibleObject, ValidationContext? objectValidationContext = null)
	{
		List<ValidationResult> list = new List<ValidationResult>();
		AddValidationErrors(extensibleObject, list, objectValidationContext);
		return list;
	}

	public static List<ValidationResult> GetValidationErrors(IHasExtraProperties extensibleObject, string propertyName, object? value, ValidationContext? objectValidationContext = null)
	{
		List<ValidationResult> list = new List<ValidationResult>();
		AddValidationErrors(extensibleObject, list, propertyName, value, objectValidationContext);
		return list;
	}

	public static void AddValidationErrors(IHasExtraProperties extensibleObject, List<ValidationResult> validationErrors, ValidationContext? objectValidationContext = null)
	{
		Check.NotNull(extensibleObject, "extensibleObject");
		Check.NotNull(validationErrors, "validationErrors");
		if (objectValidationContext == null)
		{
			objectValidationContext = new ValidationContext(extensibleObject, null, new Dictionary<object, object>());
		}
		Type type = ProxyHelper.UnProxy(extensibleObject).GetType();
		ObjectExtensionInfo orNull = ObjectExtensionManager.Instance.GetOrNull(type);
		if (orNull != null)
		{
			AddPropertyValidationErrors(extensibleObject, validationErrors, objectValidationContext, orNull);
			ExecuteCustomObjectValidationActions(extensibleObject, validationErrors, objectValidationContext, orNull);
		}
	}

	public static void AddValidationErrors(IHasExtraProperties extensibleObject, List<ValidationResult> validationErrors, string propertyName, object? value, ValidationContext? objectValidationContext = null)
	{
		Check.NotNull(extensibleObject, "extensibleObject");
		Check.NotNull(validationErrors, "validationErrors");
		Check.NotNullOrWhiteSpace(propertyName, "propertyName");
		if (objectValidationContext == null)
		{
			objectValidationContext = new ValidationContext(extensibleObject, null, new Dictionary<object, object>());
		}
		Type type = ProxyHelper.UnProxy(extensibleObject).GetType();
		ObjectExtensionInfo orNull = ObjectExtensionManager.Instance.GetOrNull(type);
		if (orNull != null)
		{
			ObjectExtensionPropertyInfo propertyOrNull = orNull.GetPropertyOrNull(propertyName);
			if (propertyOrNull != null)
			{
				AddPropertyValidationErrors(extensibleObject, validationErrors, objectValidationContext, propertyOrNull, value);
			}
		}
	}

	private static void AddPropertyValidationErrors(IHasExtraProperties extensibleObject, List<ValidationResult> validationErrors, ValidationContext objectValidationContext, ObjectExtensionInfo objectExtensionInfo)
	{
		ImmutableList<ObjectExtensionPropertyInfo> properties = objectExtensionInfo.GetProperties();
		if (!properties.Any())
		{
			return;
		}
		foreach (ObjectExtensionPropertyInfo item in properties)
		{
			AddPropertyValidationErrors(extensibleObject, validationErrors, objectValidationContext, item, extensibleObject.GetProperty(item.Name));
		}
	}

	private static void AddPropertyValidationErrors(IHasExtraProperties extensibleObject, List<ValidationResult> validationErrors, ValidationContext objectValidationContext, ObjectExtensionPropertyInfo property, object? value)
	{
		AddPropertyValidationAttributeErrors(extensibleObject, validationErrors, objectValidationContext, property, value);
		ExecuteCustomPropertyValidationActions(extensibleObject, validationErrors, objectValidationContext, property, value);
	}

	private static void AddPropertyValidationAttributeErrors(IHasExtraProperties extensibleObject, List<ValidationResult> validationErrors, ValidationContext objectValidationContext, ObjectExtensionPropertyInfo property, object? value)
	{
		ValidationAttribute[] validationAttributes = property.GetValidationAttributes();
		if (!validationAttributes.Any())
		{
			return;
		}
		ValidationContext validationContext = new ValidationContext(extensibleObject, objectValidationContext, null)
		{
			DisplayName = property.Name,
			MemberName = property.Name
		};
		ValidationAttribute[] array = validationAttributes;
		for (int i = 0; i < array.Length; i++)
		{
			ValidationResult validationResult = array[i].GetValidationResult(value, validationContext);
			if (validationResult != null)
			{
				validationErrors.Add(validationResult);
			}
		}
	}

	private static void ExecuteCustomPropertyValidationActions(IHasExtraProperties extensibleObject, List<ValidationResult> validationErrors, ValidationContext objectValidationContext, ObjectExtensionPropertyInfo property, object? value)
	{
		if (!property.Validators.Any())
		{
			return;
		}
		ObjectExtensionPropertyValidationContext obj = new ObjectExtensionPropertyValidationContext(property, extensibleObject, validationErrors, objectValidationContext, value);
		foreach (Action<ObjectExtensionPropertyValidationContext> validator in property.Validators)
		{
			validator(obj);
		}
	}

	private static void ExecuteCustomObjectValidationActions(IHasExtraProperties extensibleObject, List<ValidationResult> validationErrors, ValidationContext objectValidationContext, ObjectExtensionInfo objectExtensionInfo)
	{
		if (!objectExtensionInfo.Validators.Any())
		{
			return;
		}
		ObjectExtensionValidationContext obj = new ObjectExtensionValidationContext(objectExtensionInfo, extensibleObject, validationErrors, objectValidationContext);
		foreach (Action<ObjectExtensionValidationContext> validator in objectExtensionInfo.Validators)
		{
			validator(obj);
		}
	}
}
