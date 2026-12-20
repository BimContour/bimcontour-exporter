using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal sealed class CallSiteValidator : CallSiteVisitor<CallSiteValidator.CallSiteValidatorState, Type?>
{
	internal struct CallSiteValidatorState
	{
		public ServiceCallSite? Singleton
		{
			get;
			[param: _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDisallowNull]
			set;
		}
	}

	private readonly ConcurrentDictionary<ServiceCacheKey, Type> _scopedServices = new ConcurrentDictionary<ServiceCacheKey, Type>();

	public void ValidateCallSite(ServiceCallSite callSite)
	{
		VisitCallSite(callSite, default);
	}

	public void ValidateResolution(ServiceCallSite callSite, IServiceScope scope, IServiceScope rootScope)
	{
		if (scope == rootScope && _scopedServices.TryGetValue(callSite.Cache.Key, out Type value) && value != null)
		{
			if (callSite.ServiceType == value)
			{
				throw new InvalidOperationException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.DirectScopedResolvedFromRootException, callSite.ServiceType, "Scoped".ToLowerInvariant()));
			}
			throw new InvalidOperationException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.ScopedResolvedFromRootException, callSite.ServiceType, value, "Scoped".ToLowerInvariant()));
		}
	}

	protected override Type? VisitCallSite(ServiceCallSite callSite, CallSiteValidatorState argument)
	{
		if (!_scopedServices.TryGetValue(callSite.Cache.Key, out Type value))
		{
			value = base.VisitCallSite(callSite, argument);
			_scopedServices[callSite.Cache.Key] = value;
		}
		if (value != null && argument.Singleton != null)
		{
			throw new InvalidOperationException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.ScopedInSingletonException, callSite.ServiceType, argument.Singleton.ServiceType, "Scoped".ToLowerInvariant(), "Singleton".ToLowerInvariant()));
		}
		return value;
	}

	protected override Type? VisitConstructor(ConstructorCallSite constructorCallSite, CallSiteValidatorState state)
	{
		Type type = null;
		ServiceCallSite[] parameterCallSites = constructorCallSite.ParameterCallSites;
		foreach (ServiceCallSite callSite in parameterCallSites)
		{
			Type type2 = VisitCallSite(callSite, state);
			if ((object)type == null)
			{
				type = type2;
			}
		}
		return type;
	}

	protected override Type? VisitIEnumerable(IEnumerableCallSite enumerableCallSite, CallSiteValidatorState state)
	{
		Type type = null;
		ServiceCallSite[] serviceCallSites = enumerableCallSite.ServiceCallSites;
		foreach (ServiceCallSite callSite in serviceCallSites)
		{
			Type type2 = VisitCallSite(callSite, state);
			if ((object)type == null)
			{
				type = type2;
			}
		}
		return type;
	}

	protected override Type? VisitRootCache(ServiceCallSite singletonCallSite, CallSiteValidatorState state)
	{
		state.Singleton = singletonCallSite;
		return VisitCallSiteMain(singletonCallSite, state);
	}

	protected override Type? VisitScopeCache(ServiceCallSite scopedCallSite, CallSiteValidatorState state)
	{
		if (scopedCallSite.ServiceType == typeof(IServiceScopeFactory))
		{
			return null;
		}
		VisitCallSiteMain(scopedCallSite, state);
		return scopedCallSite.ServiceType;
	}

	protected override Type? VisitConstant(ConstantCallSite constantCallSite, CallSiteValidatorState state)
	{
		return null;
	}

	protected override Type? VisitServiceProvider(ServiceProviderCallSite serviceProviderCallSite, CallSiteValidatorState state)
	{
		return null;
	}

	protected override Type? VisitFactory(FactoryCallSite factoryCallSite, CallSiteValidatorState state)
	{
		return null;
	}
}
