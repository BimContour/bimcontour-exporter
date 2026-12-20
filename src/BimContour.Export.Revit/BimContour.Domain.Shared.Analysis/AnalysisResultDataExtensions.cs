using System;
using BimContourCore.Domain.Shared.Storage;
using Volo.Abp;
using Volo.Abp.Validation;

namespace BimContour.Domain.Shared.Analysis;

internal static class AnalysisResultDataExtensions
{
	public static bool HasData(this IAnalysisResult analysis, string storageType)
	{
		Guid[] array = DataIds(analysis, storageType);
		return array != null && array.Length != 0;
	}

	public static string DataName(this IAnalysisResult analysis, string storageType)
	{
		Guid[] array = DataIds(analysis, storageType);
		return (array != null && array.Length != 0) ? array[0].ToString() : null;
	}

	public static string RequireDataName(this IAnalysisResult analysis, string storageType)
	{
		return analysis.DataName(storageType) ?? throw new BusinessException(null, $"Analysis {analysis.Id} has no '{storageType}' data");
	}

	private static Guid[] DataIds(IAnalysisResult analysis, string storageType)
	{
		if (storageType == BimContourCoreStorageTypes.BimContourCoreMeta)
		{
			return analysis.Meta;
		}
		if (storageType == BimContourCoreStorageTypes.BimContourCoreGlb)
		{
			return analysis.Glb;
		}
		if (storageType == BimContourCoreStorageTypes.BimContourCoreGeometryData)
		{
			return analysis.GeomData;
		}
		throw new AbpValidationException("'" + storageType + "' is not an analysis data type");
	}
}
