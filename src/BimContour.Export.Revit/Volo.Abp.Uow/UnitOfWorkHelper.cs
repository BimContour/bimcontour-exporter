using System.Linq;
using System.Reflection;

namespace Volo.Abp.Uow;

internal static class UnitOfWorkHelper
{
	public static bool IsUnitOfWorkType(TypeInfo implementationType)
	{
		if (HasUnitOfWorkAttribute(implementationType) || AnyMethodHasUnitOfWorkAttribute(implementationType))
		{
			return true;
		}
		if (typeof(IUnitOfWorkEnabled).GetTypeInfo().IsAssignableFrom(implementationType))
		{
			return true;
		}
		return false;
	}

	public static bool IsUnitOfWorkMethod(MethodInfo methodInfo, out UnitOfWorkAttribute? unitOfWorkAttribute)
	{
		Check.NotNull(methodInfo, "methodInfo");
		UnitOfWorkAttribute[] source = methodInfo.GetCustomAttributes(inherit: true).OfType<UnitOfWorkAttribute>().ToArray();
		if (source.Any())
		{
			unitOfWorkAttribute = source.First();
			return !unitOfWorkAttribute.IsDisabled;
		}
		if (methodInfo.DeclaringType != null)
		{
			source = methodInfo.DeclaringType.GetTypeInfo().GetCustomAttributes(inherit: true).OfType<UnitOfWorkAttribute>()
				.ToArray();
			if (source.Any())
			{
				unitOfWorkAttribute = source.First();
				return !unitOfWorkAttribute.IsDisabled;
			}
			if (typeof(IUnitOfWorkEnabled).GetTypeInfo().IsAssignableFrom(methodInfo.DeclaringType))
			{
				unitOfWorkAttribute = null;
				return true;
			}
		}
		unitOfWorkAttribute = null;
		return false;
	}

	public static UnitOfWorkAttribute? GetUnitOfWorkAttributeOrNull(MethodInfo methodInfo)
	{
		UnitOfWorkAttribute[] array = methodInfo.GetCustomAttributes(inherit: true).OfType<UnitOfWorkAttribute>().ToArray();
		if (array.Length != 0)
		{
			return array[0];
		}
		if (methodInfo.DeclaringType != null)
		{
			array = methodInfo.DeclaringType.GetTypeInfo().GetCustomAttributes(inherit: true).OfType<UnitOfWorkAttribute>()
				.ToArray();
			if (array.Length != 0)
			{
				return array[0];
			}
		}
		return null;
	}

	private static bool AnyMethodHasUnitOfWorkAttribute(TypeInfo implementationType)
	{
		return implementationType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Any(HasUnitOfWorkAttribute);
	}

	private static bool HasUnitOfWorkAttribute(MemberInfo methodInfo)
	{
		return methodInfo.IsDefined(typeof(UnitOfWorkAttribute), inherit: true);
	}
}
