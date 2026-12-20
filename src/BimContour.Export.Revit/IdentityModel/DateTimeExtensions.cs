using System;

namespace IdentityModel;

internal static class DateTimeExtensions
{
	public static long ToEpochTime(this DateTime dateTime)
	{
		return (dateTime.ToUniversalTime().Ticks - new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).Ticks) / 10000000;
	}

	public static DateTime ToDateTimeFromEpoch(this long date)
	{
		long value = date * 10000000;
		return new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddTicks(value);
	}
}
