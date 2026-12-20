using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class ImagesMisc : Snippet
{
	public ImagesMisc()
	{
		Title = "Draw diverse Images";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		XImage pngImage = ImageHelper.GetPngImage(ImageHelper.PngImages.Windows7Problem);
		gfx.DrawImage(pngImage, 28.0, 18.0, 152.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		XImage jpegImage = ImageHelper.GetJpegImage(ImageHelper.JpegImages.Windows7Problem);
		gfx.DrawImage(jpegImage, 28.0, 18.0, 152.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Box);
		XImage pngImage2 = ImageHelper.GetPngImage(ImageHelper.PngImages.Color4A);
		pngImage2.Interpolate = true;
		gfx.DrawImage(pngImage2, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Box);
		XImage pngImage3 = ImageHelper.GetPngImage(ImageHelper.PngImages.Color4A);
		pngImage3.Interpolate = false;
		gfx.DrawImage(pngImage3, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Box);
		XImage pngImage4 = ImageHelper.GetPngImage(ImageHelper.PngImages.BlackwhiteA);
		pngImage4.Interpolate = true;
		gfx.DrawImage(pngImage4, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Box);
		XImage pngImage5 = ImageHelper.GetPngImage(ImageHelper.PngImages.BlackwhiteA);
		pngImage5.Interpolate = false;
		gfx.DrawImage(pngImage5, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Fill);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Fill);
		EndBox(gfx);
	}

	public void RenderTestPage2(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		XImage jpegImage = ImageHelper.GetJpegImage(ImageHelper.JpegImages.Balloons_CMYK);
		gfx.DrawImage(jpegImage, 28.0, 18.0, 151.7110266159696, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		XImage tiffImage = ImageHelper.GetTiffImage(ImageHelper.TiffImages.Rose_RGB8);
		gfx.DrawImage(tiffImage, 28.0, 18.0, 142.6325581395349, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Box);
		XImage jpegImage2 = ImageHelper.GetJpegImage(ImageHelper.JpegImages.PowerBooks_CMYK);
		gfx.DrawImage(jpegImage2, 28.0, 18.0, 142.6325581395349, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Box);
		XImage bmpImage = ImageHelper.GetBmpImage(ImageHelper.BmpImages.Test_OS2);
		gfx.DrawImage(bmpImage, 28.0, 18.0, 162.4022346368715, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Box);
		XImage gifImage = ImageHelper.GetGifImage(ImageHelper.GifImages.Image009);
		gfx.DrawImage(gifImage, 28.0, 18.0, 152.0, 18.248901903367496);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		XImage gifImage2 = ImageHelper.GetGifImage(ImageHelper.GifImages.Image009);
		gfx.DrawImage(gifImage2, 28.0, 18.0, 152.0, 18.248901903367496);
		EndBox(gfx);
	}
}
