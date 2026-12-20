namespace PdfSharp.Charting;

internal class DocumentObject
{
	public DocumentObject? Parent { get; internal set; }

	public DocumentObject()
	{
	}

	public DocumentObject(DocumentObject parent)
	{
		Parent = parent;
	}

	public object Clone()
	{
		return DeepCopy();
	}

	protected virtual object DeepCopy()
	{
		DocumentObject documentObject = (DocumentObject)MemberwiseClone();
		documentObject.Parent = null;
		return documentObject;
	}
}
