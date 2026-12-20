using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Data;

namespace Volo.Abp.ObjectExtending;

internal class ObjectExtensionPropertyValidationContext
{
	public ObjectExtensionPropertyInfo ExtensionPropertyInfo { get; }

	public IHasExtraProperties ValidatingObject { get; }

	public List<ValidationResult> ValidationErrors { get; }

	public ValidationContext ValidationContext { get; }

	public object? Value { get; }

	public IServiceProvider? ServiceProvider => ValidationContext;

	public ObjectExtensionPropertyValidationContext(ObjectExtensionPropertyInfo objectExtensionPropertyInfo, IHasExtraProperties validatingObject, List<ValidationResult> validationErrors, ValidationContext validationContext, object? value)
	{
		ExtensionPropertyInfo = Check.NotNull(objectExtensionPropertyInfo, "objectExtensionPropertyInfo");
		ValidatingObject = Check.NotNull(validatingObject, "validatingObject");
		ValidationErrors = Check.NotNull(validationErrors, "validationErrors");
		ValidationContext = Check.NotNull(validationContext, "validationContext");
		Value = value;
	}
}
