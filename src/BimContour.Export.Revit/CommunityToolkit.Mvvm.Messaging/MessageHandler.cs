namespace CommunityToolkit.Mvvm.Messaging;

internal delegate void MessageHandler<in TRecipient, in TMessage>(TRecipient recipient, TMessage message) where TRecipient : class where TMessage : class;
