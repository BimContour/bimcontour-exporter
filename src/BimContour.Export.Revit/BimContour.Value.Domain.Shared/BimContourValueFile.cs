using BimContourCore.Storage.Shared;

namespace BimContour.Value.Domain.Shared;

internal sealed class BimContourValueFile : StorageFile
{
	private BimContourValueFile(string name, string type, bool compressed, bool toCamelCase = false)
		: base(name, type, compressed, toCamelCase)
	{
	}

	public static IFullAccessStorageFile BimContourValueAnalysis(string name)
	{
		return new BimContourValueFile(name, BimContourValueStorageTypes.Analysis, compressed: true);
	}

	public static IReadonlyStorageFile BimContourValueAnalysisIgnoreCompressing(string name)
	{
		return new BimContourValueFile(name, BimContourValueStorageTypes.Analysis, compressed: false);
	}

	public static IFullAccessStorageFile BimContourValueAnalysisParquetIgnoreCompressing(string name)
	{
		return new BimContourValueFile(name, BimContourValueStorageTypes.AnalysisParquet, compressed: false);
	}

	public static IFullAccessStorageFile BimContourValueExportTemplate(string name)
	{
		return new BimContourValueFile(name, BimContourValueStorageTypes.ExportTemplate, compressed: true);
	}

	public static IFullAccessStorageFile BimContourValueImportJsonEx(string name, bool compressFile = true)
	{
		return new BimContourValueFile(name, BimContourValueStorageTypes.ImportJsonEx, compressFile);
	}

	public static IFullAccessStorageFile BimContourValueImportJson(string name)
	{
		return new BimContourValueFile(name, BimContourValueStorageTypes.ImportJsonEx, compressed: true);
	}

	public static IFullAccessStorageFile BimContourValueImportExcelExtended(string name)
	{
		return new BimContourValueFile(name, BimContourValueStorageTypes.ImportJsonEx, compressed: true);
	}

	public static IFullAccessStorageFile BimContourValueImportExcelTags(string name)
	{
		return new BimContourValueFile(name, BimContourValueStorageTypes.ImportJsonEx, compressed: true);
	}

	public static IFullAccessStorageFile BimContourValueExportAnalysisXml(string name)
	{
		return new BimContourValueFile(name, BimContourValueStorageTypes.AnalysisXml, compressed: true);
	}

	public static IFullAccessStorageFile BimContourValueComparedAnalysis(string name)
	{
		return new BimContourValueFile(name, BimContourValueStorageTypes.ComparedAnalysis, compressed: true);
	}

	public static IReadonlyStorageFile BimContourValueComparedAnalysisIgnoreCompressing(string name)
	{
		return new BimContourValueFile(name, BimContourValueStorageTypes.ComparedAnalysis, compressed: false);
	}

	public static IFullAccessStorageFile BimContourValueComparedAnalysisParquetIgnoreCompressing(string name)
	{
		return new BimContourValueFile(name, BimContourValueStorageTypes.ComparedAnalysisParquet, compressed: false);
	}

	public static IFullAccessStorageFile BimContourValueAnalysisElementsTreeEdm(string name)
	{
		return new BimContourValueFile(name, BimContourValueStorageTypes.AnalysisElementsTreeEdm, compressed: true);
	}
}
