using BimContourCore.Storage.Shared;

namespace BimContourCore.Domain.Shared.Storage;

internal sealed class BimContourCoreStorageTypes : StorageTypesBase<BimContourCoreStorageTypes>
{
	[StorageType]
	public static string BimContourCoreResult => "bimcontour-result";

	[StorageType]
	public static string BimContourCoreMeta => "bimcontour-meta";

	[StorageType]
	public static string BimContourCoreMetaTree => "bimcontour-meta-tree";

	[StorageType]
	public static string BimContourCoreMetaParquet => "bimcontour-meta-parquet";

	[StorageType]
	public static string BimContourCoreGlb => "bimcontour-glb";

	[StorageType]
	public static string BimContourCoreGeometryData => "bimcontour-geomdata";

	[StorageType]
	internal static string BimContourCoreExport => "bimcontour-export";

	[StorageType]
	internal static string BimContourCoreRoot => "bimcontour-root";

	[StorageType]
	public static string BimContourCoreRootTree => "bimcontour-root-tree";

	[StorageType]
	internal static string BimContourCoreQueryTestResult => "bimcontour-query-test-result";

	[StorageType]
	public static string BimContourCoreMappingCache => "bimcontour-mapping-cache";

	[StorageType]
	public static string BimContourCoreVarCache => "bimcontour-var-cache";

	[StorageType]
	public static string BimContourCoreModelTree => "bimcontour-model-tree";

	[StorageType]
	public static string BimContourCoreModelViewData => "bimcontour-model-view-data";

	[StorageType]
	public static string BimContourCoreModelViewImage => "bimcontour-model-view-image";

	[StorageType]
	public static string BimContourCoreModelMark => "bimcontour-model-marks";

	[StorageType]
	public static string ScopedLog => "bimcontour-scoped-log";

	[StorageType]
	public static string BimContourCoreModelCompare => "bimcontour-model-compare";

	[StorageType]
	public static string BimContourCoreMarkerImage => "bimcontour-marker-image";

	[StorageType]
	public static string BimContourCorePdfFile => "bimcontour-pdf";

	[StorageType]
	public static string BimContourCoreSource => "bimcontour-model-source";
}
