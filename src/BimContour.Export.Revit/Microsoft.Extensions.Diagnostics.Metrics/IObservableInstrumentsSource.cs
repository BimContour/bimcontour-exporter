namespace Microsoft.Extensions.Diagnostics.Metrics;

internal interface IObservableInstrumentsSource
{
	void RecordObservableInstruments();
}
