using System;
using System.Linq;
using System.Text;
using PdfSharp.Drawing.BarCodes;
using PdfSharp.Drawing.Pdf;
using PdfSharp.Events;
using PdfSharp.Fonts;
using PdfSharp.Fonts.Internal;
using PdfSharp.Fonts.OpenType;
using PdfSharp.Internal;
using PdfSharp.Logging;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;

namespace PdfSharp.Drawing;

internal sealed class XGraphics : IDisposable
{
	public class XGraphicsInternals
	{
		private readonly XGraphics _gfx;

		public StringBuilder? ContentStringBuilder
		{
			get
			{
				if (_gfx._renderer is XGraphicsPdfRenderer xGraphicsPdfRenderer)
				{
					return xGraphicsPdfRenderer._content;
				}
				return null;
			}
		}

		internal XGraphicsInternals(XGraphics gfx)
		{
			_gfx = gfx;
		}
	}

	public class SpaceTransformer
	{
		private readonly XGraphics _gfx;

		internal SpaceTransformer(XGraphics gfx)
		{
			_gfx = gfx;
		}

		public XRect WorldToDefaultPage(XRect rect)
		{
			XPoint[] array = new XPoint[4]
			{
				new XPoint(rect.X, rect.Y),
				new XPoint(rect.X + rect.Width, rect.Y),
				new XPoint(rect.X, rect.Y + rect.Height),
				new XPoint(rect.X + rect.Width, rect.Y + rect.Height)
			};
			_gfx.Transform.TransformPoints(array);
			double height = _gfx.PageSize.Height;
			array[0].Y = height - array[0].Y;
			array[1].Y = height - array[1].Y;
			array[2].Y = height - array[2].Y;
			array[3].Y = height - array[3].Y;
			double num = Math.Min(Math.Min(array[0].X, array[1].X), Math.Min(array[2].X, array[3].X));
			double num2 = Math.Max(Math.Max(array[0].X, array[1].X), Math.Max(array[2].X, array[3].X));
			double num3 = Math.Min(Math.Min(array[0].Y, array[1].Y), Math.Min(array[2].Y, array[3].Y));
			double num4 = Math.Max(Math.Max(array[0].Y, array[1].Y), Math.Max(array[2].Y, array[3].Y));
			return new XRect(num, num3, num2 - num, num4 - num3);
		}

		public XPoint WorldToDefaultPage(XPoint point)
		{
			_gfx.Transform.Transform(point);
			double height = _gfx.PageSize.Height;
			point.Y = height - point.Y;
			return point;
		}
	}

	private bool _disposed;

	internal XGraphicTargetContext TargetContext;

	private readonly XGraphicsUnit _pageUnit;

	private readonly XPageDirection _pageDirection;

	private XPoint _pageOrigin;

	private XSize _pageSize;

	private XSize _pageSizePoints;

	private PdfDocument? _owner;

	private bool _tryGetOwner;

	private XSmoothingMode _smoothingMode;

	private XGraphicsInternals _internals;

	private SpaceTransformer _transformer;

	private InternalGraphicsMode _internalGraphicsMode;

	private XImage? _associatedImage;

	internal XMatrix DefaultViewMatrix;

	private bool _drawGraphics;

	private readonly XForm _form;

	internal IXGraphicsRenderer? _renderer;

	private XMatrix _transform;

	private readonly GraphicsStateStack _gsStack;

	public XGraphicsUnit PageUnit => _pageUnit;

	public XPageDirection PageDirection
	{
		get
		{
			return _pageDirection;
		}
		set
		{
			if (value != XPageDirection.Downwards)
			{
				throw new NotImplementedException("PageDirection must be XPageDirection.Downwards in current implementation.");
			}
		}
	}

	public XPoint PageOrigin
	{
		get
		{
			return _pageOrigin;
		}
		set
		{
			if (value != default(XPoint))
			{
				throw new NotImplementedException("PageOrigin cannot be modified in current implementation.");
			}
		}
	}

	public XSize PageSize => _pageSize;

	internal PdfDocument? Owner
	{
		get
		{
			if (_owner == null && !_tryGetOwner)
			{
				if (_renderer is XGraphicsPdfRenderer xGraphicsPdfRenderer)
				{
					_owner = xGraphicsPdfRenderer.Owner;
				}
				_tryGetOwner = true;
			}
			return _owner;
		}
	}

	private RenderEvents? RenderEvents { get; }

	public int GraphicsStateLevel => _gsStack.Count;

	public XSmoothingMode SmoothingMode
	{
		get
		{
			return _smoothingMode;
		}
		set
		{
			_smoothingMode = value;
		}
	}

	public XMatrix Transform => _transform;

	public XGraphicsInternals Internals => _internals ?? (_internals = new XGraphicsInternals(this));

	public SpaceTransformer Transformer => _transformer ?? (_transformer = new SpaceTransformer(this));

	internal InternalGraphicsMode InternalGraphicsMode
	{
		get
		{
			return _internalGraphicsMode;
		}
		set
		{
			_internalGraphicsMode = value;
		}
	}

	internal XImage? AssociatedImage
	{
		get
		{
			return _associatedImage;
		}
		set
		{
			_associatedImage = value;
		}
	}

	public PdfPage? PdfPage
	{
		get
		{
			if (!(_renderer is XGraphicsPdfRenderer xGraphicsPdfRenderer))
			{
				return null;
			}
			return xGraphicsPdfRenderer._page;
		}
	}

	private XGraphics(PdfPage page, XGraphicsPdfPageOptions options, XGraphicsUnit pageUnit, XPageDirection pageDirection)
	{
		page.Owner.EnsureNotYetSaved();
		if (page == null)
		{
			throw new ArgumentNullException("page");
		}
		if (page.Owner == null)
		{
			throw new ArgumentException("You cannot draw on a page that is not owned by a PdfDocument object.", "page");
		}
		if (page.RenderContent != null)
		{
			throw new InvalidOperationException("An XGraphics object already exists for this page and must be disposed before a new one can be created.");
		}
		if (page.Owner.IsReadOnly)
		{
			throw new InvalidOperationException("Cannot create XGraphics for a page of a document that cannot be modified. Use PdfDocumentOpenMode.Modify.");
		}
		_gsStack = new GraphicsStateStack(this);
		PdfContent renderContent;
		switch (options)
		{
		case XGraphicsPdfPageOptions.Replace:
			page.Contents.Elements.Clear();
			goto case XGraphicsPdfPageOptions.Append;
		case XGraphicsPdfPageOptions.Prepend:
			renderContent = page.Contents.PrependContent();
			break;
		case XGraphicsPdfPageOptions.Append:
			renderContent = page.Contents.AppendContent();
			break;
		default:
			throw new InvalidOperationException();
		}
		page.RenderContent = renderContent;
		TargetContext = XGraphicTargetContext.CORE;
		_owner = page.Owner;
		_renderer = new XGraphicsPdfRenderer(page, this, options);
		_pageSizePoints = new XSize(page.Width.Point, page.Height.Point);
		switch (pageUnit)
		{
		case XGraphicsUnit.Point:
			_pageSize = new XSize(page.Width.Point, page.Height.Point);
			break;
		case XGraphicsUnit.Inch:
			_pageSize = new XSize(page.Width.Inch, page.Height.Inch);
			break;
		case XGraphicsUnit.Millimeter:
			_pageSize = new XSize(page.Width.Millimeter, page.Height.Millimeter);
			break;
		case XGraphicsUnit.Centimeter:
			_pageSize = new XSize(page.Width.Centimeter, page.Height.Centimeter);
			break;
		case XGraphicsUnit.Presentation:
			_pageSize = new XSize(page.Width.Presentation, page.Height.Presentation);
			break;
		default:
			throw new NotImplementedException("unit");
		}
		_pageUnit = pageUnit;
		_pageDirection = pageDirection;
		Initialize();
	}

	private XGraphics(XGraphicsUnit pageUnit, XPageDirection pageDirection, RenderEvents? renderEvents = null)
	{
		RenderEvents = renderEvents;
		_gsStack = null;
		TargetContext = XGraphicTargetContext.CORE;
		Initialize();
	}

	private XGraphics(XForm form, RenderEvents renderEvents)
	{
		if (form == null)
		{
			throw new ArgumentNullException("form");
		}
		_form = form;
		form.AssociateGraphics(this);
		RenderEvents = renderEvents;
		_gsStack = new GraphicsStateStack(this);
		TargetContext = XGraphicTargetContext.CORE;
		_drawGraphics = false;
		if (form.Owner != null)
		{
			_renderer = new XGraphicsPdfRenderer(form, this);
		}
		_pageSize = form.Size;
		Initialize();
	}

	public static XGraphics CreateMeasureContext(XSize size, XGraphicsUnit pageUnit, XPageDirection pageDirection, RenderEvents? renderEvents = null)
	{
		return new XGraphics(pageUnit, pageDirection, renderEvents);
	}

	public static XGraphics FromPdfPage(PdfPage page)
	{
		XGraphics xGraphics = new XGraphics(page, XGraphicsPdfPageOptions.Append, XGraphicsUnit.Point, XPageDirection.Downwards);
		if (page.Owner._uaManager != null)
		{
			page.Owner.Events.OnPageGraphicsCreated(page.Owner, new PageGraphicsEventArgs(page.Owner)
			{
				Page = page,
				Graphics = xGraphics,
				ActionType = PageGraphicsActionType.GraphicsCreated
			});
		}
		PdfSharpLogHost.Logger.XGraphicsCreated("PDF page");
		return xGraphics;
	}

	public static XGraphics FromPdfPage(PdfPage page, XGraphicsUnit unit)
	{
		XGraphics xGraphics = new XGraphics(page, XGraphicsPdfPageOptions.Append, unit, XPageDirection.Downwards);
		if (page.Owner._uaManager != null)
		{
			page.Owner.Events.OnPageGraphicsCreated(page.Owner, new PageGraphicsEventArgs(page.Owner)
			{
				Page = page,
				Graphics = xGraphics,
				ActionType = PageGraphicsActionType.GraphicsCreated
			});
		}
		PdfSharpLogHost.Logger.XGraphicsCreated("PDF page");
		return xGraphics;
	}

	public static XGraphics FromPdfPage(PdfPage page, XPageDirection pageDirection)
	{
		XGraphics xGraphics = new XGraphics(page, XGraphicsPdfPageOptions.Append, XGraphicsUnit.Point, pageDirection);
		if (page.Owner._uaManager != null)
		{
			page.Owner.Events.OnPageGraphicsCreated(page.Owner, new PageGraphicsEventArgs(page.Owner)
			{
				Page = page,
				Graphics = xGraphics,
				ActionType = PageGraphicsActionType.GraphicsCreated
			});
		}
		PdfSharpLogHost.Logger.XGraphicsCreated("PDF page");
		return xGraphics;
	}

	public static XGraphics FromPdfPage(PdfPage page, XGraphicsPdfPageOptions options)
	{
		XGraphics xGraphics = new XGraphics(page, options, XGraphicsUnit.Point, XPageDirection.Downwards);
		if (page.Owner._uaManager != null)
		{
			page.Owner.Events.OnPageGraphicsCreated(page.Owner, new PageGraphicsEventArgs(page.Owner)
			{
				Page = page,
				Graphics = xGraphics,
				ActionType = PageGraphicsActionType.GraphicsCreated
			});
		}
		PdfSharpLogHost.Logger.XGraphicsCreated("PDF page");
		return xGraphics;
	}

	public static XGraphics FromPdfPage(PdfPage page, XGraphicsPdfPageOptions options, XPageDirection pageDirection)
	{
		XGraphics xGraphics = new XGraphics(page, options, XGraphicsUnit.Point, pageDirection);
		if (page.Owner._uaManager != null)
		{
			page.Owner.Events.OnPageGraphicsCreated(page.Owner, new PageGraphicsEventArgs(page.Owner)
			{
				Page = page,
				Graphics = xGraphics,
				ActionType = PageGraphicsActionType.GraphicsCreated
			});
		}
		PdfSharpLogHost.Logger.XGraphicsCreated("PDF page");
		return xGraphics;
	}

	public static XGraphics FromPdfPage(PdfPage page, XGraphicsPdfPageOptions options, XGraphicsUnit unit)
	{
		using XGraphics xGraphics = new XGraphics(page, options, unit, XPageDirection.Downwards);
		if (page.Owner._uaManager != null)
		{
			page.Owner.Events.OnPageGraphicsCreated(page.Owner, new PageGraphicsEventArgs(page.Owner)
			{
				Page = page,
				Graphics = xGraphics,
				ActionType = PageGraphicsActionType.GraphicsCreated
			});
		}
		PdfSharpLogHost.Logger.XGraphicsCreated("PDF page");
		return xGraphics;
	}

	public static XGraphics FromPdfPage(PdfPage page, XGraphicsPdfPageOptions options, XGraphicsUnit unit, XPageDirection pageDirection)
	{
		XGraphics xGraphics = new XGraphics(page, options, unit, pageDirection);
		if (page.Owner._uaManager != null)
		{
			page.Owner.Events.OnPageGraphicsCreated(page.Owner, new PageGraphicsEventArgs(page.Owner)
			{
				Page = page,
				Graphics = xGraphics,
				ActionType = PageGraphicsActionType.GraphicsCreated
			});
		}
		PdfSharpLogHost.Logger.XGraphicsCreated("PDF page");
		return xGraphics;
	}

	public static XGraphics FromPdfForm(XPdfForm form)
	{
		if (form.Gfx != null)
		{
			return form.Gfx;
		}
		XGraphics result = new XGraphics(form, form.Owner.RenderEvents);
		PdfSharpLogHost.Logger.XGraphicsCreated("XPdfForm");
		return result;
	}

	public static XGraphics FromForm(XForm form)
	{
		if (form.Gfx != null)
		{
			return form.Gfx;
		}
		XGraphics result = new XGraphics(form, form.Owner.RenderEvents);
		PdfSharpLogHost.Logger.XGraphicsCreated("XForm");
		return result;
	}

	public static XGraphics? FromImage(XImage image, RenderEvents renderEvents)
	{
		return FromImage(image, XGraphicsUnit.Point, renderEvents);
	}

	public static XGraphics? FromImage(XImage image, XGraphicsUnit unit, RenderEvents renderEvents)
	{
		if (image == null)
		{
			throw new ArgumentNullException("image");
		}
		if (image is XBitmapImage)
		{
			DiagnosticsHelper.ThrowNotImplementedException("XGraphics from XImage");
		}
		return null;
	}

	private void Initialize()
	{
		_pageOrigin = default;
		double num = _pageSize.Height;
		PdfPage pdfPage = PdfPage;
		XPoint xPoint = default;
		if (pdfPage != null)
		{
			TrimMargins trimMargins = pdfPage.TrimMargins;
			if (trimMargins != null && trimMargins.AreSet)
			{
				num += pdfPage.TrimMargins.Top.Point + pdfPage.TrimMargins.Bottom.Point;
				xPoint = new XPoint(pdfPage.TrimMargins.Left.Point, pdfPage.TrimMargins.Top.Point);
			}
		}
		XMatrix defaultViewMatrix = default;
		if (_pageDirection != XPageDirection.Downwards)
		{
			defaultViewMatrix.Prepend(new XMatrix(1.0, 0.0, 0.0, -1.0, 0.0, num));
		}
		if (xPoint != default(XPoint))
		{
			defaultViewMatrix.TranslatePrepend(xPoint.X, 0.0 - xPoint.Y);
		}
		DefaultViewMatrix = defaultViewMatrix;
		_transform = default;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing && _associatedImage != null)
			{
				_associatedImage.DisassociateWithGraphics(this);
				_associatedImage = null;
			}
			if (_form != null)
			{
				_form.Finish();
			}
			_drawGraphics = false;
			_renderer?.Close();
			_renderer = null;
		}
	}

	public void DrawLine(XPen pen, XPoint pt1, XPoint pt2)
	{
		DrawLine(pen, pt1.X, pt1.Y, pt2.X, pt2.Y);
	}

	public void DrawLine(XPen pen, double x1, double y1, double x2, double y2)
	{
		if (pen == null)
		{
			throw new ArgumentNullException("pen");
		}
		_ = _drawGraphics;
		_renderer?.DrawLines(pen, new XPoint[2]
		{
			new XPoint(x1, y1),
			new XPoint(x2, y2)
		});
	}

	public void DrawLines(XPen pen, XPoint[] points)
	{
		if (pen == null)
		{
			throw new ArgumentNullException("pen");
		}
		if (points == null)
		{
			throw new ArgumentNullException("points");
		}
		if (points.Length < 2)
		{
			throw new ArgumentException(PSSR.PointArrayAtLeast(2), "points");
		}
		_ = _drawGraphics;
		_renderer?.DrawLines(pen, points);
	}

	public void DrawLines(XPen pen, double x, double y, params double[] value)
	{
		if (pen == null)
		{
			throw new ArgumentNullException("pen");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		int num = value.Length;
		XPoint[] array = new XPoint[num / 2 + 1];
		array[0].X = x;
		array[0].Y = y;
		for (int i = 0; i < num / 2; i++)
		{
			array[i + 1].X = value[2 * i];
			array[i + 1].Y = value[2 * i + 1];
		}
		DrawLines(pen, array);
	}

	public void DrawBezier(XPen pen, XPoint pt1, XPoint pt2, XPoint pt3, XPoint pt4)
	{
		DrawBezier(pen, pt1.X, pt1.Y, pt2.X, pt2.Y, pt3.X, pt3.Y, pt4.X, pt4.Y);
	}

	public void DrawBezier(XPen pen, double x1, double y1, double x2, double y2, double x3, double y3, double x4, double y4)
	{
		if (pen == null)
		{
			throw new ArgumentNullException("pen");
		}
		_ = _drawGraphics;
		_renderer?.DrawBeziers(pen, new XPoint[4]
		{
			new XPoint(x1, y1),
			new XPoint(x2, y2),
			new XPoint(x3, y3),
			new XPoint(x4, y4)
		});
	}

	public void DrawBeziers(XPen pen, XPoint[] points)
	{
		if (pen == null)
		{
			throw new ArgumentNullException("pen");
		}
		int num = points.Length;
		if (num != 0)
		{
			if ((num - 1) % 3 != 0)
			{
				throw new ArgumentException("Invalid number of points for bezier curves. Number must fulfill 4+3n.", "points");
			}
			_ = _drawGraphics;
			_renderer?.DrawBeziers(pen, points);
		}
	}

	public void DrawCurve(XPen pen, XPoint[] points)
	{
		DrawCurve(pen, points, 0.5);
	}

	public void DrawCurve(XPen pen, XPoint[] points, int offset, int numberOfSegments, double tension)
	{
		XPoint[] array = new XPoint[numberOfSegments];
		Array.Copy(points, offset, array, 0, numberOfSegments);
		DrawCurve(pen, array, tension);
	}

	public void DrawCurve(XPen pen, XPoint[] points, double tension)
	{
		if (pen == null)
		{
			throw new ArgumentNullException("pen");
		}
		if (points == null)
		{
			throw new ArgumentNullException("points");
		}
		if (points.Length < 2)
		{
			throw new ArgumentException("DrawCurve requires two or more points.", "points");
		}
		_ = _drawGraphics;
		_renderer?.DrawCurve(pen, points, tension);
	}

	public void DrawArc(XPen pen, XRect rect, double startAngle, double sweepAngle)
	{
		DrawArc(pen, rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
	}

	public void DrawArc(XPen pen, double x, double y, double width, double height, double startAngle, double sweepAngle)
	{
		if (pen == null)
		{
			throw new ArgumentNullException("pen");
		}
		if (Math.Abs(sweepAngle) >= 360.0)
		{
			DrawEllipse(pen, x, y, width, height);
			return;
		}
		_ = _drawGraphics;
		_renderer?.DrawArc(pen, x, y, width, height, startAngle, sweepAngle);
	}

	public void DrawRectangle(XPen pen, XRect rect)
	{
		DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
	}

	public void DrawRectangle(XPen pen, double x, double y, double width, double height)
	{
		if (pen == null)
		{
			throw new ArgumentNullException("pen");
		}
		_ = _drawGraphics;
		_renderer?.DrawRectangle(pen, null, x, y, width, height);
	}

	public void DrawRectangle(XBrush brush, XRect rect)
	{
		DrawRectangle(brush, rect.X, rect.Y, rect.Width, rect.Height);
	}

	public void DrawRectangle(XBrush brush, double x, double y, double width, double height)
	{
		if (brush == null)
		{
			throw new ArgumentNullException("brush");
		}
		_ = _drawGraphics;
		_renderer?.DrawRectangle(null, brush, x, y, width, height);
	}

	public void DrawRectangle(XPen? pen, XBrush? brush, XRect rect)
	{
		DrawRectangle(pen, brush, rect.X, rect.Y, rect.Width, rect.Height);
	}

	public void DrawRectangle(XPen? pen, XBrush? brush, double x, double y, double width, double height)
	{
		if (pen == null && brush == null)
		{
			throw new ArgumentNullException("pen and brush", PSSR.NeedPenOrBrush);
		}
		_ = _drawGraphics;
		_renderer?.DrawRectangle(pen, brush, x, y, width, height);
	}

	public void DrawRectangles(XPen pen, XRect[] rectangles)
	{
		if (pen == null)
		{
			throw new ArgumentNullException("pen");
		}
		if (rectangles == null)
		{
			throw new ArgumentNullException("rectangles");
		}
		DrawRectangles(pen, null, rectangles);
	}

	public void DrawRectangles(XBrush brush, XRect[] rectangles)
	{
		if (brush == null)
		{
			throw new ArgumentNullException("brush");
		}
		if (rectangles == null)
		{
			throw new ArgumentNullException("rectangles");
		}
		DrawRectangles(null, brush, rectangles);
	}

	public void DrawRectangles(XPen? pen, XBrush? brush, XRect[] rectangles)
	{
		if (pen == null && brush == null)
		{
			throw new ArgumentNullException("pen and brush", PSSR.NeedPenOrBrush);
		}
		if (rectangles == null)
		{
			throw new ArgumentNullException("rectangles");
		}
		int num = rectangles.Length;
		_ = _drawGraphics;
		if (_renderer != null)
		{
			for (int i = 0; i < num; i++)
			{
				XRect xRect = rectangles[i];
				_renderer.DrawRectangle(pen, brush, xRect.X, xRect.Y, xRect.Width, xRect.Height);
			}
		}
	}

	public void DrawRoundedRectangle(XPen pen, XRect rect, XSize ellipseSize)
	{
		DrawRoundedRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height, ellipseSize.Width, ellipseSize.Height);
	}

	public void DrawRoundedRectangle(XPen pen, double x, double y, double width, double height, double ellipseWidth, double ellipseHeight)
	{
		if (pen == null)
		{
			throw new ArgumentNullException("pen");
		}
		DrawRoundedRectangle(pen, null, x, y, width, height, ellipseWidth, ellipseHeight);
	}

	public void DrawRoundedRectangle(XBrush brush, XRect rect, XSize ellipseSize)
	{
		DrawRoundedRectangle(brush, rect.X, rect.Y, rect.Width, rect.Height, ellipseSize.Width, ellipseSize.Height);
	}

	public void DrawRoundedRectangle(XBrush brush, double x, double y, double width, double height, double ellipseWidth, double ellipseHeight)
	{
		if (brush == null)
		{
			throw new ArgumentNullException("brush");
		}
		DrawRoundedRectangle(null, brush, x, y, width, height, ellipseWidth, ellipseHeight);
	}

	public void DrawRoundedRectangle(XPen? pen, XBrush? brush, XRect rect, XSize ellipseSize)
	{
		DrawRoundedRectangle(pen, brush, rect.X, rect.Y, rect.Width, rect.Height, ellipseSize.Width, ellipseSize.Height);
	}

	public void DrawRoundedRectangle(XPen? pen, XBrush? brush, double x, double y, double width, double height, double ellipseWidth, double ellipseHeight)
	{
		if (pen == null && brush == null)
		{
			throw new ArgumentNullException("pen and brush", PSSR.NeedPenOrBrush);
		}
		_ = _drawGraphics;
		_renderer?.DrawRoundedRectangle(pen, brush, x, y, width, height, ellipseWidth, ellipseHeight);
	}

	public void DrawEllipse(XPen pen, XRect rect)
	{
		DrawEllipse(pen, rect.X, rect.Y, rect.Width, rect.Height);
	}

	public void DrawEllipse(XPen pen, double x, double y, double width, double height)
	{
		if (pen == null)
		{
			throw new ArgumentNullException("pen");
		}
		_ = _drawGraphics;
		_renderer?.DrawEllipse(pen, null, x, y, width, height);
	}

	public void DrawEllipse(XBrush brush, XRect rect)
	{
		DrawEllipse(brush, rect.X, rect.Y, rect.Width, rect.Height);
	}

	public void DrawEllipse(XBrush brush, double x, double y, double width, double height)
	{
		if (brush == null)
		{
			throw new ArgumentNullException("brush");
		}
		_ = _drawGraphics;
		_renderer?.DrawEllipse(null, brush, x, y, width, height);
	}

	public void DrawEllipse(XPen? pen, XBrush? brush, XRect rect)
	{
		DrawEllipse(pen, brush, rect.X, rect.Y, rect.Width, rect.Height);
	}

	public void DrawEllipse(XPen? pen, XBrush? brush, double x, double y, double width, double height)
	{
		if (pen == null && brush == null)
		{
			throw new ArgumentNullException("pen and brush", PSSR.NeedPenOrBrush);
		}
		_ = _drawGraphics;
		_renderer?.DrawEllipse(pen, brush, x, y, width, height);
	}

	public void DrawPolygon(XPen pen, XPoint[] points)
	{
		if (pen == null)
		{
			throw new ArgumentNullException("pen");
		}
		if (points == null)
		{
			throw new ArgumentNullException("points");
		}
		if (points.Length < 2)
		{
			throw new ArgumentException(PSSR.PointArrayAtLeast(2), "points");
		}
		_ = _drawGraphics;
		_renderer?.DrawPolygon(pen, null, points, XFillMode.Alternate);
	}

	public void DrawPolygon(XBrush brush, XPoint[] points, XFillMode fillMode)
	{
		if (brush == null)
		{
			throw new ArgumentNullException("brush");
		}
		if (points == null)
		{
			throw new ArgumentNullException("points");
		}
		if (points.Length < 2)
		{
			throw new ArgumentException(PSSR.PointArrayAtLeast(2), "points");
		}
		_ = _drawGraphics;
		_renderer?.DrawPolygon(null, brush, points, fillMode);
	}

	public void DrawPolygon(XPen? pen, XBrush? brush, XPoint[] points, XFillMode fillMode)
	{
		if (pen == null && brush == null)
		{
			throw new ArgumentNullException("pen and brush", PSSR.NeedPenOrBrush);
		}
		if (points == null)
		{
			throw new ArgumentNullException("points");
		}
		if (points.Length < 2)
		{
			throw new ArgumentException(PSSR.PointArrayAtLeast(2), "points");
		}
		_ = _drawGraphics;
		_renderer?.DrawPolygon(pen, brush, points, fillMode);
	}

	public void DrawPie(XPen pen, XRect rect, double startAngle, double sweepAngle)
	{
		DrawPie(pen, rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
	}

	public void DrawPie(XPen pen, double x, double y, double width, double height, double startAngle, double sweepAngle)
	{
		if (pen == null)
		{
			throw new ArgumentNullException("pen", PSSR.NeedPenOrBrush);
		}
		_ = _drawGraphics;
		_renderer?.DrawPie(pen, null, x, y, width, height, startAngle, sweepAngle);
	}

	public void DrawPie(XBrush brush, XRect rect, double startAngle, double sweepAngle)
	{
		DrawPie(brush, rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
	}

	public void DrawPie(XBrush brush, double x, double y, double width, double height, double startAngle, double sweepAngle)
	{
		if (brush == null)
		{
			throw new ArgumentNullException("brush", PSSR.NeedPenOrBrush);
		}
		_ = _drawGraphics;
		_renderer?.DrawPie(null, brush, x, y, width, height, startAngle, sweepAngle);
	}

	public void DrawPie(XPen? pen, XBrush? brush, XRect rect, double startAngle, double sweepAngle)
	{
		DrawPie(pen, brush, rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
	}

	public void DrawPie(XPen? pen, XBrush? brush, double x, double y, double width, double height, double startAngle, double sweepAngle)
	{
		if (pen == null && brush == null)
		{
			throw new ArgumentNullException("pen", PSSR.NeedPenOrBrush);
		}
		_ = _drawGraphics;
		_renderer?.DrawPie(pen, brush, x, y, width, height, startAngle, sweepAngle);
	}

	public void DrawClosedCurve(XPen pen, XPoint[] points)
	{
		DrawClosedCurve(pen, null, points, XFillMode.Alternate, 0.5);
	}

	public void DrawClosedCurve(XPen pen, XPoint[] points, double tension)
	{
		DrawClosedCurve(pen, null, points, XFillMode.Alternate, tension);
	}

	public void DrawClosedCurve(XBrush brush, XPoint[] points)
	{
		DrawClosedCurve(null, brush, points, XFillMode.Alternate, 0.5);
	}

	public void DrawClosedCurve(XBrush brush, XPoint[] points, XFillMode fillMode)
	{
		DrawClosedCurve(null, brush, points, fillMode, 0.5);
	}

	public void DrawClosedCurve(XBrush brush, XPoint[] points, XFillMode fillMode, double tension)
	{
		DrawClosedCurve(null, brush, points, fillMode, tension);
	}

	public void DrawClosedCurve(XPen? pen, XBrush? brush, XPoint[] points)
	{
		DrawClosedCurve(pen, brush, points, XFillMode.Alternate, 0.5);
	}

	public void DrawClosedCurve(XPen? pen, XBrush? brush, XPoint[] points, XFillMode fillMode)
	{
		DrawClosedCurve(pen, brush, points, fillMode, 0.5);
	}

	public void DrawClosedCurve(XPen? pen, XBrush? brush, XPoint[] points, XFillMode fillMode, double tension)
	{
		if (pen == null && brush == null)
		{
			throw new ArgumentNullException("pen and brush", PSSR.NeedPenOrBrush);
		}
		int num = points.Length;
		if (num != 0)
		{
			if (num < 2)
			{
				throw new ArgumentException("Not enough points.", "points");
			}
			_ = _drawGraphics;
			_renderer?.DrawClosedCurve(pen, brush, points, tension, fillMode);
		}
	}

	public void DrawPath(XPen pen, XGraphicsPath path)
	{
		if (pen == null)
		{
			throw new ArgumentNullException("pen");
		}
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		_ = _drawGraphics;
		_renderer?.DrawPath(pen, null, path);
	}

	public void DrawPath(XBrush brush, XGraphicsPath path)
	{
		if (brush == null)
		{
			throw new ArgumentNullException("brush");
		}
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		_ = _drawGraphics;
		_renderer?.DrawPath(null, brush, path);
	}

	public void DrawPath(XPen? pen, XBrush? brush, XGraphicsPath path)
	{
		if (pen == null && brush == null)
		{
			throw new ArgumentNullException("pen and brush", PSSR.NeedPenOrBrush);
		}
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		_ = _drawGraphics;
		_renderer?.DrawPath(pen, brush, path);
	}

	public void DrawString(string s, XFont font, XBrush brush, XPoint point)
	{
		DrawString(s, font, brush, new XRect(point.X, point.Y, 0.0, 0.0), XStringFormats.Default);
	}

	public void DrawString(string s, XFont font, XBrush brush, XPoint point, XStringFormat format)
	{
		DrawString(s, font, brush, new XRect(point.X, point.Y, 0.0, 0.0), format);
	}

	public void DrawString(string s, XFont font, XBrush brush, double x, double y)
	{
		DrawString(s, font, brush, new XRect(x, y, 0.0, 0.0), XStringFormats.Default);
	}

	public void DrawString(string s, XFont font, XBrush brush, double x, double y, XStringFormat format)
	{
		DrawString(s, font, brush, new XRect(x, y, 0.0, 0.0), format);
	}

	public void DrawString(string s, XFont font, XBrush brush, XRect layoutRectangle)
	{
		DrawString(s, font, brush, layoutRectangle, XStringFormats.Default);
	}

	public void DrawString(string text, XFont font, XBrush brush, XRect layoutRectangle, XStringFormat format)
	{
		if (text == null)
		{
			throw new ArgumentNullException("text");
		}
		if (font == null)
		{
			throw new ArgumentNullException("font");
		}
		if (brush == null)
		{
			throw new ArgumentNullException("brush");
		}
		if (format != null && format.LineAlignment == XLineAlignment.BaseLine && layoutRectangle.Height != 0.0)
		{
			throw new InvalidOperationException("DrawString: With XLineAlignment.BaseLine the height of the layout rectangle must be 0.");
		}
		if (text.Length != 0)
		{
			if (format == null)
			{
				format = XStringFormats.Default;
			}
			_ = _drawGraphics;
			_renderer?.DrawString(text, font, brush, layoutRectangle, format);
		}
	}

	public XSize MeasureString(string text, XFont font, XStringFormat stringFormat)
	{
		if (text == null)
		{
			throw new ArgumentNullException("text");
		}
		if (font == null)
		{
			throw new ArgumentNullException("font");
		}
		if (stringFormat == null)
		{
			throw new ArgumentNullException("stringFormat");
		}
		int[] codePoints = (font.IsSymbolFont ? UnicodeHelper.SymbolCodePointsFromString(text, font.OpenTypeDescriptor) : UnicodeHelper.Utf32FromString(text, coerceAnsi: false, 63));
		OpenTypeDescriptor openTypeDescriptor = font.OpenTypeDescriptor;
		CodePointGlyphIndexPair[] array = openTypeDescriptor.GlyphIndicesFromCodePoints(codePoints);
		RenderEvents renderEvents = RenderEvents ?? Owner?.RenderEvents;
		if (renderEvents != null)
		{
			RenderTextEventArgs e = new RenderTextEventArgs(Owner)
			{
				Font = font,
				CodePointGlyphIndexPairs = array
			};
			renderEvents.OnRenderTextEvent(this, e);
			array = e.CodePointGlyphIndexPairs;
			array = e.CodePointGlyphIndexPairs;
			if (e.ReevaluateGlyphIndices)
			{
				codePoints = e.CodePointGlyphIndexPairs.Select((CodePointGlyphIndexPair x) => x.CodePoint).ToArray();
				array = openTypeDescriptor.GlyphIndicesFromCodePoints(codePoints);
			}
		}
		return FontHelper.MeasureString(array, font);
	}

	public XSize MeasureString(string text, XFont font)
	{
		return MeasureString(text, font, XStringFormats.Default);
	}

	public void DrawImage(XImage image, XPoint point)
	{
		DrawImage(image, point.X, point.Y);
	}

	public void DrawImage(XImage image, double x, double y)
	{
		if (image == null)
		{
			throw new ArgumentNullException("image");
		}
		CheckXPdfFormConsistence(image);
		_ = image.PointWidth;
		_ = image.PointHeight;
		_ = _drawGraphics;
		_renderer?.DrawImage(image, x, y, image.PointWidth, image.PointHeight);
	}

	public void DrawImage(XImage image, XRect rect)
	{
		DrawImage(image, rect.X, rect.Y, rect.Width, rect.Height);
	}

	public void DrawImage(XImage image, double x, double y, double width, double height)
	{
		if (image == null)
		{
			throw new ArgumentNullException("image");
		}
		CheckXPdfFormConsistence(image);
		_ = _drawGraphics;
		_renderer?.DrawImage(image, x, y, width, height);
	}

	public void DrawImage(XImage image, XRect destRect, XRect srcRect, XGraphicsUnit srcUnit)
	{
		if (image == null)
		{
			throw new ArgumentNullException("image");
		}
		CheckXPdfFormConsistence(image);
		_ = _drawGraphics;
		_renderer?.DrawImage(image, destRect, srcRect, srcUnit);
	}

	private void DrawMissingImageRect(XRect rect)
	{
	}

	private void CheckXPdfFormConsistence(XImage image)
	{
		if (!(image is XForm xForm))
		{
			return;
		}
		xForm.Finish();
		if (_renderer != null && _renderer is XGraphicsPdfRenderer)
		{
			if (xForm.Owner != null && xForm.Owner != ((XGraphicsPdfRenderer)_renderer).Owner)
			{
				throw new InvalidOperationException("A XPdfForm object is always bound to the document it was created for and cannot be drawn in the context of another document.");
			}
			if (xForm == ((XGraphicsPdfRenderer)_renderer)._form)
			{
				throw new InvalidOperationException("A XPdfForm cannot be drawn on itself.");
			}
		}
	}

	public void DrawBarCode(BarCode barcode, XPoint position)
	{
		barcode.Render(this, XBrushes.Black, null, position);
	}

	public void DrawBarCode(BarCode barcode, XBrush brush, XPoint position)
	{
		barcode.Render(this, brush, null, position);
	}

	public void DrawBarCode(BarCode barcode, XBrush brush, XFont font, XPoint position)
	{
		barcode.Render(this, brush, font, position);
	}

	public void DrawMatrixCode(MatrixCode matrixcode, XPoint position)
	{
		matrixcode.Render(this, XBrushes.Black, position);
	}

	public void DrawMatrixCode(MatrixCode matrixcode, XBrush brush, XPoint position)
	{
		matrixcode.Render(this, brush, position);
	}

	public XGraphicsState Save()
	{
		XGraphicsState xGraphicsState = null;
		if (TargetContext == XGraphicTargetContext.CORE || TargetContext == XGraphicTargetContext.NONE)
		{
			xGraphicsState = new XGraphicsState();
			InternalGraphicsState internalGraphicsState = new InternalGraphicsState(this, xGraphicsState);
			internalGraphicsState.Transform = _transform;
			_gsStack.Push(internalGraphicsState);
		}
		_renderer?.Save(xGraphicsState);
		return xGraphicsState;
	}

	public void Restore(XGraphicsState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		if (TargetContext == XGraphicTargetContext.CORE)
		{
			_gsStack.Restore(state.InternalState);
			_transform = state.InternalState.Transform;
		}
		_renderer?.Restore(state);
	}

	public void Restore()
	{
		if (_gsStack.Count == 0)
		{
			throw new InvalidOperationException("Cannot restore without preceding save operation.");
		}
		Restore(_gsStack.Current.State);
	}

	public XGraphicsContainer BeginContainer()
	{
		return BeginContainer(new XRect(0.0, 0.0, 1.0, 1.0), new XRect(0.0, 0.0, 1.0, 1.0), XGraphicsUnit.Point);
	}

	public XGraphicsContainer BeginContainer(XRect dstrect, XRect srcrect, XGraphicsUnit unit)
	{
		if (unit != XGraphicsUnit.Point)
		{
			throw new ArgumentException("The current implementation supports XGraphicsUnit.Point only.", "unit");
		}
		XGraphicsContainer xGraphicsContainer = null;
		if (TargetContext == XGraphicTargetContext.CORE)
		{
			xGraphicsContainer = new XGraphicsContainer();
		}
		if (xGraphicsContainer == null)
		{
			throw new InvalidOperationException("xContainer");
		}
		InternalGraphicsState internalGraphicsState = new InternalGraphicsState(this, xGraphicsContainer);
		internalGraphicsState.Transform = _transform;
		_gsStack.Push(internalGraphicsState);
		_renderer?.BeginContainer(xGraphicsContainer, dstrect, srcrect, unit);
		XMatrix transform = default;
		double num = dstrect.Width / srcrect.Width;
		double num2 = dstrect.Height / srcrect.Height;
		transform.TranslatePrepend(0.0 - srcrect.X, 0.0 - srcrect.Y);
		transform.ScalePrepend(num, num2);
		transform.TranslatePrepend(dstrect.X / num, dstrect.Y / num2);
		AddTransform(transform, XMatrixOrder.Prepend);
		return xGraphicsContainer;
	}

	public void EndContainer(XGraphicsContainer container)
	{
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		_gsStack.Restore(container.InternalState);
		_transform = container.InternalState.Transform;
		_renderer?.EndContainer(container);
	}

	public void TranslateTransform(double dx, double dy)
	{
		AddTransform(XMatrix.CreateTranslation(dx, dy), XMatrixOrder.Prepend);
	}

	public void TranslateTransform(double dx, double dy, XMatrixOrder order)
	{
		XMatrix transform = default;
		transform.TranslatePrepend(dx, dy);
		AddTransform(transform, order);
	}

	public void ScaleTransform(double scaleX, double scaleY)
	{
		AddTransform(XMatrix.CreateScaling(scaleX, scaleY), XMatrixOrder.Prepend);
	}

	public void ScaleTransform(double scaleX, double scaleY, XMatrixOrder order)
	{
		XMatrix transform = default;
		transform.ScalePrepend(scaleX, scaleY);
		AddTransform(transform, order);
	}

	public void ScaleTransform(double scaleXY)
	{
		ScaleTransform(scaleXY, scaleXY);
	}

	public void ScaleTransform(double scaleXY, XMatrixOrder order)
	{
		ScaleTransform(scaleXY, scaleXY, order);
	}

	public void ScaleAtTransform(double scaleX, double scaleY, double centerX, double centerY)
	{
		AddTransform(XMatrix.CreateScaling(scaleX, scaleY, centerX, centerY), XMatrixOrder.Prepend);
	}

	public void ScaleAtTransform(double scaleX, double scaleY, XPoint center)
	{
		AddTransform(XMatrix.CreateScaling(scaleX, scaleY, center.X, center.Y), XMatrixOrder.Prepend);
	}

	public void RotateTransform(double angle)
	{
		AddTransform(XMatrix.CreateRotationRadians(angle * (Math.PI / 180.0)), XMatrixOrder.Prepend);
	}

	public void RotateTransform(double angle, XMatrixOrder order)
	{
		XMatrix transform = default;
		transform.RotatePrepend(angle);
		AddTransform(transform, order);
	}

	public void RotateAtTransform(double angle, XPoint point)
	{
		AddTransform(XMatrix.CreateRotationRadians(angle * (Math.PI / 180.0), point.X, point.Y), XMatrixOrder.Prepend);
	}

	public void RotateAtTransform(double angle, XPoint point, XMatrixOrder order)
	{
		AddTransform(XMatrix.CreateRotationRadians(angle * (Math.PI / 180.0), point.X, point.Y), order);
	}

	public void ShearTransform(double shearX, double shearY)
	{
		AddTransform(XMatrix.CreateSkewRadians(shearX * (Math.PI / 180.0), shearY * (Math.PI / 180.0)), XMatrixOrder.Prepend);
	}

	public void ShearTransform(double shearX, double shearY, XMatrixOrder order)
	{
		AddTransform(XMatrix.CreateSkewRadians(shearX * (Math.PI / 180.0), shearY * (Math.PI / 180.0)), order);
	}

	public void SkewAtTransform(double shearX, double shearY, double centerX, double centerY)
	{
		AddTransform(XMatrix.CreateSkewRadians(shearX * (Math.PI / 180.0), shearY * (Math.PI / 180.0), centerX, centerY), XMatrixOrder.Prepend);
	}

	public void SkewAtTransform(double shearX, double shearY, XPoint center)
	{
		AddTransform(XMatrix.CreateSkewRadians(shearX * (Math.PI / 180.0), shearY * (Math.PI / 180.0), center.X, center.Y), XMatrixOrder.Prepend);
	}

	public void MultiplyTransform(XMatrix matrix)
	{
		AddTransform(matrix, XMatrixOrder.Prepend);
	}

	public void MultiplyTransform(XMatrix matrix, XMatrixOrder order)
	{
		AddTransform(matrix, order);
	}

	private void AddTransform(XMatrix transform, XMatrixOrder order)
	{
		XMatrix transform2 = _transform;
		transform2.Multiply(transform, order);
		_transform = transform2;
		transform2 = DefaultViewMatrix;
		transform2.Multiply(_transform, XMatrixOrder.Prepend);
		_ = TargetContext;
		_ = 1;
		_renderer?.AddTransform(transform, XMatrixOrder.Prepend);
	}

	public void IntersectClip(XRect rect)
	{
		XGraphicsPath xGraphicsPath = new XGraphicsPath();
		xGraphicsPath.AddRectangle(rect);
		IntersectClip(xGraphicsPath);
	}

	public void IntersectClip(XGraphicsPath path)
	{
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		_ = _drawGraphics;
		_renderer?.SetClip(path, XCombineMode.Intersect);
	}

	public void WriteComment(string comment)
	{
		if (comment == null)
		{
			throw new ArgumentNullException("comment");
		}
		_ = _drawGraphics;
		_renderer?.WriteComment(comment);
	}

	internal void DisassociateImage()
	{
		if (_associatedImage == null)
		{
			throw new InvalidOperationException("No image associated.");
		}
		Dispose();
	}

	internal void AppendToContentStream(string str)
	{
		if (_renderer is XGraphicsPdfRenderer xGraphicsPdfRenderer)
		{
			xGraphicsPdfRenderer.Append(str);
		}
	}
}
