namespace CommunityToolkit.Mvvm.Messaging;

internal interface IRecipient<in TMessage> where TMessage : class
{
	void Receive(TMessage message);
}
