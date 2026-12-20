using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal sealed class IEnumerableCallSite : ServiceCallSite
{
	internal Type ItemType { get; }

	internal ServiceCallSite[] ServiceCallSites { get; }

	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EUnconditionalSuppressMessage("AotAnalysis", "IL3050:RequiresDynamicCode", Justification = "When ServiceProvider.VerifyAotCompatibility is true, which it is by default when PublishAot=true, CallSiteFactory ensures ItemType is not a ValueType.")]
	public override Type ServiceType => typeof(IEnumerable<>).MakeGenericType(ItemType);

	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EUnconditionalSuppressMessage("AotAnalysis", "IL3050:RequiresDynamicCode", Justification = "When ServiceProvider.VerifyAotCompatibility is true, which it is by default when PublishAot=true, CallSiteFactory ensures ItemType is not a ValueType.")]
	public override Type ImplementationType => ItemType.MakeArrayType();

	public override CallSiteKind Kind { get; } = CallSiteKind.IEnumerable;

	public IEnumerableCallSite(ResultCache cache, Type itemType, ServiceCallSite[] serviceCallSites, object? serviceKey = null)
		: base(cache, serviceKey)
	{
		ItemType = itemType;
		ServiceCallSites = serviceCallSites;
	}
}
