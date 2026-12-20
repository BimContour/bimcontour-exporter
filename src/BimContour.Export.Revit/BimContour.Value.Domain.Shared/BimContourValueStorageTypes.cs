using BimContourCore.Storage.Shared;

namespace BimContour.Value.Domain.Shared;

internal sealed class BimContourValueStorageTypes : StorageTypesBase<BimContourValueStorageTypes>
{
	[StorageType]
	public static string Analysis => "bimcontour-value-analysis";

	[StorageType]
	public static string AnalysisXml => "bimcontour-value-analysis-xml";

	[StorageType]
	public static string AnalysisParquet => "bimcontour-value-analysis-parquet";

	[StorageType]
	internal static string ComparedAnalysis => "bimcontour-value-compared-analysis";

	[StorageType]
	internal static string ComparedAnalysisParquet => "bimcontour-value-compared-analysis-parquet";

	[StorageType]
	internal static string ImportJsonEx => "bimcontour-value-importjsonex";

	[StorageType]
	internal static string AnalysisElementsTreeEdm => "bimcontour-value-analysis-elements-tree-edm";

	[StorageType]
	public static string ExportTemplate => "bimcontour-value-export-template";
}
