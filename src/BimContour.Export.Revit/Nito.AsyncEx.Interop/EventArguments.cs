namespace Nito.AsyncEx.Interop;

internal struct EventArguments<TSender, TEventArgs>
{
	public TSender Sender { get; set; }

	public TEventArgs EventArgs { get; set; }
}
