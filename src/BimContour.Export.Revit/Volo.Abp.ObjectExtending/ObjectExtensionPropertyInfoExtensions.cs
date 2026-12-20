using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Volo.Abp.ObjectExtending;

internal static class ObjectExtensionPropertyInfoExtensions
{
	public static ValidationAttribute[] GetValidationAttributes(this ObjectExtensionPropertyInfo propertyInfo)
	{
		return propertyInfo.Attributes.OfType<ValidationAttribute>().ToArray();
	}
}
