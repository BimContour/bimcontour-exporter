using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class ImagesPng : Snippet
{
	public ImagesPng()
	{
		Title = "Drawing PNG Images";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		XImage pngImage = ImageHelper.GetPngImage(ImageHelper.PngImages.TruecolorAlpha);
		gfx.DrawImage(pngImage, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		XImage pngImage2 = ImageHelper.GetPngImage(ImageHelper.PngImages.GrayscaleAlpha);
		gfx.DrawImage(pngImage2, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		XImage pngImage3 = ImageHelper.GetPngImage(ImageHelper.PngImages.TruecolorA);
		gfx.DrawImage(pngImage3, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		XImage pngImage4 = ImageHelper.GetPngImage(ImageHelper.PngImages.GrayscaleA);
		gfx.DrawImage(pngImage4, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		XImage pngImage5 = ImageHelper.GetPngImage(ImageHelper.PngImages.Color8A);
		gfx.DrawImage(pngImage5, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		XImage pngImage6 = ImageHelper.GetPngImage(ImageHelper.PngImages.IndexedmonoA);
		gfx.DrawImage(pngImage6, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		XImage pngImage7 = ImageHelper.GetPngImage(ImageHelper.PngImages.Color4A);
		gfx.DrawImage(pngImage7, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		XImage pngImage8 = ImageHelper.GetPngImage(ImageHelper.PngImages.BlackwhiteA);
		pngImage8.Interpolate = false;
		gfx.DrawImage(pngImage8, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
	}
}
