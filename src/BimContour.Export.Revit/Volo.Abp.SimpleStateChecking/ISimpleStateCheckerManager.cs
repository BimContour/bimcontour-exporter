using System.Threading.Tasks;

namespace Volo.Abp.SimpleStateChecking;

internal interface ISimpleStateCheckerManager<TState> where TState : IHasSimpleStateCheckers<TState>
{
	Task<bool> IsEnabledAsync(TState state);

	Task<SimpleStateCheckerResult<TState>> IsEnabledAsync(TState[] states);
}
