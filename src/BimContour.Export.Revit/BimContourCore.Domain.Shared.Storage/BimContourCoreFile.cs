using BimContourCore.Storage.Shared;

namespace BimContourCore.Domain.Shared.Storage;

internal sealed class BimContourCoreFile : StorageFile
{
	private BimContourCoreFile(string name, string type, bool compressed, bool toCamelCase = false)
		: base(name, type, compressed, toCamelCase)
	{
	}

	public static IFullAccessStorageFile BimContourCoreResult(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreResult, compressed: true);
	}

	public static IFullAccessStorageFile BimContourCoreMeta(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreMeta, compressed: true);
	}

	public static IFullAccessStorageFile BimContourCoreMetaTree(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreMetaTree, compressed: true);
	}

	public static IFullAccessStorageFile BimContourCoreMetaParquet(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreMetaParquet, compressed: false);
	}

	public static IFullAccessStorageFile BimContourCoreGlb(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreGlb, compressed: true);
	}

	public static IFullAccessStorageFile BimContourCoreGeometryData(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreGeometryData, compressed: true);
	}

	public static IFullAccessStorageFile BimContourCoreExport(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreExport, compressed: true);
	}

	public static IReadonlyStorageFile BimContourCoreExportIgnoreCompressing(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreExport, compressed: false);
	}

	public static IFullAccessStorageFile BimContourCoreRoot(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreRoot, compressed: true);
	}

	public static IFullAccessStorageFile BimContourCoreRootTree(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreRootTree, compressed: false);
	}

	public static IFullAccessStorageFile BimContourCoreQueryTestResult(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreQueryTestResult, compressed: true);
	}

	public static IReadonlyStorageFile BimContourCoreQueryTestResultIgnoreCompressing(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreQueryTestResult, compressed: false);
	}

	public static IFullAccessStorageFile BimContourCoreMappingCache(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreMappingCache, compressed: true);
	}

	public static IFullAccessStorageFile BimContourCoreVarCache(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreVarCache, compressed: true);
	}

	public static IFullAccessStorageFile BimContourCoreModelTree(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreModelTree, compressed: true, toCamelCase: true);
	}

	public static IFullAccessStorageFile BimContourCoreModelViewData(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreModelViewData, compressed: false);
	}

	public static IReadonlyStorageFile BimContourCoreModelViewDataIgnoreCompressing(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreModelViewData, compressed: false);
	}

	public static IFullAccessStorageFile BimContourCoreModelViewImage(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreModelViewImage, compressed: false);
	}

	public static IReadonlyStorageFile BimContourCoreModelViewImageIgnoreCompressing(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreModelViewImage, compressed: false);
	}

	public static IFullAccessStorageFile BimContourCoreModelMark(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreModelMark, compressed: true, toCamelCase: true);
	}

	public static IFullAccessStorageFile ScopedLog(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.ScopedLog, compressed: true);
	}

	public static IFullAccessStorageFile BimContourCoreCompareResult(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreModelCompare, compressed: true, toCamelCase: true);
	}

	public static IFullAccessStorageFile BimContourCoreMarkerImage(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreMarkerImage, compressed: false);
	}

	public static IFullAccessStorageFile BimContourCorePdfFile(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCorePdfFile, compressed: false);
	}

	public static IFullAccessStorageFile BimContourCoreSource(string name)
	{
		return new BimContourCoreFile(name, BimContourCoreStorageTypes.BimContourCoreSource, compressed: false);
	}
}
