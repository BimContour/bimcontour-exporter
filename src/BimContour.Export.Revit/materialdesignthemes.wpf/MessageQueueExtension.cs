using System;
using System.Windows.Markup;

namespace MaterialDesignThemes.Wpf;

[MarkupExtensionReturnType(typeof(SnackbarMessageQueue))]
internal class MessageQueueExtension : MarkupExtension
{
	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return new SnackbarMessageQueue();
	}
}
