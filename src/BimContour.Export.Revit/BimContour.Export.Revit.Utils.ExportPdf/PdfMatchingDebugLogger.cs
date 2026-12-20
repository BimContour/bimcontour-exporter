using System;
using System.Collections.Generic;
using System.Globalization;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Models.ExportPdf;
using BimContour.Export.Revit.Services.ExportPdf;
using NLog;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal static class PdfMatchingDebugLogger
{
	private const string Tag = "[PDF_MATCH_DBG]";

	private const double PdfPtPerFoot = 864.0;

	private static readonly string[] CornerLabels = new string[4] { "BL", "BR", "TR", "TL" };

	private static ILogger Logger => LogManager.LogFactory.GetCurrentClassLogger();

	public static void LogViewportGeometry(View view, Viewport viewport, ViewSheet sheet, PdfViewport pdfViewport)
	{
		Outline boxOutline = viewport.GetBoxOutline();
		double num = Math.Min(boxOutline.MinimumPoint.X, boxOutline.MaximumPoint.X);
		double num2 = Math.Max(boxOutline.MinimumPoint.X, boxOutline.MaximumPoint.X);
		double num3 = Math.Min(boxOutline.MinimumPoint.Y, boxOutline.MaximumPoint.Y);
		double num4 = Math.Max(boxOutline.MinimumPoint.Y, boxOutline.MaximumPoint.Y);
		BoundingBoxUV outline = view.Outline;
		BoundingBoxUV outline2 = sheet.Outline;
		Logger.Info("{0} --- Геометрия viewport/вида «{1}» на листе {2} ---", "[PDF_MATCH_DBG]", view.Name, sheet.SheetNumber);
		Logger.Info("{0} Viewport.GetBoxOutline (ft, лист): X=[{1:F6}..{2:F6}] Y=[{3:F6}..{4:F6}] size={5:F6}x{6:F6}", "[PDF_MATCH_DBG]", num, num2, num3, num4, num2 - num, num4 - num3);
		Logger.Info("{0} Viewport corners после padding {1:F4} ft: BL=({2:F6},{3:F6}) BR=({4:F6},{5:F6}) TR=({6:F6},{7:F6}) TL=({8:F6},{9:F6})", "[PDF_MATCH_DBG]", 0.01, num + 0.01, num3 + 0.01, num2 - 0.01, num3 + 0.01, num2 - 0.01, num4 - 0.01, num + 0.01, num4 - 0.01);
		Logger.Info("{0} View.Outline (UV, view space): U=[{1:F6}..{2:F6}] V=[{3:F6}..{4:F6}] scale=1:{5}", "[PDF_MATCH_DBG]", outline.Min.U, outline.Max.U, outline.Min.V, outline.Max.V, view.Scale);
		Logger.Info("{0} View axes: Origin=({1:F6},{2:F6},{3:F6}) Right=({4:F6},{5:F6},{6:F6}) Up=({7:F6},{8:F6},{9:F6}) ViewDir=({10:F6},{11:F6},{12:F6})", "[PDF_MATCH_DBG]", view.Origin.X, view.Origin.Y, view.Origin.Z, view.RightDirection.X, view.RightDirection.Y, view.RightDirection.Z, view.UpDirection.X, view.UpDirection.Y, view.UpDirection.Z, view.ViewDirection.X, view.ViewDirection.Y, view.ViewDirection.Z);
		Logger.Info("{0} sheet.Outline (ft): U=[{1:F6}..{2:F6}] V=[{3:F6}..{4:F6}] size={5:F6}x{6:F6} pt@864={7:F2}x{8:F2}", "[PDF_MATCH_DBG]", outline2.Min.U, outline2.Max.U, outline2.Min.V, outline2.Max.V, outline2.Max.U - outline2.Min.U, outline2.Max.V - outline2.Min.V, (outline2.Max.U - outline2.Min.U) * 864.0, (outline2.Max.V - outline2.Min.V) * 864.0);
		if (pdfViewport?.RotateMatrix != null && pdfViewport.RotateMatrix.Length >= 9)
		{
			float[] rotateMatrix = pdfViewport.RotateMatrix;
			Logger.Info("{0} RotateMatrix (shared coords): R=[{1:F6},{2:F6},{3:F6}] U=[{4:F6},{5:F6},{6:F6}] V=[{7:F6},{8:F6},{9:F6}]", "[PDF_MATCH_DBG]", rotateMatrix[0], rotateMatrix[1], rotateMatrix[2], rotateMatrix[3], rotateMatrix[4], rotateMatrix[5], rotateMatrix[6], rotateMatrix[7], rotateMatrix[8]);
		}
	}

	public static void LogFullMatching(string pdfPath, ViewSheet sheet, PdfViewport pdfViewport)
	{
		if (pdfViewport?.PointsForMatching == null || pdfViewport.PointsForMatching.Count == 0)
		{
			Logger.Info("{0} Нет точек сопоставления для вида «{1}».", "[PDF_MATCH_DBG]", pdfViewport?.Name);
			return;
		}
		ReadPageSizePt(pdfPath, out var widthPt, out var heightPt);
		BoundingBoxUV outline = sheet.Outline;
		double u = outline.Min.U;
		double u2 = outline.Max.U;
		double v = outline.Min.V;
		double v2 = outline.Max.V;
		double num = u2 - u;
		double num2 = v2 - v;
		Logger.Info("{0} ========== Сводка сопоставления: лист {1} ({2}), вид «{3}», scale=1:{4}, type={5} ==========", "[PDF_MATCH_DBG]", sheet.SheetNumber, sheet.Name, pdfViewport.Name, pdfViewport.Scale, pdfViewport.Type);
		Logger.Info("{0} PDF файл: {1}", "[PDF_MATCH_DBG]", pdfPath ?? "(null)");
		Logger.Info("{0} Границы PDF (pt): W={1:F4} H={2:F4} | Границы листа (ft): W={3:F6} H={4:F6} | лист×864 (pt): W={5:F4} H={6:F4} | ΔPDF-лист×864: ΔW={7:F4} ΔH={8:F4}", "[PDF_MATCH_DBG]", widthPt, heightPt, num, num2, num * 864.0, num2 * 864.0, widthPt - num * 864.0, heightPt - num2 * 864.0);
		double argument = (double)pdfViewport.Scale / 864.0;
		Logger.Info("{0} Клиентская формула pt→model: scale/864 = {1:F8} ft/pt (scale={2}, 864=72×12)", "[PDF_MATCH_DBG]", argument, pdfViewport.Scale);
		PointForMatching pointForMatching = pdfViewport.PointsForMatching[0];
		double valueOrDefault = (pointForMatching?.PointOnSheet?.X).GetValueOrDefault();
		double valueOrDefault2 = (pointForMatching?.PointOnSheet?.Y).GetValueOrDefault();
		double valueOrDefault3 = (pointForMatching?.PdfPoint?.XPt).GetValueOrDefault();
		double valueOrDefault4 = (pointForMatching?.PdfPoint?.YPt).GetValueOrDefault();
		Logger.Info("{0} --- Точки по углам (BL, BR, TR, TL) ---", "[PDF_MATCH_DBG]");
		for (int i = 0; i < pdfViewport.PointsForMatching.Count; i++)
		{
			PointForMatching pointForMatching2 = pdfViewport.PointsForMatching[i];
			string text = ((i < CornerLabels.Length) ? CornerLabels[i] : i.ToString(CultureInfo.InvariantCulture));
			double num3 = pointForMatching2.PointOnSheet?.X ?? double.NaN;
			double num4 = pointForMatching2.PointOnSheet?.Y ?? double.NaN;
			double num5 = pointForMatching2.RevitPoint?.X ?? double.NaN;
			double num6 = pointForMatching2.RevitPoint?.Y ?? double.NaN;
			double num7 = pointForMatching2.RevitPoint?.Z ?? double.NaN;
			double num8 = pointForMatching2.Point3d.X;
			double num9 = pointForMatching2.Point3d.Y;
			double num10 = pointForMatching2.Point3d.Z;
			double num11 = pointForMatching2.PdfPoint?.XPt ?? double.NaN;
			double num12 = pointForMatching2.PdfPoint?.YPt ?? double.NaN;
			double num13 = ((num > 0.0) ? ((num3 - u) / num) : double.NaN);
			double num14 = ((num2 > 0.0) ? ((num4 - v) / num2) : double.NaN);
			double num15 = ((widthPt > 0.0) ? (num11 / widthPt) : double.NaN);
			double num16 = ((heightPt > 0.0) ? (num12 / heightPt) : double.NaN);
			double num17 = (num3 - u) * 864.0;
			double num18 = (num4 - v) * 864.0;
			double num19 = num11;
			double num20 = num12;
			Logger.Info("{0} [{1}] Revit3D=({2:F6},{3:F6},{4:F6}) Shared3D=({5:F6},{6:F6},{7:F6}) SheetFt=({8:F6},{9:F6}) nu={10:F8} nv={11:F8}", "[PDF_MATCH_DBG]", text, num5, num6, num7, num8, num9, num10, num3, num4, num13, num14);
			Logger.Info("{0} [{1}] PDFpt=({2:F4},{3:F4}) pdfNorm=({4:F8},{5:F8}) Viewer2D=({6:F4},{7:F4}) Sheet×864pt=({8:F4},{9:F4}) ΔPDF-Sheet864=({10:F4},{11:F4})", "[PDF_MATCH_DBG]", text, num11, num12, num15, num16, num19, num20, num17, num18, num11 - num17, num12 - num18);
			if (i > 0 && !double.IsNaN(num3) && !double.IsNaN(num11))
			{
				double num21 = num3 - valueOrDefault;
				double num22 = num4 - valueOrDefault2;
				double num23 = num11 - valueOrDefault3;
				double num24 = num12 - valueOrDefault4;
				double? num25 = ((Math.Abs(num21) > 1E-09) ? new double?(num23 / num21) : ((double?)null));
				double? num26 = ((Math.Abs(num22) > 1E-09) ? new double?(num24 / num22) : ((double?)null));
				Logger.Info("{0} [{1}] Относительно BL: ΔSheet=({2:F6},{3:F6}) ΔPDF=({4:F4},{5:F4}) scaleX=ΔPDF/ΔSheet={6} scaleY={7} (const ⇒ пропорц.)", "[PDF_MATCH_DBG]", text, num21, num22, num23, num24, num25.HasValue ? num25.Value.ToString("F4", CultureInfo.InvariantCulture) : "n/a", num26.HasValue ? num26.Value.ToString("F4", CultureInfo.InvariantCulture) : "n/a");
				Logger.Info("{0} [{1}] Проверка nu/nv↔pdfNorm: Δnu={2:F8} Δnv={3:F8} (0 ⇒ линейное соотв.)", "[PDF_MATCH_DBG]", text, num15 - num13, num16 - num14);
			}
		}
		LogProportionalitySummary(pdfViewport, widthPt, heightPt, u, v, num, num2);
	}

	private static void LogProportionalitySummary(PdfViewport pdfViewport, double pdfWidthPt, double pdfHeightPt, double su0, double sv0, double sheetWidthFt, double sheetHeightFt)
	{
		if (pdfViewport.PointsForMatching.Count >= 4)
		{
			List<PointForMatching> pointsForMatching = pdfViewport.PointsForMatching;
			double num = (pointsForMatching[0].PointOnSheet.X - su0) / sheetWidthFt;
			double num2 = (pointsForMatching[0].PointOnSheet.Y - sv0) / sheetHeightFt;
			double num3 = pointsForMatching[0].PdfPoint.XPt / pdfWidthPt;
			double num4 = pointsForMatching[0].PdfPoint.YPt / pdfHeightPt;
			Logger.Info("{0} --- Пропорциональность PDF↔viewer (нормализованные координаты от BL) ---", "[PDF_MATCH_DBG]");
			for (int i = 1; i < 4; i++)
			{
				PointForMatching pointForMatching = pointsForMatching[i];
				double num5 = (pointForMatching.PointOnSheet.X - su0) / sheetWidthFt;
				double num6 = (pointForMatching.PointOnSheet.Y - sv0) / sheetHeightFt;
				double num7 = pointForMatching.PdfPoint.XPt / pdfWidthPt;
				double num8 = pointForMatching.PdfPoint.YPt / pdfHeightPt;
				double num9 = num5 - num;
				double num10 = num6 - num2;
				double num11 = num7 - num3;
				double num12 = num8 - num4;
				double? num13 = ((Math.Abs(num9) > 1E-09) ? new double?(num11 / num9) : ((double?)null));
				double? num14 = ((Math.Abs(num10) > 1E-09) ? new double?(num12 / num10) : ((double?)null));
				string text = ((i < CornerLabels.Length) ? CornerLabels[i] : i.ToString(CultureInfo.InvariantCulture));
				Logger.Info("{0} [{1}] relSheet=({2:F8},{3:F8}) relPdfNorm=({4:F8},{5:F8}) ratio=({6},{7}) (ratio≈1 ⇒ пропорц. совпадает с листом)", "[PDF_MATCH_DBG]", text, num9, num10, num11, num12, num13.HasValue ? num13.Value.ToString("F6", CultureInfo.InvariantCulture) : "n/a", num14.HasValue ? num14.Value.ToString("F6", CultureInfo.InvariantCulture) : "n/a");
			}
			Logger.Info("{0} ========== Конец сводки для «{1}» ==========", "[PDF_MATCH_DBG]", pdfViewport.Name);
		}
	}

	private static void ReadPageSizePt(string pdfPath, out double widthPt, out double heightPt)
	{
		PdfExportRunner.ReadPageSizePt(pdfPath, out widthPt, out heightPt);
	}
}
