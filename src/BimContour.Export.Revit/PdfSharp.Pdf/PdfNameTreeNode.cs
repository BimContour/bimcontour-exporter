using System.Diagnostics;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf;

[DebuggerDisplay("({DebuggerDisplay})")]
internal sealed class PdfNameTreeNode : PdfDictionary
{
	internal sealed class Keys : KeysBase
	{
		[KeyInfo(KeyType.Array)]
		public const string Kids = "/Kids";

		[KeyInfo(KeyType.Array)]
		public const string Names = "/Names";

		[KeyInfo(KeyType.Array)]
		public const string Limits = "/Limits";

		private static DictionaryMeta? _meta;

		public static DictionaryMeta Meta => _meta ?? (_meta = KeysBase.CreateMeta(typeof(Keys)));
	}

	private bool _isRoot;

	private bool _updateRequired;

	public bool IsRoot
	{
		get
		{
			return _isRoot;
		}
		private set
		{
			_isRoot = value;
		}
	}

	public int KidsCount => Elements.GetArray("/Kids")?.Elements.Count ?? 0;

	public int NamesCount
	{
		get
		{
			PdfArray array = Elements.GetArray("/Names");
			if (array == null)
			{
				return 0;
			}
			return array.Elements.Count / 2;
		}
	}

	public string LeastKey => "todo";

	public string GreatestKey => "todo";

	internal override DictionaryMeta Meta => Keys.Meta;

	private string DebuggerDisplay => $"root:{_isRoot}";

	public PdfNameTreeNode()
	{
	}

	public PdfNameTreeNode(bool isRoot)
	{
		IsRoot = isRoot;
	}

	public void AddKid(PdfNameTreeNode kidNode)
	{
		PdfArray pdfArray = Elements.GetArray("/Kids");
		if (pdfArray == null)
		{
			pdfArray = new PdfArray();
			Elements.SetObject("/Kids", pdfArray);
		}
		pdfArray.Elements.Add(kidNode);
		_updateRequired = true;
	}

	public void AddName(string key, PdfItem value)
	{
		PdfArray pdfArray = Elements.GetArray("/Names");
		if (pdfArray == null)
		{
			pdfArray = new PdfArray();
			Elements.SetObject("/Names", pdfArray);
		}
		int i;
		for (i = 0; i < pdfArray.Elements.Count && string.CompareOrdinal(pdfArray.Elements.GetString(i), key) < 0; i += 2)
		{
		}
		pdfArray.Elements.Insert(i, new PdfString(key));
		pdfArray.Elements.Insert(i + 1, value);
		_updateRequired = true;
	}

	private void UpdateLimits()
	{
		if (_updateRequired)
		{
			_updateRequired = false;
		}
	}

	internal override void PrepareForSave()
	{
		UpdateLimits();
		base.PrepareForSave();
	}

	internal override void WriteObject(PdfWriter writer)
	{
		base.WriteObject(writer);
	}
}
