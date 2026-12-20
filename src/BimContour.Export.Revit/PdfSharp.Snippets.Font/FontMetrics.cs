using System;
using System.Collections.Generic;
using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Font;

internal class FontMetrics : Feature
{
	public static void TestFontMetrics()
	{
		new List<string> { "Segoe WP", "Calibri", "Arial", "Times New Roman", "Segoe UI", "Consolas", "Verdana" };
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		bool flag = true;
		foreach (string item in list)
		{
			int num = 16;
			XFont xFont;
			try
			{
				xFont = new XFont(item, num);
			}
			catch (Exception)
			{
				if (!flag)
				{
					throw;
				}
				list2.Add(item);
				continue;
			}
			int unitsPerEm = xFont.Metrics.UnitsPerEm;
			int ascent = xFont.Metrics.Ascent;
			int descent = xFont.Metrics.Descent;
			int lineSpacing = xFont.Metrics.LineSpacing;
			xFont.FontFamily.GetEmHeight(xFont.Style);
			xFont.FontFamily.GetCellAscent(xFont.Style);
			xFont.FontFamily.GetCellDescent(xFont.Style);
			xFont.FontFamily.GetLineSpacing(xFont.Style);
			int num2 = ascent + descent;
			int num3 = num2 - unitsPerEm;
			int num4 = lineSpacing - num2;
			double num5 = xFont.Size / (double)unitsPerEm;
			xFont.GetHeight();
		}
	}
}
