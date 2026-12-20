using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.ObjectExtending;

internal class ExtensionPropertyPolicyChecker : ITransientDependency
{
	public virtual async Task<bool> CheckPolicyAsync(ExtensionPropertyPolicyConfiguration policy)
	{
		if (!(await CheckAsync(policy.GlobalFeatures.Features, policy.GlobalFeatures.RequiresAll, CheckGlobalFeaturesAsync).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return false;
		}
		if (!(await CheckAsync(policy.Features.Features, policy.Features.RequiresAll, CheckFeaturesAsync).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return false;
		}
		return await CheckAsync(policy.Permissions.PermissionNames, policy.Permissions.RequiresAll, CheckPermissionsAsync).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected virtual async Task<bool> CheckAsync(string[] names, bool requiresAll, Func<string, Task<bool>> checkFunc)
	{
		if (names.IsNullOrEmpty())
		{
			return true;
		}
		bool hasAny = false;
		foreach (string arg in names)
		{
			if (!(await checkFunc(arg).ConfigureAwait(continueOnCapturedContext: false)))
			{
				if (requiresAll)
				{
					return false;
				}
				continue;
			}
			hasAny = true;
			if (!requiresAll)
			{
				break;
			}
		}
		return hasAny;
	}

	protected virtual Task<bool> CheckGlobalFeaturesAsync(string featureName)
	{
		return Task.FromResult(result: true);
	}

	protected virtual Task<bool> CheckFeaturesAsync(string featureName)
	{
		return Task.FromResult(result: true);
	}

	protected virtual Task<bool> CheckPermissionsAsync(string permissionName)
	{
		return Task.FromResult(result: true);
	}
}
