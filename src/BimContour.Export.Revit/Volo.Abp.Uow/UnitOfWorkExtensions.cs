using System;
using System.Collections.Generic;
using System.Linq;

namespace Volo.Abp.Uow;

internal static class UnitOfWorkExtensions
{
	public static bool IsReservedFor(this IUnitOfWork unitOfWork, string reservationName)
	{
		Check.NotNull(unitOfWork, "unitOfWork");
		if (unitOfWork.IsReserved)
		{
			return unitOfWork.ReservationName == reservationName;
		}
		return false;
	}

	public static void AddItem<TValue>(this IUnitOfWork unitOfWork, string key, TValue value) where TValue : class
	{
		Check.NotNull(unitOfWork, "unitOfWork");
		unitOfWork.Items[key] = value;
	}

	public static TValue GetItemOrDefault<TValue>(this IUnitOfWork unitOfWork, string key) where TValue : class
	{
		Check.NotNull(unitOfWork, "unitOfWork");
		return unitOfWork.Items.FirstOrDefault((KeyValuePair<string, object> x) => x.Key == key).Value.As<TValue>();
	}

	public static TValue GetOrAddItem<TValue>(this IUnitOfWork unitOfWork, string key, Func<string, TValue> factory) where TValue : class
	{
		Check.NotNull(unitOfWork, "unitOfWork");
		return unitOfWork.Items.GetOrAdd(key, factory).As<TValue>();
	}

	public static void RemoveItem(this IUnitOfWork unitOfWork, string key)
	{
		Check.NotNull(unitOfWork, "unitOfWork");
		unitOfWork.Items.RemoveAll((KeyValuePair<string, object> x) => x.Key == key);
	}
}
