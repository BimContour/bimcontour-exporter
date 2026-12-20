using System.Collections.Generic;
using System.Linq;

namespace AnyOfTypes;

internal static class HashCodeCalculator
{
	public static int GetHashCode(IEnumerable<object> hashFieldValues)
	{
		return hashFieldValues.Aggregate(-2128831035, HashCodeAggregator);
		static int HashCodeAggregator(int hashCode, object value)
		{
			if (value != null)
			{
				return (hashCode ^ value.GetHashCode()) * 16777619;
			}
			return (hashCode ^ 0) * 16777619;
		}
	}
}
