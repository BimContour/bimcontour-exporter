using System.Diagnostics;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf;

[DebuggerDisplay("({DebuggerDisplay})")]
internal sealed class PdfNumberTreeNode : PdfDictionary
{
	internal sealed class Keys : KeysBase
	{
		[KeyInfo(KeyType.Array)]
		public const string Kids = "/Kids";

		[KeyInfo(KeyType.Array)]
		public const string Nums = "/Nums";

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

	public int NumsCount
	{
		get
		{
			PdfArray array = Elements.GetArray("/Nums");
			if (array == null)
			{
				return 0;
			}
			return array.Elements.Count / 2;
		}
	}

	public string LeastKey => "todo";

	public string GreatestKey => "todo";

	public PdfNumberTreeNode()
	{
	}

	public PdfNumberTreeNode(bool isRoot)
	{
		IsRoot = isRoot;
	}

	public void AddKid(PdfNumberTreeNode kidNode)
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

	public void AddNumber(int key, PdfObject value)
	{
		PdfArray pdfArray = Elements.GetArray("/Nums");
		if (pdfArray == null)
		{
			pdfArray = new PdfArray();
			Elements.SetObject("/Nums", pdfArray);
		}
		pdfArray.Elements.Add(new PdfInteger(key));
		pdfArray.Elements.Add(value);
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
