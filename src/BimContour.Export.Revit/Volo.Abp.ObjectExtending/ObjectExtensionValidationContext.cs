using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Data;

namespace Volo.Abp.ObjectExtending;

internal class ObjectExtensionValidationContext
{
	public ObjectExtensionInfo ObjectExtensionInfo { get; }

	public IHasExtraProperties ValidatingObject { get; }

	public List<ValidationResult> ValidationErrors { get; }

	public ValidationContext ValidationContext { get; }

	public IServiceProvider? ServiceProvider => ValidationContext;

	public ObjectExtensionValidationContext(ObjectExtensionInfo objectExtensionInfo, IHasExtraProperties validatingObject, List<ValidationResult> validationErrors, ValidationContext validationContext)
	{
		ObjectExtensionInfo = Check.NotNull(objectExtensionInfo, "objectExtensionInfo");
		ValidatingObject = Check.NotNull(validatingObject, "validatingObject");
		ValidationErrors = Check.NotNull(validationErrors, "validationErrors");
		ValidationContext = Check.NotNull(validationContext, "validationContext");
	}
}
