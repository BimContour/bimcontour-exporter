using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.SimpleStateChecking;

internal class SimpleStateCheckerManager<TState> : ISimpleStateCheckerManager<TState> where TState : IHasSimpleStateCheckers<TState>
{
	protected IServiceProvider ServiceProvider { get; }

	protected AbpSimpleStateCheckerOptions<TState> Options { get; }

	public SimpleStateCheckerManager(IServiceProvider serviceProvider, IOptions<AbpSimpleStateCheckerOptions<TState>> options)
	{
		ServiceProvider = serviceProvider;
		Options = options.Value;
	}

	public virtual async Task<bool> IsEnabledAsync(TState state)
	{
		return await InternalIsEnabledAsync(state, useBatchChecker: true).ConfigureAwait(continueOnCapturedContext: false);
	}

	public virtual async Task<SimpleStateCheckerResult<TState>> IsEnabledAsync(TState[] states)
	{
		SimpleStateCheckerResult<TState> result = new SimpleStateCheckerResult<TState>(states);
		IServiceScope scope = ServiceProvider.CreateScope();
		try
		{
			IEnumerable<ISimpleBatchStateChecker<TState>> enumerable = from ISimpleBatchStateChecker<TState> x in from x in states.SelectMany((TState x) => x.StateCheckers)
					where x is ISimpleBatchStateChecker<TState>
					select x
				group x by x into x
				select x.Key;
			foreach (ISimpleBatchStateChecker<TState> stateChecker in enumerable)
			{
				SimpleBatchStateCheckerContext<TState> context = new SimpleBatchStateCheckerContext<TState>(scope.ServiceProvider.GetRequiredService<ICachedServiceProvider>(), states.Where((TState x) => x.StateCheckers.Contains(stateChecker)).ToArray());
				foreach (KeyValuePair<TState, bool> item in await stateChecker.IsEnabledAsync(context).ConfigureAwait(continueOnCapturedContext: false))
				{
					result[item.Key] = result[item.Key] && item.Value;
				}
				if (result.Values.All((bool x) => !x))
				{
					return result;
				}
			}
			foreach (ISimpleBatchStateChecker<TState> item2 in from x in Options.GlobalStateCheckers
				where typeof(ISimpleBatchStateChecker<TState>).IsAssignableFrom(x)
				select scope.ServiceProvider.GetRequiredService(x))
			{
				SimpleBatchStateCheckerContext<TState> context2 = new SimpleBatchStateCheckerContext<TState>(scope.ServiceProvider.GetRequiredService<ICachedServiceProvider>(), states.Where((TState x) => result.Any((KeyValuePair<TState, bool> y) => y.Key.Equals(x) && y.Value)).ToArray());
				foreach (KeyValuePair<TState, bool> item3 in await item2.IsEnabledAsync(context2).ConfigureAwait(continueOnCapturedContext: false))
				{
					result[item3.Key] = item3.Value;
				}
			}
			bool hasNonBatchGlobalCheckers = Options.GlobalStateCheckers.Any((Type x) => !typeof(ISimpleBatchStateChecker<TState>).IsAssignableFrom(x));
			for (int num = 0; num < states.Length; num++)
			{
				TState val = states[num];
				if (result[val] && (hasNonBatchGlobalCheckers || val.StateCheckers.Any((ISimpleStateChecker<TState> x) => !(x is ISimpleBatchStateChecker<TState>))))
				{
					SimpleStateCheckerResult<TState> simpleStateCheckerResult = result;
					TState key = val;
					simpleStateCheckerResult[key] = await EvaluateCheckersAsync(val, useBatchChecker: false, scope).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			return result;
		}
		finally
		{
			if (scope != null)
			{
				scope.Dispose();
			}
		}
	}

	protected virtual async Task<bool> InternalIsEnabledAsync(TState state, bool useBatchChecker)
	{
		bool flag = AbpEnumerableExtensions.WhereIf(state.StateCheckers, !useBatchChecker, (ISimpleStateChecker<TState> x) => !(x is ISimpleBatchStateChecker<TState>)).Any();
		bool flag2 = AbpEnumerableExtensions.WhereIf(Options.GlobalStateCheckers, !useBatchChecker, (Type x) => !typeof(ISimpleBatchStateChecker<TState>).IsAssignableFrom(x)).Any();
		if (!flag && !flag2)
		{
			return true;
		}
		using IServiceScope scope = ServiceProvider.CreateScope();
		return await EvaluateCheckersAsync(state, useBatchChecker, scope).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected virtual async Task<bool> EvaluateCheckersAsync(TState state, bool useBatchChecker, IServiceScope scope)
	{
		IServiceProvider serviceProvider;
		if (useBatchChecker)
		{
			IServiceProvider requiredService = scope.ServiceProvider.GetRequiredService<ICachedServiceProvider>();
			serviceProvider = requiredService;
		}
		else
		{
			IServiceProvider requiredService = scope.ServiceProvider.GetRequiredService<ITransientCachedServiceProvider>();
			serviceProvider = requiredService;
		}
		SimpleStateCheckerContext<TState> context = new SimpleStateCheckerContext<TState>(serviceProvider, state);
		foreach (ISimpleStateChecker<TState> item in AbpEnumerableExtensions.WhereIf(state.StateCheckers, !useBatchChecker, (ISimpleStateChecker<TState> x) => !(x is ISimpleBatchStateChecker<TState>)))
		{
			if (!(await item.IsEnabledAsync(context).ConfigureAwait(continueOnCapturedContext: false)))
			{
				return false;
			}
		}
		foreach (ISimpleStateChecker<TState> item2 in from x in AbpEnumerableExtensions.WhereIf(Options.GlobalStateCheckers, !useBatchChecker, (Type x) => !typeof(ISimpleBatchStateChecker<TState>).IsAssignableFrom(x))
			select scope.ServiceProvider.GetRequiredService(x))
		{
			if (!(await item2.IsEnabledAsync(context).ConfigureAwait(continueOnCapturedContext: false)))
			{
				return false;
			}
		}
		return true;
	}
}
