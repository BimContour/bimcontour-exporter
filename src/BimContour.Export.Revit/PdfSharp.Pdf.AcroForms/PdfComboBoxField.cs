using System;

namespace PdfSharp.Pdf.AcroForms;

internal sealed class PdfComboBoxField : PdfChoiceField
{
	public new class Keys : PdfAcroField.Keys
	{
		private static DictionaryMeta? _meta;

		internal static DictionaryMeta Meta => _meta ?? (_meta = KeysBase.CreateMeta(typeof(Keys)));
	}

	public int SelectedIndex
	{
		get
		{
			string value = Elements.GetString("/V");
			return IndexInOptArray(value);
		}
		set
		{
			if (value != -1)
			{
				string value2 = ValueInOptArray(value);
				Elements.SetString("/V", value2);
				Elements.SetInteger("/I", value);
			}
		}
	}

	public override PdfItem? Value
	{
		get
		{
			return Elements["/V"];
		}
		set
		{
			if (ReadOnly)
			{
				throw new InvalidOperationException("The field is read only.");
			}
			if ((value is PdfString || value is PdfName) ? true : false)
			{
				Elements["/V"] = value;
				SelectedIndex = SelectedIndex;
				if (SelectedIndex == -1)
				{
					try
					{
						((PdfArray)((PdfItem[])Elements.Values)[2]).Elements.Add(Value);
						SelectedIndex = SelectedIndex;
						return;
					}
					catch
					{
						return;
					}
				}
				return;
			}
			throw new NotImplementedException("Values other than string cannot be set.");
		}
	}

	internal override DictionaryMeta Meta => Keys.Meta;

	internal PdfComboBoxField(PdfDocument document)
		: base(document)
	{
	}

	internal PdfComboBoxField(PdfDictionary dict)
		: base(dict)
	{
	}
}
