using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf.Actions;

internal sealed class PdfEmbeddedGoToAction : PdfAction
{
	internal new class Keys : PdfAction.Keys
	{
		[KeyInfo(KeyType.FileSpecification | KeyType.Optional)]
		public const string F = "/F";

		[KeyInfo(KeyType.NameTree | KeyType.Required)]
		public const string D = "/D";

		[KeyInfo(KeyType.Boolean | KeyType.Optional)]
		public const string NewWindow = "/NewWindow";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional)]
		public const string T = "/T";
	}

	internal class TargetDictionary : PdfDictionary
	{
		internal class Keys : KeysBase
		{
			[KeyInfo(KeyType.Name | KeyType.Required)]
			public const string R = "/R";

			[KeyInfo(KeyType.ByteString | KeyType.Optional)]
			public const string N = "/N";

			[KeyInfo(KeyType.Dictionary | KeyType.Optional)]
			public const string T = "/T";
		}

		private TargetDictionary()
		{
		}

		public static TargetDictionary CreateTargetChild(string name)
		{
			TargetDictionary targetDictionary = new TargetDictionary();
			targetDictionary.Elements.SetName("/R", "/C");
			targetDictionary.Elements.SetString("/N", name);
			return targetDictionary;
		}

		public static TargetDictionary CreateTargetParent()
		{
			TargetDictionary targetDictionary = new TargetDictionary();
			targetDictionary.Elements.SetName("/R", "/P");
			return targetDictionary;
		}
	}

	private string? _documentPath;

	private string? _destinationPath;

	private bool? _newWindow;

	public const char Separator = '\\';

	public const string ParentString = "..";

	public PdfEmbeddedGoToAction()
	{
		Inititalize();
	}

	public PdfEmbeddedGoToAction(PdfDocument document)
		: base(document)
	{
		Inititalize();
	}

	public static PdfEmbeddedGoToAction CreatePdfEmbeddedGoToAction(string destinationPath, bool? newWindow = null)
	{
		return CreatePdfEmbeddedGoToAction(null, destinationPath, newWindow);
	}

	public static PdfEmbeddedGoToAction CreatePdfEmbeddedGoToAction(string? documentPath, string destinationPath, bool? newWindow = null)
	{
		return new PdfEmbeddedGoToAction
		{
			_documentPath = documentPath,
			_destinationPath = destinationPath,
			_newWindow = newWindow
		};
	}

	private void Inititalize()
	{
		Elements.SetName("/Type", "/Action");
		Elements.SetName("/S", "/GoToE");
	}

	internal override void WriteObject(PdfWriter writer)
	{
		if (!string.IsNullOrEmpty(_documentPath))
		{
			string value = EncodePath(_documentPath);
			Elements.SetString("/F", value);
		}
		ParseDestinationName();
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

	private void ParseDestinationName()
	{
		string[] array = _destinationPath?.Split('\\');
		DictionaryElements elements = Elements;
		for (int i = 0; i < array.Length - 1; i++)
		{
			string text = array[i];
			TargetDictionary targetDictionary = ((text == "..") ? TargetDictionary.CreateTargetParent() : TargetDictionary.CreateTargetChild(text));
			elements.SetObject("/T", targetDictionary);
			elements = targetDictionary.Elements;
		}
		string value = array[^1];
		Elements.SetString("/D", value);
	}
}
