using System.Linq.Dynamic.Core.Validation;
using System.Threading.Tasks;

namespace System.Linq.Dynamic.Core.Util;

internal static class TaskUtils
{
	public static void Run(Action action)
	{
		Check.NotNull(action, "action");
		Task.Run(action);
	}
}
