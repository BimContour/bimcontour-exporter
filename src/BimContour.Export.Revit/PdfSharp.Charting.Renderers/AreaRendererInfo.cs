using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal abstract class AreaRendererInfo : RendererInfo
{
	private XRect _rect;

	public virtual double X
	{
		get
		{
			return _rect.X;
		}
		set
		{
			_rect.X = value;
		}
	}

	public virtual double Y
	{
		get
		{
			return _rect.Y;
		}
		set
		{
			_rect.Y = value;
		}
	}

	public virtual double Width
	{
		get
		{
			return _rect.Width;
		}
		set
		{
			_rect.Width = value;
		}
	}

	public virtual double Height
	{
		get
		{
			return _rect.Height;
		}
		set
		{
			_rect.Height = value;
		}
	}

	public XSize Size
	{
		get
		{
			return _rect.Size;
		}
		set
		{
			_rect.Size = value;
		}
	}

	public XRect Rect
	{
		get
		{
			return _rect;
		}
		set
		{
			_rect = value;
		}
	}
}
