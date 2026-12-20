using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace IdentityModel.Internal;

internal static class TaskHelpers
{
	public static bool CanConfigureAwaitFalse { get; set; } = true;

	public static bool CanFactoryStartNew { get; set; } = true;

	internal static ConfiguredTaskAwaitable ConfigureAwait(this Task task)
	{
		return task.ConfigureAwait(!CanConfigureAwaitFalse);
	}

	internal static ConfiguredTaskAwaitable<TResult> ConfigureAwait<TResult>(this Task<TResult> task)
	{
		return task.ConfigureAwait(!CanConfigureAwaitFalse);
	}
}
