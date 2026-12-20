using System.Collections.Generic;

namespace Volo.Abp.SimpleStateChecking;

internal class SimpleStateCheckerResult<TState> : Dictionary<TState, bool> where TState : IHasSimpleStateCheckers<TState>
{
	public SimpleStateCheckerResult()
	{
	}

	public SimpleStateCheckerResult(IEnumerable<TState> states, bool initValue = true)
	{
		foreach (TState state in states)
		{
			Add(state, initValue);
		}
	}
}
