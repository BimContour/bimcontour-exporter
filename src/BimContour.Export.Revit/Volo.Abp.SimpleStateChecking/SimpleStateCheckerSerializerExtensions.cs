using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

namespace Volo.Abp.SimpleStateChecking;

internal static class SimpleStateCheckerSerializerExtensions
{
	public static string? Serialize<TState>(this ISimpleStateCheckerSerializer serializer, IList<ISimpleStateChecker<TState>> stateCheckers) where TState : IHasSimpleStateCheckers<TState>
	{
		return SerializeCore(stateCheckers, serializer.Serialize);
	}

	public static string? Serialize<TState>(this ISimpleStateCheckerSerializer serializer, IList<ISimpleStateChecker<TState>> stateCheckers, TState state) where TState : IHasSimpleStateCheckers<TState>
	{
		return SerializeCore(stateCheckers, (ISimpleStateChecker<TState> c) => serializer.Serialize(c, state));
	}

	private static string? SerializeCore<TState>(IList<ISimpleStateChecker<TState>> stateCheckers, Func<ISimpleStateChecker<TState>, string?> serializeChecker) where TState : IHasSimpleStateCheckers<TState>
	{
		switch (stateCheckers.Count)
		{
		case 0:
			return null;
		case 1:
		{
			string text2 = serializeChecker(stateCheckers.Single());
			if (text2 == null)
			{
				return null;
			}
			return "[" + text2 + "]";
		}
		default:
		{
			List<string> list = new List<string>(stateCheckers.Count);
			foreach (ISimpleStateChecker<TState> stateChecker in stateCheckers)
			{
				string text = serializeChecker(stateChecker);
				if (text != null)
				{
					list.Add(text);
				}
			}
			if (!list.Any())
			{
				return null;
			}
			return "[" + list.JoinAsString(",") + "]";
		}
		}
	}

	public static ISimpleStateChecker<TState>[] DeserializeArray<TState>(this ISimpleStateCheckerSerializer serializer, string value, TState state) where TState : IHasSimpleStateCheckers<TState>
	{
		if (AbpStringExtensions.IsNullOrWhiteSpace(value))
		{
			return Array.Empty<ISimpleStateChecker<TState>>();
		}
		if (!(JsonNode.Parse(value) is JsonArray { Count: not 0 } jsonArray))
		{
			return Array.Empty<ISimpleStateChecker<TState>>();
		}
		if (jsonArray.Count == 1)
		{
			if (!(jsonArray[0] is JsonObject jsonObject))
			{
				throw new AbpException("JSON value is not an array of objects: " + value);
			}
			ISimpleStateChecker<TState> simpleStateChecker = serializer.Deserialize(jsonObject, state);
			if (simpleStateChecker == null)
			{
				return Array.Empty<ISimpleStateChecker<TState>>();
			}
			return new ISimpleStateChecker<TState>[1] { simpleStateChecker };
		}
		List<ISimpleStateChecker<TState>> list = new List<ISimpleStateChecker<TState>>();
		for (int i = 0; i < jsonArray.Count; i++)
		{
			if (!(jsonArray[i] is JsonObject jsonObject2))
			{
				throw new AbpException("JSON value is not an array of objects: " + value);
			}
			list.Add(serializer.Deserialize(jsonObject2, state));
		}
		return list.Where((ISimpleStateChecker<TState> x) => x != null).ToArray();
	}
}
