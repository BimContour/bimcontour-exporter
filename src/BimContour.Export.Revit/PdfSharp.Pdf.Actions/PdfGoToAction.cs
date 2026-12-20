using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf.Actions;

internal sealed class PdfGoToAction : PdfAction
{
	internal new class Keys : PdfAction.Keys
	{
		[KeyInfo(KeyType.NameTree | KeyType.Required)]
		public const string D = "/D";
	}

	private string _destinationName;

	public PdfGoToAction()
	{
		Inititalize();
	}

	public PdfGoToAction(PdfDocument document)
		: base(document)
	{
		Inititalize();
	}

	public static PdfGoToAction CreateGoToAction(string destinationName)
	{
		return new PdfGoToAction
		{
			_destinationName = destinationName
		};
	}

	private void Inititalize()
	{
		Elements.SetName("/Type", "/Action");
		Elements.SetName("/S", "/GoTo");
	}

	internal override void WriteObject(PdfWriter writer)
	{
		Elements.SetString("/D", _destinationName);
		base.WriteObject(writer);
	}
}
