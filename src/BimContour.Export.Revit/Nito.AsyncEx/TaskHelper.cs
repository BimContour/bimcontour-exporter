using System;
using System.Threading.Tasks;

namespace Nito.AsyncEx;

internal static class TaskHelper
{
	public static async Task ExecuteAsTask(Action func)
	{
		if (func == null)
		{
			throw new ArgumentNullException("func");
		}
		func();
	}

	public static async Task<T> ExecuteAsTask<T>(Func<T> func)
	{
		if (func == null)
		{
			throw new ArgumentNullException("func");
		}
		return func();
	}
}
