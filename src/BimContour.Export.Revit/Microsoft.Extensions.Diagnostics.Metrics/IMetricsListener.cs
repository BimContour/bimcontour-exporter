using System.Diagnostics.Metrics;

namespace Microsoft.Extensions.Diagnostics.Metrics;

internal interface IMetricsListener
{
	string Name { get; }

	void Initialize(IObservableInstrumentsSource source);

	bool InstrumentPublished(Instrument instrument, out object? userState);

	void MeasurementsCompleted(Instrument instrument, object? userState);

	MeasurementHandlers GetMeasurementHandlers();
}
