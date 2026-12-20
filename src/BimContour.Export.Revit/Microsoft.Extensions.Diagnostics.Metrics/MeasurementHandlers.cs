using System.Diagnostics.Metrics;

namespace Microsoft.Extensions.Diagnostics.Metrics;

internal class MeasurementHandlers
{
	public MeasurementCallback<byte>? ByteHandler { get; set; }

	public MeasurementCallback<short>? ShortHandler { get; set; }

	public MeasurementCallback<int>? IntHandler { get; set; }

	public MeasurementCallback<long>? LongHandler { get; set; }

	public MeasurementCallback<float>? FloatHandler { get; set; }

	public MeasurementCallback<double>? DoubleHandler { get; set; }

	public MeasurementCallback<decimal>? DecimalHandler { get; set; }
}
