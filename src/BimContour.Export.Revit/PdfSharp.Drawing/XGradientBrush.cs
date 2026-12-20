namespace PdfSharp.Drawing;

internal abstract class XGradientBrush : XBrush
{
	internal bool _extendLeft;

	internal bool _extendRight;

	public bool ExtendLeft
	{
		get
		{
			return _extendLeft;
		}
		set
		{
			_extendLeft = value;
		}
	}

	public bool ExtendRight
	{
		get
		{
			return _extendRight;
		}
		set
		{
			_extendRight = value;
		}
	}
}
