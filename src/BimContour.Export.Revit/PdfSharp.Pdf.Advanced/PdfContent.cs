using System;
using PdfSharp.Drawing.Pdf;
using PdfSharp.Pdf.Filters;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf.Advanced;

internal sealed class PdfContent : PdfDictionary
{
	internal sealed class Keys : PdfStream.Keys
	{
		private static DictionaryMeta? _meta;

		public static DictionaryMeta Meta => _meta ?? (_meta = KeysBase.CreateMeta(typeof(Keys)));
	}

	internal XGraphicsPdfRenderer? _pdfRenderer;

	public bool Compressed
	{
		set
		{
			if (value && Elements["/Filter"] == null && Stream != null)
			{
				byte[] value2 = Filtering.FlateDecode.Encode(Stream.Value, _document.Options.FlateEncodeMode);
				Stream.Value = value2;
				Elements.SetInteger("/Length", Stream.Length);
				Elements.SetName("/Filter", "/FlateDecode");
			}
		}
	}

	internal override DictionaryMeta Meta => Keys.Meta;

	public PdfContent(PdfDocument document)
		: base(document)
	{
	}

	internal PdfContent(PdfPage page)
		: base(page?.Owner)
	{
	}

	public PdfContent(PdfDictionary dict)
		: base(dict)
	{
		Decode();
	}

	private void Decode()
	{
		PdfStream stream = Stream;
		if (stream == null || stream.Value == null)
		{
			return;
		}
		PdfItem pdfItem = Elements["/Filter"];
		if (pdfItem != null)
		{
			PdfItem decodeParms = Elements["/DecodeParms"];
			byte[] array = Filtering.Decode(Stream.Value, pdfItem, decodeParms);
			if (array != null)
			{
				Stream.Value = array;
				Elements.Remove("/Filter");
				Elements.SetInteger("/Length", Stream.Length);
			}
		}
	}

	internal void PreserveGraphicsState()
	{
		if (Stream == null)
		{
			return;
		}
		byte[] value = Stream.Value;
		if (value != null)
		{
			int num = value.Length;
			if (num > 1 && (value[0] != 113 || value[1] != 10))
			{
				byte[] array = new byte[num + 2 + 3];
				array[0] = 113;
				array[1] = 10;
				Array.Copy(value, 0, array, 2, num);
				array[num + 2] = 32;
				array[num + 3] = 81;
				array[num + 4] = 10;
				Stream.Value = array;
				Elements.SetInteger("/Length", Stream.Length);
			}
		}
	}

	internal override void WriteObject(PdfWriter writer)
	{
		if (_pdfRenderer != null)
		{
			_pdfRenderer.Close();
		}
		if (Stream != null)
		{
			if (Owner.Options.CompressContentStreams && Elements.GetName("/Filter").Length == 0)
			{
				Stream.Value = Filtering.FlateDecode.Encode(Stream.Value, _document.Options.FlateEncodeMode);
				Elements.SetName("/Filter", "/FlateDecode");
			}
			Elements.SetInteger("/Length", Stream.Length);
		}
		base.WriteObject(writer);
	}
}
