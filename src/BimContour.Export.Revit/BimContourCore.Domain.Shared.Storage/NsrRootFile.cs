using System;
using BimContourCore.Storage.Shared;

namespace BimContourCore.Domain.Shared.Storage;

internal static class NsrRootFile
{
	public const string Suffix = "_nsr-bundle";

	public static IFullAccessStorageFile For(Guid analysisId)
	{
		return BimContourCoreFile.BimContourCoreResult(analysisId.ToString() + "_nsr-bundle");
	}
}
