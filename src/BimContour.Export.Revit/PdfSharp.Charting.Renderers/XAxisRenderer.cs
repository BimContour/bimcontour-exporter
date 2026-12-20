namespace PdfSharp.Charting.Renderers;

internal abstract class XAxisRenderer : AxisRenderer
{
	internal XAxisRenderer(RendererParameters parameters)
		: base(parameters)
	{
	}

	protected override string GetDefaultTickLabelsFormat()
	{
		return "0";
	}
}
