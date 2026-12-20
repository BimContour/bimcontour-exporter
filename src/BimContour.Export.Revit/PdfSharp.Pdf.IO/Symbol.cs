namespace PdfSharp.Pdf.IO;

internal enum Symbol
{
	None,
	Comment,
	Null,
	Integer,
	LongInteger,
	Real,
	Boolean,
	String,
	HexString,
	UnicodeString,
	UnicodeHexString,
	Name,
	Keyword,
	BeginStream,
	EndStream,
	BeginArray,
	EndArray,
	BeginDictionary,
	EndDictionary,
	Obj,
	EndObj,
	R,
	XRef,
	Trailer,
	StartXRef,
	Eof,
	ObjRef
}
