using System.Text.Json.Nodes;

namespace Volo.Abp.SimpleStateChecking;

internal interface ISimpleStateCheckerSerializer
{
	string? Serialize<TState>(ISimpleStateChecker<TState> checker) where TState : IHasSimpleStateCheckers<TState>;

	string? Serialize<TState>(ISimpleStateChecker<TState> checker, TState state) where TState : IHasSimpleStateCheckers<TState>;

	ISimpleStateChecker<TState>? Deserialize<TState>(JsonObject jsonObject, TState state) where TState : IHasSimpleStateCheckers<TState>;
}
