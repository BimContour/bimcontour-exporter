using System;
using System.Reflection;
using System.Threading.Tasks;

namespace Volo.Abp.Threading;

internal static class InternalAsyncHelper
{
	public static async Task AwaitTaskWithFinally(Task actualReturnValue, Action<Exception?> finalAction)
	{
		Exception exception = null;
		try
		{
			await actualReturnValue.ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			exception = ex;
			throw;
		}
		finally
		{
			finalAction(exception);
		}
	}

	public static async Task AwaitTaskWithPostActionAndFinally(Task actualReturnValue, Func<Task> postAction, Action<Exception?> finalAction)
	{
		Exception exception = null;
		try
		{
			await actualReturnValue.ConfigureAwait(continueOnCapturedContext: false);
			await postAction().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			exception = ex;
			throw;
		}
		finally
		{
			finalAction(exception);
		}
	}

	public static async Task AwaitTaskWithPreActionAndPostActionAndFinally(Func<Task> actualReturnValue, Func<Task>? preAction = null, Func<Task>? postAction = null, Action<Exception?>? finalAction = null)
	{
		Exception exception = null;
		try
		{
			if (preAction != null)
			{
				await preAction().ConfigureAwait(continueOnCapturedContext: false);
			}
			await actualReturnValue().ConfigureAwait(continueOnCapturedContext: false);
			if (postAction != null)
			{
				await postAction().ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception ex)
		{
			exception = ex;
			throw;
		}
		finally
		{
			finalAction?.Invoke(exception);
		}
	}

	public static async Task<T> AwaitTaskWithFinallyAndGetResult<T>(Task<T> actualReturnValue, Action<Exception?> finalAction)
	{
		Exception exception = null;
		try
		{
			return await actualReturnValue.ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			exception = ex;
			throw;
		}
		finally
		{
			finalAction(exception);
		}
	}

	public static object CallAwaitTaskWithFinallyAndGetResult(Type taskReturnType, object actualReturnValue, Action<Exception> finalAction)
	{
		return typeof(InternalAsyncHelper).GetTypeInfo().GetMethod("AwaitTaskWithFinallyAndGetResult", BindingFlags.Static | BindingFlags.Public).MakeGenericMethod(taskReturnType)
			.Invoke(null, new object[2] { actualReturnValue, finalAction });
	}

	public static async Task<T> AwaitTaskWithPostActionAndFinallyAndGetResult<T>(Task<T> actualReturnValue, Func<Task> postAction, Action<Exception?> finalAction)
	{
		Exception exception = null;
		try
		{
			T result = await actualReturnValue.ConfigureAwait(continueOnCapturedContext: false);
			await postAction().ConfigureAwait(continueOnCapturedContext: false);
			return result;
		}
		catch (Exception ex)
		{
			exception = ex;
			throw;
		}
		finally
		{
			finalAction(exception);
		}
	}

	public static object CallAwaitTaskWithPostActionAndFinallyAndGetResult(Type taskReturnType, object actualReturnValue, Func<Task> action, Action<Exception> finalAction)
	{
		return typeof(InternalAsyncHelper).GetTypeInfo().GetMethod("AwaitTaskWithPostActionAndFinallyAndGetResult", BindingFlags.Static | BindingFlags.Public).MakeGenericMethod(taskReturnType)
			.Invoke(null, new object[3] { actualReturnValue, action, finalAction });
	}

	public static async Task<T> AwaitTaskWithPreActionAndPostActionAndFinallyAndGetResult<T>(Func<Task<T>> actualReturnValue, Func<Task>? preAction = null, Func<Task>? postAction = null, Action<Exception?>? finalAction = null)
	{
		Exception exception = null;
		try
		{
			if (preAction != null)
			{
				await preAction().ConfigureAwait(continueOnCapturedContext: false);
			}
			T result = await actualReturnValue().ConfigureAwait(continueOnCapturedContext: false);
			if (postAction != null)
			{
				await postAction().ConfigureAwait(continueOnCapturedContext: false);
			}
			return result;
		}
		catch (Exception ex)
		{
			exception = ex;
			throw;
		}
		finally
		{
			finalAction?.Invoke(exception);
		}
	}

	public static object CallAwaitTaskWithPreActionAndPostActionAndFinallyAndGetResult(Type taskReturnType, Func<object> actualReturnValue, Func<Task>? preAction = null, Func<Task>? postAction = null, Action<Exception>? finalAction = null)
	{
		object obj = typeof(InternalAsyncHelper).GetTypeInfo().GetMethod("ConvertFuncOfObjectToFuncOfTask", BindingFlags.Static | BindingFlags.NonPublic).MakeGenericMethod(taskReturnType)
			.Invoke(null, new object[1] { actualReturnValue });
		return typeof(InternalAsyncHelper).GetTypeInfo().GetMethod("AwaitTaskWithPreActionAndPostActionAndFinallyAndGetResult", BindingFlags.Static | BindingFlags.Public).MakeGenericMethod(taskReturnType)
			.Invoke(null, new object[4] { obj, preAction, postAction, finalAction });
	}

	private static Func<Task<T>> ConvertFuncOfObjectToFuncOfTask<T>(Func<object> actualReturnValue)
	{
		return () => (Task<T>)actualReturnValue();
	}
}
