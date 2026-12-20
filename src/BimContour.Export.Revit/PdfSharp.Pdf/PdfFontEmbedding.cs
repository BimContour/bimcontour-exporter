using System;

namespace PdfSharp.Pdf;

internal enum PdfFontEmbedding
{
	TryComputeSubset = 0,
	[Obsolete("Renamed to TryComputeSubset.")]
	Automatic = TryComputeSubset,
	EmbedCompleteFontFile = 1,
	[Obsolete("Renamed to EmbedCompleteFontFile.")]
	Always = EmbedCompleteFontFile,
	[Obsolete("Fonts must always be embedded. Treated as Automatic.")]
	None = TryComputeSubset,
	[Obsolete("Treated as Automatic.")]
	Default = TryComputeSubset
}
