using System.Threading.Tasks;

namespace Volo.Abp.Threading;

internal static class TaskCache
{
	public static Task<bool> TrueResult { get; }

	public static Task<bool> FalseResult { get; }

	static TaskCache()
	{
		TrueResult = Task.FromResult(result: true);
		FalseResult = Task.FromResult(result: false);
	}
}
