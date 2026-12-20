using System.Collections.Generic;
using System.Text.Json.Nodes;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.SimpleStateChecking;

internal class SimpleStateCheckerSerializer : ISimpleStateCheckerSerializer, ISingletonDependency
{
	private readonly IEnumerable<ISimpleStateCheckerSerializerContributor> _contributors;

	public SimpleStateCheckerSerializer(IEnumerable<ISimpleStateCheckerSerializerContributor> contributors)
	{
		_contributors = contributors;
	}

	public string? Serialize<TState>(ISimpleStateChecker<TState> checker) where TState : IHasSimpleStateCheckers<TState>
	{
		foreach (ISimpleStateCheckerSerializerContributor contributor in _contributors)
		{
			string text = contributor.SerializeToJson(checker);
			if (text != null)
			{
				return text;
			}
		}
		return null;
	}

	public string? Serialize<TState>(ISimpleStateChecker<TState> checker, TState state) where TState : IHasSimpleStateCheckers<TState>
	{
		foreach (ISimpleStateCheckerSerializerContributor contributor in _contributors)
		{
			string text = contributor.SerializeToJson(checker, state);
			if (text != null)
			{
				return text;
			}
		}
		return null;
	}

	public ISimpleStateChecker<TState>? Deserialize<TState>(JsonObject jsonObject, TState state) where TState : IHasSimpleStateCheckers<TState>
	{
		foreach (ISimpleStateCheckerSerializerContributor contributor in _contributors)
		{
			ISimpleStateChecker<TState> simpleStateChecker = contributor.Deserialize(jsonObject, state);
			if (simpleStateChecker != null)
			{
				return simpleStateChecker;
			}
		}
		return null;
	}
}
