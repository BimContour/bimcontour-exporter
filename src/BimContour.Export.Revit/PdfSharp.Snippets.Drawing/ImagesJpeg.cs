using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class ImagesJpeg : Snippet
{
	public ImagesJpeg()
	{
		Title = "Drawing JPEG Images";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		XImage jpegImage = ImageHelper.GetJpegImage(ImageHelper.JpegImages.TruecolorNoAlpha);
		gfx.DrawImage(jpegImage, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		XImage jpegImage2 = ImageHelper.GetJpegImage(ImageHelper.JpegImages.GrayscaleNoAlpha);
		gfx.DrawImage(jpegImage2, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		XImage jpegImage3 = ImageHelper.GetJpegImage(ImageHelper.JpegImages.TruecolorA);
		gfx.DrawImage(jpegImage3, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		XImage jpegImage4 = ImageHelper.GetJpegImage(ImageHelper.JpegImages.GrayscaleA);
		gfx.DrawImage(jpegImage4, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		XImage jpegImage5 = ImageHelper.GetJpegImage(ImageHelper.JpegImages.Color8A);
		gfx.DrawImage(jpegImage5, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		XImage jpegImage6 = ImageHelper.GetJpegImage(ImageHelper.JpegImages.IndexedmonoA);
		gfx.DrawImage(jpegImage6, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		XImage jpegImage7 = ImageHelper.GetJpegImage(ImageHelper.JpegImages.Color4A);
		gfx.DrawImage(jpegImage7, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		XImage jpegImage8 = ImageHelper.GetJpegImage(ImageHelper.JpegImages.BlackwhiteA);
		jpegImage8.Interpolate = false;
		gfx.DrawImage(jpegImage8, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
	}
}
