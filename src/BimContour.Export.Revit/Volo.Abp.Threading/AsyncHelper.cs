using System;
using System.Reflection;
using System.Threading.Tasks;
using Nito.AsyncEx;

namespace Volo.Abp.Threading;

internal static class AsyncHelper
{
	public static bool IsAsync(this MethodInfo method)
	{
		Check.NotNull(method, "method");
		return method.ReturnType.IsTaskOrTaskOfT();
	}

	public static bool IsTaskOrTaskOfT(this Type type)
	{
		if (!(type == typeof(Task)))
		{
			if (type.GetTypeInfo().IsGenericType)
			{
				return type.GetGenericTypeDefinition() == typeof(Task<>);
			}
			return false;
		}
		return true;
	}

	public static bool IsTaskOfT(this Type type)
	{
		if (type.GetTypeInfo().IsGenericType)
		{
			return type.GetGenericTypeDefinition() == typeof(Task<>);
		}
		return false;
	}

	public static Type UnwrapTask(Type type)
	{
		Check.NotNull(type, "type");
		if (type == typeof(Task))
		{
			return typeof(void);
		}
		if (type.IsTaskOfT())
		{
			return type.GenericTypeArguments[0];
		}
		return type;
	}

	public static TResult RunSync<TResult>(Func<Task<TResult>> func)
	{
		return AsyncContext.Run(func);
	}

	public static void RunSync(Func<Task> action)
	{
		AsyncContext.Run(action);
	}
}
