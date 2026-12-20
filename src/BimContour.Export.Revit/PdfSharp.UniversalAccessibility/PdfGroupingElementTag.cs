using System;

namespace PdfSharp.UniversalAccessibility;

internal enum PdfGroupingElementTag
{
	Document = 0,
	Part = 1,
	Article = 2,
	[Obsolete("Use 'Article'.")]
	Art = Article,
	Section = 3,
	[Obsolete("Use 'Section'.")]
	Sect = Section,
	Division = 4,
	[Obsolete("Use 'Division'.")]
	Div = Division,
	BlockQuotation = 5,
	[Obsolete("Use 'BlockQuotation'.")]
	BlockQuote = BlockQuotation,
	Caption = 6,
	TableOfContents = 7,
	[Obsolete("Use 'TableOfContents'.")]
	TOC = TableOfContents,
	TableOfContentsItem = 8,
	[Obsolete("Use 'TableOfContentsItem'.")]
	TOCI = TableOfContentsItem,
	Index = 9,
	NonstructuralElement = 10,
	[Obsolete("Use 'NonstructuralElement'.")]
	NonStruct = NonstructuralElement,
	PrivateElement = 11,
	[Obsolete("Use 'PrivateElement'.")]
	Private = PrivateElement
}
