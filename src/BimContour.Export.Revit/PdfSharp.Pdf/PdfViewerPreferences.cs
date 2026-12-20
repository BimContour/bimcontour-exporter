namespace PdfSharp.Pdf;

internal sealed class PdfViewerPreferences : PdfDictionary
{
	internal sealed class Keys : KeysBase
	{
		[KeyInfo(KeyType.Boolean | KeyType.Optional)]
		public const string HideToolbar = "/HideToolbar";

		[KeyInfo(KeyType.Boolean | KeyType.Optional)]
		public const string HideMenubar = "/HideMenubar";

		[KeyInfo(KeyType.Boolean | KeyType.Optional)]
		public const string HideWindowUI = "/HideWindowUI";

		[KeyInfo(KeyType.Boolean | KeyType.Optional)]
		public const string FitWindow = "/FitWindow";

		[KeyInfo(KeyType.Boolean | KeyType.Optional)]
		public const string CenterWindow = "/CenterWindow";

		[KeyInfo(KeyType.Boolean | KeyType.Optional)]
		public const string DisplayDocTitle = "/DisplayDocTitle";

		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string NonFullScreenPageMode = "/NonFullScreenPageMode";

		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string Direction = "/Direction";

		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string ViewArea = "/ViewArea";

		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string ViewClip = "/ViewClip";

		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string PrintArea = "/PrintArea";

		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string PrintClip = "/PrintClip";

		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string PrintScaling = "/PrintScaling";

		private static DictionaryMeta? _meta;

		public static DictionaryMeta Meta => _meta ?? (_meta = KeysBase.CreateMeta(typeof(Keys)));
	}

	public bool HideToolbar
	{
		get
		{
			return Elements.GetBoolean("/HideToolbar");
		}
		set
		{
			Elements.SetBoolean("/HideToolbar", value);
		}
	}

	public bool HideMenubar
	{
		get
		{
			return Elements.GetBoolean("/HideMenubar");
		}
		set
		{
			Elements.SetBoolean("/HideMenubar", value);
		}
	}

	public bool HideWindowUI
	{
		get
		{
			return Elements.GetBoolean("/HideWindowUI");
		}
		set
		{
			Elements.SetBoolean("/HideWindowUI", value);
		}
	}

	public bool FitWindow
	{
		get
		{
			return Elements.GetBoolean("/FitWindow");
		}
		set
		{
			Elements.SetBoolean("/FitWindow", value);
		}
	}

	public bool CenterWindow
	{
		get
		{
			return Elements.GetBoolean("/CenterWindow");
		}
		set
		{
			Elements.SetBoolean("/CenterWindow", value);
		}
	}

	public bool DisplayDocTitle
	{
		get
		{
			return Elements.GetBoolean("/DisplayDocTitle");
		}
		set
		{
			Elements.SetBoolean("/DisplayDocTitle", value);
		}
	}

	public PdfReadingDirection? Direction
	{
		get
		{
			string name = Elements.GetName("/Direction");
			if (!(name == "L2R"))
			{
				if (name == "R2L")
				{
					return PdfReadingDirection.RightToLeft;
				}
				return null;
			}
			return PdfReadingDirection.LeftToRight;
		}
		set
		{
			if (value.HasValue)
			{
				if (value.Value == PdfReadingDirection.RightToLeft)
				{
					Elements.SetName("/Direction", "R2L");
				}
				else
				{
					Elements.SetName("/Direction", "L2R");
				}
			}
			else
			{
				Elements.Remove("/Direction");
			}
		}
	}

	internal override DictionaryMeta Meta => Keys.Meta;

	internal PdfViewerPreferences(PdfDocument document)
		: base(document)
	{
	}
}
