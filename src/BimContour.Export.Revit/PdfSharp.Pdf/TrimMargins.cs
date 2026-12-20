using System.Diagnostics;
using PdfSharp.Drawing;

namespace PdfSharp.Pdf;

[DebuggerDisplay("(Left={Left.Millimeter}mm, Right={Right.Millimeter}mm, Top={Top.Millimeter}mm, Bottom={Bottom.Millimeter}mm)")]
internal sealed class TrimMargins
{
	public XUnit All
	{
		set
		{
			Left = value;
			Right = value;
			Top = value;
			Bottom = value;
		}
	}

	public XUnit Left { get; set; }

	public XUnit Right { get; set; }

	public XUnit Top { get; set; }

	public XUnit Bottom { get; set; }

	public bool AreSet
	{
		get
		{
			if (Left.Value == 0.0 && Right.Value == 0.0 && Top.Value == 0.0)
			{
				return Bottom.Value != 0.0;
			}
			return true;
		}
	}
}
