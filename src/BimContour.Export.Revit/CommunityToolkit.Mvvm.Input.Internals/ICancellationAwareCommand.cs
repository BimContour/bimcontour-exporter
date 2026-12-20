namespace CommunityToolkit.Mvvm.Input.Internals;

internal interface ICancellationAwareCommand
{
	bool IsCancellationSupported { get; }
}
