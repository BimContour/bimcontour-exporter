using System;
using System.Globalization;
using System.Text;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.Internal;

namespace PdfSharp.Drawing.Pdf;

internal sealed class PdfGraphicsState(XGraphicsPdfRenderer renderer) : ICloneable
{
	internal int Level;

	internal InternalGraphicsState InternalState;

	private double _realizedLineWith = -1.0;

	private int _realizedLineCap = -1;

	private int _realizedLineJoin = -1;

	private double _realizedMiterLimit = -1.0;

	private XDashStyle _realizedDashStyle = (XDashStyle)(-1);

	private string _realizedDashPattern;

	private XColor _realizedStrokeColor = XColor.Empty;

	private bool _realizedStrokeOverPrint;

	private XColor _realizedFillColor = XColor.Empty;

	private bool _realizedNonStrokeOverPrint;

	private PdfFont? _realizedFont;

	private string _realizedFontName = "";

	private double _realizedFontSize;

	private int _realizedRenderingMode;

	private double _realizedCharSpace;

	private static string? s_formatTf;

	public XPoint RealizedTextPosition;

	public bool ItalicSimulationOn;

	public XMatrix RealizedCtm;

	public XMatrix UnrealizedCtm;

	public XMatrix EffectiveCtm;

	public XMatrix InverseEffectiveCtm;

	public XMatrix WorldTransform;

	private static string? s_formatCtm;

	internal PdfFont? RealizedFont => _realizedFont;

	public PdfGraphicsState Clone()
	{
		return (PdfGraphicsState)MemberwiseClone();
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public void PushState()
	{
		renderer.Append("q/n");
	}

	public void PopState()
	{
		renderer.Append("Q/n");
	}

	public void RealizePen(XPen pen, PdfColorMode colorMode)
	{
		XColor color = pen.Color;
		bool overprint = pen.Overprint;
		color = ColorSpaceHelper.EnsureColorMode(colorMode, color);
		if (_realizedLineWith != pen.Width)
		{
			renderer.AppendFormatArgs("{0:0.###} w\n", pen.Width);
			_realizedLineWith = pen.Width;
		}
		if (_realizedLineCap != (int)pen.LineCap)
		{
			renderer.AppendFormatArgs("{0} J\n", (int)pen.LineCap);
			_realizedLineCap = (int)pen.LineCap;
		}
		if (_realizedLineJoin != (int)pen.LineJoin)
		{
			renderer.AppendFormatArgs("{0} j\n", (int)pen.LineJoin);
			_realizedLineJoin = (int)pen.LineJoin;
		}
		if (_realizedLineCap == 0 && _realizedMiterLimit != (double)(int)pen.MiterLimit && (int)pen.MiterLimit != 0)
		{
			renderer.AppendFormatInt("{0} M\n", (int)pen.MiterLimit);
			_realizedMiterLimit = (int)pen.MiterLimit;
		}
		if (_realizedDashStyle != pen.DashStyle || pen.DashStyle == XDashStyle.Custom)
		{
			double width = pen.Width;
			double num = 3.0 * width;
			XDashStyle xDashStyle = pen.DashStyle;
			if (width == 0.0)
			{
				xDashStyle = XDashStyle.Solid;
			}
			switch (xDashStyle)
			{
			case XDashStyle.Solid:
				renderer.Append("[]0 d\n");
				break;
			case XDashStyle.Dash:
				renderer.AppendFormatArgs("[{0:0.##} {1:0.##}]0 d\n", num, width);
				break;
			case XDashStyle.Dot:
				renderer.AppendFormatArgs("[{0:0.##}]0 d\n", width);
				break;
			case XDashStyle.DashDot:
				renderer.AppendFormatArgs("[{0:0.##} {1:0.##} {1:0.##} {1:0.##}]0 d\n", num, width);
				break;
			case XDashStyle.DashDotDot:
				renderer.AppendFormatArgs("[{0:0.##} {1:0.##} {1:0.##} {1:0.##} {1:0.##} {1:0.##}]0 d\n", num, width);
				break;
			case XDashStyle.Custom:
			{
				StringBuilder stringBuilder = new StringBuilder("[", 256);
				int num2 = ((pen._dashPattern != null) ? pen.DashPattern.Length : 0);
				for (int i = 0; i < num2; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(' ');
					}
					stringBuilder.Append(PdfEncoders.ToString(pen.DashPattern[i] * pen.Width));
				}
				if (num2 > 0 && num2 % 2 == 1)
				{
					stringBuilder.Append(' ');
					stringBuilder.Append(PdfEncoders.ToString(0.2 * pen.Width));
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "]{0:0.###} d\n", pen.DashOffset * pen.Width);
				string value = (_realizedDashPattern = stringBuilder.ToString());
				renderer.Append(value);
				break;
			}
			}
			_realizedDashStyle = xDashStyle;
		}
		if (colorMode != PdfColorMode.Cmyk)
		{
			if (_realizedStrokeColor.Rgb != color.Rgb)
			{
				renderer.Append(PdfEncoders.ToString(color, PdfColorMode.Rgb));
				renderer.Append(" RG\n");
			}
		}
		else if (!ColorSpaceHelper.IsEqualCmyk(_realizedStrokeColor, color))
		{
			renderer.Append(PdfEncoders.ToString(color, PdfColorMode.Cmyk));
			renderer.Append(" K\n");
		}
		if (renderer.Owner.Version >= 14 && (_realizedStrokeColor.A != color.A || _realizedStrokeOverPrint != overprint))
		{
			PdfExtGState extGStateStroke = renderer.Owner.ExtGStateTable.GetExtGStateStroke(color.A, overprint);
			string s = renderer.Resources.AddExtGState(extGStateStroke);
			renderer.AppendFormatString("{0} gs\n", s);
			if (renderer._page != null && color.A < 1.0)
			{
				renderer._page.TransparencyUsed = true;
			}
		}
		_realizedStrokeColor = color;
		_realizedStrokeOverPrint = overprint;
	}

	public void RealizeBrush(XBrush brush, PdfColorMode colorMode, int renderingMode, double fontEmSize)
	{
		if (brush is XSolidBrush { Color: var color, Overprint: var overprint })
		{
			switch (renderingMode)
			{
			case 0:
				RealizeFillColor(color, overprint, colorMode);
				break;
			case 2:
				RealizeFillColor(color, overPrint: false, colorMode);
				RealizePen(new XPen(color, fontEmSize * 0.02), colorMode);
				break;
			default:
				throw new InvalidOperationException("Only rendering modes 0 and 2 are currently supported.");
			}
			return;
		}
		if (renderingMode != 0)
		{
			throw new InvalidOperationException("Rendering modes other than 0 can only be used with solid color brushes.");
		}
		if (brush is XLinearGradientBrush brush2)
		{
			XMatrix defaultViewMatrix = renderer.DefaultViewMatrix;
			defaultViewMatrix.Prepend(EffectiveCtm);
			PdfShadingPattern pdfShadingPattern = new PdfShadingPattern(renderer.Owner);
			pdfShadingPattern.SetupFromBrush(brush2, defaultViewMatrix, renderer);
			string s = renderer.Resources.AddPattern(pdfShadingPattern);
			renderer.AppendFormatString("/Pattern cs\n", s);
			renderer.AppendFormatString("{0} scn\n", s);
			_realizedFillColor = XColor.Empty;
		}
	}

	private void RealizeFillColor(XColor color, bool overPrint, PdfColorMode colorMode)
	{
		color = ColorSpaceHelper.EnsureColorMode(colorMode, color);
		if (colorMode != PdfColorMode.Cmyk)
		{
			if (_realizedFillColor.IsEmpty || _realizedFillColor.Rgb != color.Rgb)
			{
				renderer.Append(PdfEncoders.ToString(color, PdfColorMode.Rgb));
				renderer.Append(" rg\n");
			}
		}
		else if (_realizedFillColor.IsEmpty || !ColorSpaceHelper.IsEqualCmyk(_realizedFillColor, color))
		{
			renderer.Append(PdfEncoders.ToString(color, PdfColorMode.Cmyk));
			renderer.Append(" k\n");
		}
		if (renderer.Owner.Version >= 14 && (_realizedFillColor.A != color.A || _realizedNonStrokeOverPrint != overPrint))
		{
			PdfExtGState extGStateNonStroke = renderer.Owner.ExtGStateTable.GetExtGStateNonStroke(color.A, overPrint);
			string s = renderer.Resources.AddExtGState(extGStateNonStroke);
			renderer.AppendFormatString("{0} gs\n", s);
			if (renderer._page != null && color.A < 1.0)
			{
				renderer._page.TransparencyUsed = true;
			}
		}
		_realizedFillColor = color;
		_realizedNonStrokeOverPrint = overPrint;
	}

	internal void RealizeNonStrokeTransparency(double transparency, PdfColorMode colorMode)
	{
		XColor realizedFillColor = _realizedFillColor;
		realizedFillColor.A = transparency;
		RealizeFillColor(realizedFillColor, _realizedNonStrokeOverPrint, colorMode);
	}

	public void RealizeFont(XGlyphTypeface glyphTypeface, double emSize, XBrush brush, int renderingMode, FontType fontType)
	{
		RealizeBrush(brush, renderer._colorMode, renderingMode, emSize);
		if (_realizedRenderingMode != renderingMode)
		{
			renderer.AppendFormatInt("{0} Tr\n", renderingMode);
			_realizedRenderingMode = renderingMode;
		}
		if (_realizedRenderingMode == 0)
		{
			if (_realizedCharSpace != 0.0)
			{
				renderer.Append("0 Tc\n");
				_realizedCharSpace = 0.0;
			}
		}
		else
		{
			double num = emSize * 0.02;
			if (_realizedCharSpace != num)
			{
				renderer.AppendFormatDouble("{0:0.###} Tc\n", num);
				_realizedCharSpace = num;
			}
		}
		_realizedFont = null;
		string fontName = renderer.GetFontName(glyphTypeface, fontType, out _realizedFont);
		if (fontName != _realizedFontName || _realizedFontSize != emSize)
		{
			if (s_formatTf == null)
			{
				s_formatTf = "{0} {1:0.###} Tf\n";
			}
			if (renderer.Gfx.PageDirection == XPageDirection.Downwards)
			{
				renderer.AppendFormatFont(s_formatTf, fontName, emSize);
			}
			else
			{
				renderer.AppendFormatFont(s_formatTf, fontName, emSize);
			}
			_realizedFontName = fontName;
			_realizedFontSize = emSize;
		}
	}

	public void AddTransform(XMatrix value, XMatrixOrder matrixOrder)
	{
		XMatrix matrix = value;
		if (renderer.Gfx.PageDirection == XPageDirection.Downwards)
		{
			matrix.M12 = 0.0 - value.M12;
			matrix.M21 = 0.0 - value.M21;
		}
		UnrealizedCtm.Prepend(matrix);
		WorldTransform.Prepend(value);
	}

	public void RealizeCtm()
	{
		if (!UnrealizedCtm.IsIdentity)
		{
			if (s_formatCtm == null)
			{
				s_formatCtm = "{0:0.#######} {1:0.#######} {2:0.#######} {3:0.#######} {4:0.#######} {5:0.#######} cm\n";
			}
			double[] elements = UnrealizedCtm.GetElements();
			renderer.AppendFormatArgs(s_formatCtm, elements[0], elements[1], elements[2], elements[3], elements[4], elements[5]);
			RealizedCtm.Prepend(UnrealizedCtm);
			UnrealizedCtm = default;
			EffectiveCtm = RealizedCtm;
			InverseEffectiveCtm = EffectiveCtm;
			InverseEffectiveCtm.Invert();
		}
	}

	public void SetAndRealizeClipRect(XRect clipRect)
	{
		XGraphicsPath xGraphicsPath = new XGraphicsPath();
		xGraphicsPath.AddRectangle(clipRect);
		RealizeClipPath(xGraphicsPath);
	}

	public void SetAndRealizeClipPath(XGraphicsPath clipPath)
	{
		RealizeClipPath(clipPath);
	}

	private void RealizeClipPath(XGraphicsPath clipPath)
	{
		renderer.BeginGraphicMode();
		RealizeCtm();
		renderer.AppendPath(clipPath.CorePath);
		renderer.Append((clipPath.FillMode == XFillMode.Winding) ? "W n\n" : "W* n\n");
	}
}
