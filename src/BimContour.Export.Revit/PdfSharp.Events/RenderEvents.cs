namespace PdfSharp.Events;

internal class RenderEvents
{
	public event RenderTextEventHandler? RenderTextEvent;

	public void OnRenderTextEvent(object sender, RenderTextEventArgs args)
	{
		RenderTextEvent?.Invoke(sender, args);
	}
}
