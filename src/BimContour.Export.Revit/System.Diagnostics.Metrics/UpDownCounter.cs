using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.Metrics;

internal sealed class UpDownCounter<T> : Instrument<T> where T : struct
{
	internal UpDownCounter(Meter meter, string name, string unit, string description)
		: this(meter, name, unit, description, (IEnumerable<KeyValuePair<string, object>>)null)
	{
	}

	internal UpDownCounter(Meter meter, string name, string unit, string description, IEnumerable<KeyValuePair<string, object>> tags)
		: base(meter, name, unit, description, tags)
	{
		Publish();
	}

	public void Add(T delta)
	{
		RecordMeasurement(delta);
	}

	public void Add(T delta, KeyValuePair<string, object?> tag)
	{
		RecordMeasurement(delta, tag);
	}

	public void Add(T delta, KeyValuePair<string, object?> tag1, KeyValuePair<string, object?> tag2)
	{
		RecordMeasurement(delta, tag1, tag2);
	}

	public void Add(T delta, KeyValuePair<string, object?> tag1, KeyValuePair<string, object?> tag2, KeyValuePair<string, object?> tag3)
	{
		RecordMeasurement(delta, tag1, tag2, tag3);
	}

	public void Add(T delta, [_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EParamCollection] scoped ReadOnlySpan<KeyValuePair<string, object?>> tags)
	{
		RecordMeasurement(delta, tags);
	}

	public void Add(T delta, params KeyValuePair<string, object?>[] tags)
	{
		RecordMeasurement(delta, MemoryExtensions.AsSpan(tags));
	}

	public void Add(T delta, in TagList tagList)
	{
		RecordMeasurement(delta, in tagList);
	}
}
