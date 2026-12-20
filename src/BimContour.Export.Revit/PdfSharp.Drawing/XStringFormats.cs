namespace PdfSharp.Drawing;

internal static class XStringFormats
{
	public static XStringFormat Default => BaseLineLeft;

	public static XStringFormat BaseLineLeft => new XStringFormat
	{
		Alignment = XStringAlignment.Near,
		LineAlignment = XLineAlignment.BaseLine
	};

	public static XStringFormat TopLeft => new XStringFormat
	{
		Alignment = XStringAlignment.Near,
		LineAlignment = XLineAlignment.Near
	};

	public static XStringFormat CenterLeft => new XStringFormat
	{
		Alignment = XStringAlignment.Near,
		LineAlignment = XLineAlignment.Center
	};

	public static XStringFormat BottomLeft => new XStringFormat
	{
		Alignment = XStringAlignment.Near,
		LineAlignment = XLineAlignment.Far
	};

	public static XStringFormat BaseLineCenter => new XStringFormat
	{
		Alignment = XStringAlignment.Center,
		LineAlignment = XLineAlignment.BaseLine
	};

	public static XStringFormat TopCenter => new XStringFormat
	{
		Alignment = XStringAlignment.Center,
		LineAlignment = XLineAlignment.Near
	};

	public static XStringFormat Center => new XStringFormat
	{
		Alignment = XStringAlignment.Center,
		LineAlignment = XLineAlignment.Center
	};

	public static XStringFormat BottomCenter => new XStringFormat
	{
		Alignment = XStringAlignment.Center,
		LineAlignment = XLineAlignment.Far
	};

	public static XStringFormat BaseLineRight => new XStringFormat
	{
		Alignment = XStringAlignment.Far,
		LineAlignment = XLineAlignment.BaseLine
	};

	public static XStringFormat TopRight => new XStringFormat
	{
		Alignment = XStringAlignment.Far,
		LineAlignment = XLineAlignment.Near
	};

	public static XStringFormat CenterRight => new XStringFormat
	{
		Alignment = XStringAlignment.Far,
		LineAlignment = XLineAlignment.Center
	};

	public static XStringFormat BottomRight => new XStringFormat
	{
		Alignment = XStringAlignment.Far,
		LineAlignment = XLineAlignment.Far
	};
}
