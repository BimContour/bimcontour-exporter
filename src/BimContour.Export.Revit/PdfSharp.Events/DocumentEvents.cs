namespace PdfSharp.Events;

internal class DocumentEvents
{
	public event PageAddedOrRemovedEventHandler? PageAdded;

	public event PageAddedOrRemovedEventHandler? PageRemoved;

	public event PageGraphicsEventHandler? PageGraphicsCreated;

	public event PageGraphicsEventHandler? PageGraphicsAction;

	public void OnPageAdded(object sender, PageEventArgs args)
	{
		PageAdded?.Invoke(sender, args);
	}

	public void OnPageRemoved(object sender, PageEventArgs args)
	{
		PageRemoved?.Invoke(sender, args);
	}

	public void OnPageGraphicsCreated(object sender, PageGraphicsEventArgs args)
	{
		PageGraphicsCreated?.Invoke(sender, args);
	}

	public void OnPageGraphicsAction(object sender, PageGraphicsEventArgs args)
	{
		PageGraphicsAction?.Invoke(sender, args);
	}
}
