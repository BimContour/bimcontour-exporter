using System.Collections.Generic;

namespace Volo.Abp.SimpleStateChecking;

internal interface IHasSimpleStateCheckers<TState> where TState : IHasSimpleStateCheckers<TState>
{
	List<ISimpleStateChecker<TState>> StateCheckers { get; }
}
