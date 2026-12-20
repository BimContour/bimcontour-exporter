namespace PdfSharp.Charting.Renderers;

internal abstract class Renderer
{
	protected RendererParameters _rendererParms;

	internal Renderer(RendererParameters rendererParms)
	{
		_rendererParms = rendererParms;
	}

	internal virtual RendererInfo? Init()
	{
		return null;
	}

	internal virtual void Format()
	{
	}

	internal abstract void Draw();
}
