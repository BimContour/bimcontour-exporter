using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Diagnostics.Metrics;

internal sealed class InstrumentAdvice<T> where T : struct
{
	private ReadOnlyCollection<T> _HistogramBucketBoundaries;

	public IReadOnlyList<T>? HistogramBucketBoundaries
	{
		get
		{
			return _HistogramBucketBoundaries;
		}
		set
		{
			_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EExceptionPolyfills.ThrowIfNull(value, "value");
			List<T> list = new List<T>(value);
			if (!IsSortedAndDistinct(list))
			{
				throw new ArgumentException(_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003ESR.InvalidHistogramExplicitBucketBoundaries, "value");
			}
			_HistogramBucketBoundaries = new ReadOnlyCollection<T>(list);
		}
	}

	public InstrumentAdvice()
	{
		Instrument.ValidateTypeParameter<T>();
	}

	private static bool IsSortedAndDistinct(List<T> values)
	{
		Comparer<T> comparer = Comparer<T>.Default;
		for (int i = 1; i < values.Count; i++)
		{
			if (comparer.Compare(values[i - 1], values[i]) >= 0)
			{
				return false;
			}
		}
		return true;
	}
}
