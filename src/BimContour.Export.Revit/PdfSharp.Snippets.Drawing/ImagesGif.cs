using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal class ImagesGif : Snippet
{
	public ImagesGif()
	{
		Title = "Drawing GIF Images";
	}

	public override void RenderSnippet(XGraphics gfx)
	{
		BeginBox(gfx, 1, BoxOptions.Tile);
		XImage gifImage = ImageHelper.GetGifImage(ImageHelper.GifImages.TruecolorTransparency);
		gfx.DrawImage(gifImage, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 2, BoxOptions.Tile);
		XImage gifImage2 = ImageHelper.GetGifImage(ImageHelper.GifImages.GrayscaleTransparency);
		gfx.DrawImage(gifImage2, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 3, BoxOptions.Tile);
		XImage gifImage3 = ImageHelper.GetGifImage(ImageHelper.GifImages.TruecolorA);
		gfx.DrawImage(gifImage3, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 4, BoxOptions.Tile);
		XImage gifImage4 = ImageHelper.GetGifImage(ImageHelper.GifImages.GrayscaleA);
		gfx.DrawImage(gifImage4, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 5, BoxOptions.Tile);
		XImage gifImage5 = ImageHelper.GetGifImage(ImageHelper.GifImages.Color8A);
		gfx.DrawImage(gifImage5, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 6, BoxOptions.Tile);
		XImage gifImage6 = ImageHelper.GetGifImage(ImageHelper.GifImages.IndexedmonoA);
		gfx.DrawImage(gifImage6, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 7, BoxOptions.Tile);
		XImage gifImage7 = ImageHelper.GetGifImage(ImageHelper.GifImages.Color4A);
		gfx.DrawImage(gifImage7, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
		BeginBox(gfx, 8, BoxOptions.Tile);
		XImage gifImage8 = ImageHelper.GetGifImage(ImageHelper.GifImages.BlackwhiteA);
		gifImage8.Interpolate = false;
		gfx.DrawImage(gifImage8, 68.0, 18.0, 114.0, 114.0);
		EndBox(gfx);
	}
}
