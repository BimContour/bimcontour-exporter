using System.Runtime.CompilerServices;

namespace CommunityToolkit.Mvvm.Messaging.Internals;

internal abstract class MessageHandlerDispatcher
{
	public sealed class For<TRecipient, TMessage> : MessageHandlerDispatcher where TRecipient : class where TMessage : class
	{
		private readonly MessageHandler<TRecipient, TMessage> handler;

		public For(MessageHandler<TRecipient, TMessage> handler)
		{
			this.handler = handler;
		}

		public override void Invoke(object recipient, object message)
		{
			handler(Unsafe.As<TRecipient>(recipient), Unsafe.As<TMessage>(message));
		}
	}

	public abstract void Invoke(object recipient, object message);
}
