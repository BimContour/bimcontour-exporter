using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Volo.Abp.Validation;

internal interface IHasValidationErrors
{
	IList<ValidationResult> ValidationErrors { get; }
}
