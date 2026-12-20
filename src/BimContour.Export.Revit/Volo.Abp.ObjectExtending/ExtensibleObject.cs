using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Data;
using Volo.Abp.DynamicProxy;

namespace Volo.Abp.ObjectExtending;

[Serializable]
internal class ExtensibleObject : IHasExtraProperties, IValidatableObject
{
	public ExtraPropertyDictionary ExtraProperties { get; protected set; }

	public ExtensibleObject()
		: this(setDefaultsForExtraProperties: true)
	{
	}

	public ExtensibleObject(bool setDefaultsForExtraProperties)
	{
		ExtraProperties = new ExtraPropertyDictionary();
		if (setDefaultsForExtraProperties)
		{
			this.SetDefaultsForExtraProperties(ProxyHelper.UnProxy(this).GetType());
		}
	}

	public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		return ExtensibleObjectValidator.GetValidationErrors(this, validationContext);
	}
}
