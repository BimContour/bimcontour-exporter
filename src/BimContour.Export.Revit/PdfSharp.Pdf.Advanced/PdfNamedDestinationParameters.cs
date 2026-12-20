using PdfSharp.Drawing;
using PdfSharp.Pdf.Internal;

namespace PdfSharp.Pdf.Advanced;

internal class PdfNamedDestinationParameters
{
	private readonly string _parameters;

	private PdfNamedDestinationParameters(string parameters)
	{
		_parameters = parameters;
	}

	private static PdfNamedDestinationParameters CreateXYZ(double? left, double? top, double? zoom)
	{
		return new PdfNamedDestinationParameters(Format("/XYZ {0} {1} {2}", left, top, zoom));
	}

	public static PdfNamedDestinationParameters CreateUnchangedPosition()
	{
		return CreateXYZ(null, null, null);
	}

	public static PdfNamedDestinationParameters CreateVerticalPosition(double? top, double? zoom = null)
	{
		return CreateXYZ(null, top, zoom);
	}

	public static PdfNamedDestinationParameters CreatePosition(double? left, double? top, double? zoom = null)
	{
		return CreateXYZ(left, top, zoom);
	}

	public static PdfNamedDestinationParameters CreatePosition(XPoint position, double? zoom = null)
	{
		return CreateXYZ(position.X, position.Y, zoom);
	}

	public static PdfNamedDestinationParameters CreateFit()
	{
		return new PdfNamedDestinationParameters("/Fit");
	}

	public static PdfNamedDestinationParameters CreateFitHorizontally(double? top)
	{
		return new PdfNamedDestinationParameters(Format("/FitH {0}", top));
	}

	public static PdfNamedDestinationParameters CreateFitVertically(double? left)
	{
		return new PdfNamedDestinationParameters(Format("/FitV {0}", left));
	}

	public static PdfNamedDestinationParameters CreateFitRectangle(double left, double top, double right, double bottom)
	{
		return new PdfNamedDestinationParameters(Format("/FitR {0} {1} {2} {3}", left, bottom, right, top));
	}

	public static PdfNamedDestinationParameters CreateFitRectangle(XRect rect)
	{
		return CreateFitRectangle(rect.Left, rect.Top, rect.Right, rect.Bottom);
	}

	public static PdfNamedDestinationParameters CreateFitRectangle(XPoint point1, XPoint point2)
	{
		return CreateFitRectangle(new XRect(point1, point2));
	}

	public static PdfNamedDestinationParameters CreateFitBoundingBox()
	{
		return new PdfNamedDestinationParameters("/FitB");
	}

	public static PdfNamedDestinationParameters CreateFitBoundingBoxHorizontally(double? top)
	{
		return new PdfNamedDestinationParameters(Format("/FitBH {0}", top));
	}

	public static PdfNamedDestinationParameters CreateFitBoundingBoxVertically(double? left)
	{
		return new PdfNamedDestinationParameters(Format("/FitBV {0}", left));
	}

	private static string Format(string format, params double?[] values)
	{
		int num = values.Length;
		object[] array = new object[num];
		for (int i = 0; i < num; i++)
		{
			int num2 = i;
			double? num3 = values[i];
			array[num2] = (num3.HasValue ? ((object)num3.GetValueOrDefault()) : "null");
		}
		return PdfEncoders.Format(format, array);
	}

	public override string ToString()
	{
		return _parameters;
	}
}
