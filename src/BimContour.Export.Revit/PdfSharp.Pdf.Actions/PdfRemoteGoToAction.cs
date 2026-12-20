using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf.Actions;

internal sealed class PdfRemoteGoToAction : PdfAction
{
	internal new class Keys : PdfAction.Keys
	{
		[KeyInfo(KeyType.NumberTree | KeyType.Required)]
		public const string F = "/F";

		[KeyInfo(KeyType.NameTree | KeyType.Required)]
		public const string D = "/D";

		[KeyInfo("1.2", KeyType.Boolean | KeyType.Optional)]
		public const string NewWindow = "/NewWindow";
	}

	private string _documentPath;

	private string _destinationName;

	private bool? _newWindow;

	public PdfRemoteGoToAction()
	{
		Inititalize();
	}

	public PdfRemoteGoToAction(PdfDocument document)
		: base(document)
	{
		Inititalize();
	}

	public static PdfRemoteGoToAction CreateRemoteGoToAction(string documentPath, string destinationName, bool? newWindow = null)
	{
		return new PdfRemoteGoToAction
		{
			_documentPath = documentPath,
			_destinationName = destinationName,
			_newWindow = newWindow
		};
	}

	private void Inititalize()
	{
		Elements.SetName("/Type", "/Action");
		Elements.SetName("/S", "/GoToR");
	}

	internal override void WriteObject(PdfWriter writer)
	{
		string value = EncodePath(_documentPath);
		Elements.SetString("/F", value);
		Elements.SetString("/D", _destinationName);
		if (_newWindow.HasValue)
		{
			Elements.SetBoolean("/NewWindow", _newWindow.Value);
		}
		base.WriteObject(writer);
	}

	private string EncodePath(string path)
	{
		return path.Replace("\\", "/");
	}
}
