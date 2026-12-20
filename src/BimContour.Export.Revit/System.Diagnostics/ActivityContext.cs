using System.Diagnostics.CodeAnalysis;

namespace System.Diagnostics;

internal readonly struct ActivityContext(ActivityTraceId traceId, ActivitySpanId spanId, ActivityTraceFlags traceFlags, string? traceState = null, bool isRemote = false) : IEquatable<ActivityContext>
{
	public ActivityTraceId TraceId { get; } = traceId;

	public ActivitySpanId SpanId { get; } = spanId;

	public ActivityTraceFlags TraceFlags { get; } = traceFlags;

	public string? TraceState { get; } = traceState;

	public bool IsRemote { get; } = isRemote;

	public static bool TryParse(string? traceParent, string? traceState, bool isRemote, out ActivityContext context)
	{
		if (traceParent == null)
		{
			context = default;
			return false;
		}
		return Activity.TryConvertIdToContext(traceParent, traceState, isRemote, out context);
	}

	public static bool TryParse(string? traceParent, string? traceState, out ActivityContext context)
	{
		return TryParse(traceParent, traceState, isRemote: false, out context);
	}

	public static ActivityContext Parse(string traceParent, string? traceState)
	{
		_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EExceptionPolyfills.ThrowIfNull(traceParent, "traceParent");
		if (!Activity.TryConvertIdToContext(traceParent, traceState, isRemote: false, out var context))
		{
			throw new ArgumentException(_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003ESR.InvalidTraceParent);
		}
		return context;
	}

	public bool Equals(ActivityContext value)
	{
		if (SpanId.Equals(value.SpanId) && TraceId.Equals(value.TraceId) && TraceFlags == value.TraceFlags && TraceState == value.TraceState)
		{
			return IsRemote == value.IsRemote;
		}
		return false;
	}

	public override bool Equals([_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003ENotNullWhen(true)] object? obj)
	{
		if (!(obj is ActivityContext value))
		{
			return false;
		}
		return Equals(value);
	}

	public static bool operator ==(ActivityContext left, ActivityContext right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ActivityContext left, ActivityContext right)
	{
		return !(left == right);
	}

	public override int GetHashCode()
	{
		if (this == default(ActivityContext))
		{
			return 0;
		}
		int num = 5381;
		num = (num << 5) + num + TraceId.GetHashCode();
		num = (num << 5) + num + SpanId.GetHashCode();
		num = (int)((num << 5) + num + TraceFlags);
		return (num << 5) + num + ((TraceState != null) ? TraceState.GetHashCode() : 0);
	}
}
