using System;
using System.Text;

namespace PdfSharp.Pdf;

internal sealed class PdfMetadata : PdfDictionary
{
	internal class Keys : KeysBase
	{
		[KeyInfo(KeyType.Name | KeyType.Optional, FixedValue = "Metadata")]
		public const string Type = "/Type";

		[KeyInfo(KeyType.Name | KeyType.Optional, FixedValue = "XML")]
		public const string Subtype = "/Subtype";
	}

	public PdfMetadata()
	{
		Elements.SetName("/Type", "/Metadata");
		Elements.SetName("/Subtype", "/XML");
		SetupStream();
	}

	public PdfMetadata(PdfDocument document)
		: base(document)
	{
		document.Internals.AddObject(this);
		Elements.SetName("/Type", "/Metadata");
		Elements.SetName("/Subtype", "/XML");
		SetupStream();
	}

	private void SetupStream()
	{
		string text = GenerateXmp();
		int num = text.IndexOf("begin=\"", StringComparison.Ordinal) + "begin=\"".Length;
		string text2 = text.Substring(0, num);
		string text3 = text;
		int num2 = num + 3;
		text = text2 + "xxx" + text3.Substring(num2, text3.Length - num2);
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		bytes[num++] = 239;
		bytes[num++] = 187;
		bytes[num] = 191;
		CreateStream(bytes);
	}

	private string GenerateXmp()
	{
		string text = Guid.NewGuid().ToString();
		string text2 = Guid.NewGuid().ToString();
		string text3 = _document.Info.CreationDate.ToString("o");
		string text4 = _document.Info.CreationDate.ToString("o");
		string author = _document.Info.Author;
		string creator = _document.Info.Creator;
		string producer = _document.Info.Producer;
		string title = _document.Info.Title;
		string subject = _document.Info.Subject;
		string keywords = _document.Info.Keywords;
		return "<?xpacket begin=\"ï»¿\" id=\"W5M0MpCehiHzreSzNTczkc9d\"?>\r\n  <x:xmpmeta xmlns:x=\"adobe:ns:meta/\" x:xmptk=\"3.1-701\">\r\n    <rdf:RDF xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\">\r\n      <rdf:Description rdf:about=\"\" xmlns:pdf=\"http://ns.adobe.com/pdf/1.3/\">\r\n        <pdf:Producer>" + producer + "</pdf:Producer><pdf:Keywords>" + keywords + "</pdf:Keywords>\r\n      </rdf:Description>\r\n      <rdf:Description rdf:about=\"\" xmlns:dc=\"http://purl.org/dc/elements/1.1/\">\r\n        <dc:title><rdf:Alt><rdf:li xml:lang=\"x-default\">" + title + "</rdf:li></rdf:Alt></dc:title>\r\n        <dc:creator><rdf:Seq><rdf:li>" + author + "</rdf:li></rdf:Seq></dc:creator>\r\n        <dc:description><rdf:Alt><rdf:li xml:lang=\"x-default\">" + subject + "</rdf:li></rdf:Alt></dc:description>\r\n      </rdf:Description>\r\n      <rdf:Description rdf:about=\"\" xmlns:xmp=\"http://ns.adobe.com/xap/1.0/\">\r\n        <xmp:CreatorTool>" + creator + "</xmp:CreatorTool>\r\n        <xmp:CreateDate>" + text3 + "</xmp:CreateDate>\r\n        <xmp:ModifyDate>" + text4 + "</xmp:ModifyDate>\r\n      </rdf:Description>\r\n      <rdf:Description rdf:about=\"\" xmlns:xmpMM=\"http://ns.adobe.com/xap/1.0/mm/\">\r\n        <xmpMM:DocumentID>uuid:" + text2 + "</xmpMM:DocumentID>\r\n        <xmpMM:InstanceID>uuid:" + text + "</xmpMM:InstanceID>\r\n      </rdf:Description>\r\n    </rdf:RDF>\r\n  </x:xmpmeta>\r\n<?xpacket end=\"w\"?>";
	}

	private void Foo()
	{
		string text = Guid.NewGuid().ToString();
		string text2 = Guid.NewGuid().ToString();
		string text3 = _document.Info.CreationDate.ToString("o");
		string text4 = _document.Info.CreationDate.ToString("o");
		string author = _document.Info.Author;
		string creator = _document.Info.Creator;
		string producer = _document.Info.Producer;
		string title = _document.Info.Title;
		string subject = _document.Info.Subject;
		_ = "<?xpacket begin=\"ï»¿\" id=\"W5M0MpCehiHzreSzNTczkc9d\"?>\r\n  <x:xmpmeta xmlns:x=\"adobe:ns:meta/\" x:xmptk=\"3.1-701\">\r\n    <rdf:RDF xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\">\r\n\r\n      <rdf:Description rdf:about=\"\"  xmlns:pdf=\"http://ns.adobe.com/pdf/1.3/\">\r\n        <pdf:Producer>" + producer + "</pdf:Producer>\r\n        <pdf:Keywords>Tag1 Tag 2 Tag3</pdf:Keywords>\r\n      </rdf:Description>\r\n\r\n      <rdf:Description rdf:about=\"\"  xmlns:dc=\"http://purl.org/dc/elements/1.1/\">\r\n        <dc:title>\r\n          <rdf:Alt>\r\n            <rdf:li xml:lang=\"x-default\">" + title + "</rdf:li>\r\n          </rdf:Alt>\r\n        </dc:title>\r\n        <dc:creator>\r\n        <rdf:Seq>\r\n          <rdf:li>" + author + "</rdf:li>\r\n        </rdf:Seq>\r\n        </dc:creator>\r\n        <dc:description>\r\n          <rdf:Alt>\r\n            <rdf:li xml:lang=\"x-default\">" + subject + "</rdf:li>\r\n          </rdf:Alt>\r\n        </dc:description>\r\n      </rdf:Description>\r\n\r\n      <rdf:Description rdf:about=\"\"  xmlns:xmp=\"http://ns.adobe.com/xap/1.0/\">\r\n        <xmp:CreatorTool>" + creator + "</xmp:CreatorTool>\r\n        <xmp:CreateDate>" + text3 + "</xmp:CreateDate>\r\n        <xmp:ModifyDate>" + text4 + "</xmp:ModifyDate>\r\n      </rdf:Description>\r\n\r\n      <rdf:Description rdf:about=\"\"  xmlns:xmpMM=\"http://ns.adobe.com/xap/1.0/mm/\">\r\n        <xmpMM:DocumentID>uuid:" + text + "</xmpMM:DocumentID>\r\n        <xmpMM:InstanceID>uuid:" + text2 + "</xmpMM:InstanceID>\r\n      </rdf:Description>\r\n\r\n    </rdf:RDF>\r\n  </x:xmpmeta>\r\n<?xpacket end=\"w\"?>";
	}
}
