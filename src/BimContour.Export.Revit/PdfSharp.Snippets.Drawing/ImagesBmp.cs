using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class ImagesBmp : Snippet
{
	public ImagesBmp()
	{
		Title = "Drawing Windows Bitmap Images";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Box);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		XImage bmpImage = ImageHelper.GetBmpImage(ImageHelper.BmpImages.TruecolorA);
		gfx.DrawImage(bmpImage, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		XImage bmpImage2 = ImageHelper.GetBmpImage(ImageHelper.BmpImages.GrayscaleA);
		gfx.DrawImage(bmpImage2, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		XImage bmpImage3 = ImageHelper.GetBmpImage(ImageHelper.BmpImages.Color8A);
		gfx.DrawImage(bmpImage3, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		XImage bmpImage4 = ImageHelper.GetBmpImage(ImageHelper.BmpImages.IndexedmonoA);
		gfx.DrawImage(bmpImage4, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		XImage bmpImage5 = ImageHelper.GetBmpImage(ImageHelper.BmpImages.Color4A);
		gfx.DrawImage(bmpImage5, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		XImage bmpImage6 = ImageHelper.GetBmpImage(ImageHelper.BmpImages.BlackwhiteA);
		bmpImage6.Interpolate = false;
		gfx.DrawImage(bmpImage6, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
	}
}
