namespace PdfSharp.Drawing;

internal sealed class XRadialGradientBrush : XGradientBrush
{
	internal XPoint _point1;

	internal XPoint _point2;

	internal XColor _color1;

	internal XColor _color2;

	internal double _innerRadius;

	internal double _outerRadius;

	internal XMatrix _matrix;

	public XMatrix Transform
	{
		get
		{
			return _matrix;
		}
		set
		{
			_matrix = value;
		}
	}

	public double InnerRadius
	{
		get
		{
			return _innerRadius;
		}
		set
		{
			_innerRadius = value;
		}
	}

	public double OuterRadius
	{
		get
		{
			return _outerRadius;
		}
		set
		{
			_outerRadius = value;
		}
	}

	public XRadialGradientBrush(XPoint point1, XPoint point2, double innerRadius, double outerRadius, XColor color1, XColor color2)
	{
		_point1 = point1;
		_point2 = point2;
		_innerRadius = innerRadius;
		_outerRadius = outerRadius;
		_color1 = color1;
		_color2 = color2;
	}

	public void TranslateTransform(double dx, double dy)
	{
		_matrix.TranslatePrepend(dx, dy);
	}

	public void TranslateTransform(double dx, double dy, XMatrixOrder order)
	{
		_matrix.Translate(dx, dy, order);
	}

	public void ScaleTransform(double sx, double sy)
	{
		_matrix.ScalePrepend(sx, sy);
	}

	public void ScaleTransform(double sx, double sy, XMatrixOrder order)
	{
		_matrix.Scale(sx, sy, order);
	}

	public void RotateTransform(double angle)
	{
		_matrix.RotatePrepend(angle);
	}

	public void RotateTransform(double angle, XMatrixOrder order)
	{
		_matrix.Rotate(angle, order);
	}

	public void MultiplyTransform(XMatrix matrix)
	{
		_matrix.Prepend(matrix);
	}

	public void MultiplyTransform(XMatrix matrix, XMatrixOrder order)
	{
		_matrix.Multiply(matrix, order);
	}

	public void ResetTransform()
	{
		_matrix = default;
	}
}
