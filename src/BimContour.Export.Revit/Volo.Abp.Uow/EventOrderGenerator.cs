using System.Threading;

namespace Volo.Abp.Uow;

internal static class EventOrderGenerator
{
	private static long _lastOrder;

	public static long GetNext()
	{
		return Interlocked.Increment(ref _lastOrder);
	}
}
