namespace CommunityToolkit.Mvvm.Messaging.Messages;

internal class ValueChangedMessage<T>
{
	public T Value { get; }

	public ValueChangedMessage(T value)
	{
		Value = value;
	}
}
