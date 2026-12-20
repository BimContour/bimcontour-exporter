using System;

namespace PdfSharp.UniversalAccessibility;

internal enum PdfBlockLevelElementTag
{
	[Obsolete("Use 'Paragraph'.")]
	P = 0,
	Paragraph = P,
	[Obsolete("Use 'Heading'.")]
	H = 1,
	Heading = H,
	[Obsolete("Use 'Heading1'.")]
	H1 = 2,
	[Obsolete("Use 'Heading2'.")]
	H2 = 3,
	[Obsolete("Use 'Heading3'.")]
	H3 = 4,
	[Obsolete("Use 'Heading4'.")]
	H4 = 5,
	[Obsolete("Use 'Heading5'.")]
	H5 = 6,
	[Obsolete("Use 'Heading6'.")]
	H6 = 7,
	Heading1 = H1,
	Heading2 = H2,
	Heading3 = H3,
	Heading4 = H4,
	Heading5 = H5,
	Heading6 = H6,
	[Obsolete("Use 'List'.")]
	L = 8,
	List = L,
	[Obsolete("Use 'Label'.")]
	Lbl = 9,
	Label = Lbl,
	[Obsolete("Use 'ListItem'.")]
	LI = 10,
	ListItem = LI,
	[Obsolete("Use 'ListBody'.")]
	LBody = 11,
	ListBody = LBody,
	Table = 12,
	[Obsolete("Use 'TableRow'.")]
	TR = 13,
	TableRow = TR,
	[Obsolete("Use 'TableHeaderCell'.")]
	TH = 14,
	TableHeaderCell = TH,
	[Obsolete("Use 'TableDataCell'.")]
	TD = 15,
	TableDataCell = TD,
	[Obsolete("Use 'TableHeadRowGroup'.")]
	THead = 16,
	TableHeadRowGroup = THead,
	[Obsolete("Use 'TableBodyRowGroup'.")]
	TBody = 17,
	TableBodyRowGroup = TBody,
	[Obsolete("Use 'TableFooterRowGroup'.")]
	TFoot = 18,
	TableFooterRowGroup = TFoot
}
