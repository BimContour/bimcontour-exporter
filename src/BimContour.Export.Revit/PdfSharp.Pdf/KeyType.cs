using System;

namespace PdfSharp.Pdf;

[Flags]
internal enum KeyType
{
	Name = 1,
	String = 2,
	Boolean = Name | String,
	Integer = 4,
	Real = Name | Integer,
	Date = String | Integer,
	Rectangle = Boolean | Integer,
	Array = 8,
	Dictionary = Name | Array,
	Stream = String | Array,
	NumberTree = Boolean | Array,
	Function = Integer | Array,
	TextString = Real | Array,
	ByteString = Date | Array,
	NameTree = Rectangle | Array,
	FileSpecification = 0x10,
	NameOrArray = 0x100,
	NameOrDictionary = 0x200,
	ArrayOrDictionary = NameOrArray | NameOrDictionary,
	StreamOrArray = 0x400,
	StreamOrName = NameOrArray | StreamOrArray,
	ArrayOrNameOrString = NameOrDictionary | StreamOrArray,
	FunctionOrName = ArrayOrDictionary | StreamOrArray,
	Various = 0x800,
	TypeMask = 0xFFF,
	Optional = 0x1000,
	Required = 0x2000,
	Inheritable = 0x4000,
	MustBeIndirect = 0x10000,
	MustNotBeIndirect = 0x20000
}
