using System;

namespace PdfSharp.UniversalAccessibility;

internal enum PdfInlineLevelElementTag
{
	Span = 0,
	Quotation = 1,
	[Obsolete("Use 'Quotation'.")]
	Quote = Quotation,
	Note = 2,
	Reference = 3,
	BibliographyEntry = 4,
	[Obsolete("Use 'BibliographyEntry'.")]
	BibEntry = BibliographyEntry,
	Code = 5,
	Link = 6,
	Annotation = 7,
	[Obsolete("Use 'Annotation'.")]
	Annot = Annotation,
	Ruby = 8,
	Warichu = 9
}
