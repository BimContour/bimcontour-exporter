using System.Linq;
using System.Threading.Tasks;

namespace Volo.Abp.SimpleStateChecking;

internal abstract class SimpleBatchStateCheckerBase<TState> : ISimpleBatchStateChecker<TState>, ISimpleStateChecker<TState> where TState : IHasSimpleStateCheckers<TState>
{
	public async Task<bool> IsEnabledAsync(SimpleStateCheckerContext<TState> context)
	{
		return (await IsEnabledAsync(new SimpleBatchStateCheckerContext<TState>(context.ServiceProvider, new TState[1] { context.State })).ConfigureAwait(continueOnCapturedContext: false)).Values.All((bool x) => x);
	}

	public abstract Task<SimpleStateCheckerResult<TState>> IsEnabledAsync(SimpleBatchStateCheckerContext<TState> context);
}
