using System;
using System.Collections.Generic;

namespace Volo.Abp.Aspects;

internal static class AbpCrossCuttingConcerns
{
	public const string Auditing = "AbpAuditing";

	public const string UnitOfWork = "AbpUnitOfWork";

	public const string FeatureChecking = "AbpFeatureChecking";

	public const string GlobalFeatureChecking = "AbpGlobalFeatureChecking";

	public static void AddApplied(object obj, params string[] concerns)
	{
		if (concerns.IsNullOrEmpty())
		{
			throw new ArgumentNullException("concerns", "concerns should be provided!");
		}
		(obj as IAvoidDuplicateCrossCuttingConcerns)?.AppliedCrossCuttingConcerns.AddRange(concerns);
	}

	public static void RemoveApplied(object obj, params string[] concerns)
	{
		if (concerns.IsNullOrEmpty())
		{
			throw new ArgumentNullException("concerns", "concerns should be provided!");
		}
		if (!(obj is IAvoidDuplicateCrossCuttingConcerns avoidDuplicateCrossCuttingConcerns))
		{
			return;
		}
		foreach (string concern in concerns)
		{
			avoidDuplicateCrossCuttingConcerns.AppliedCrossCuttingConcerns.RemoveAll((string c) => c == concern);
		}
	}

	public static bool IsApplied(object? obj, string concern)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (concern == null)
		{
			throw new ArgumentNullException("concern");
		}
		return (obj as IAvoidDuplicateCrossCuttingConcerns)?.AppliedCrossCuttingConcerns.Contains(concern) ?? false;
	}

	public static IDisposable Applying(object obj, params string[] concerns)
	{
		AddApplied(obj, concerns);
		return new DisposeAction<(object, string[])>(((object, string[]) state) =>
		{
			var (obj2, concerns2) = state;
			RemoveApplied(obj2, concerns2);
		}, (obj, concerns));
	}

	public static string[] GetApplieds(object obj)
	{
		if (!(obj is IAvoidDuplicateCrossCuttingConcerns avoidDuplicateCrossCuttingConcerns))
		{
			return new string[0];
		}
		return avoidDuplicateCrossCuttingConcerns.AppliedCrossCuttingConcerns.ToArray();
	}
}
