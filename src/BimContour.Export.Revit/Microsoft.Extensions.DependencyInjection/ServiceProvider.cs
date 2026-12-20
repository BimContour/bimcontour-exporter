using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection.ServiceLookup;

namespace Microsoft.Extensions.DependencyInjection;

[DebuggerDisplay("{DebuggerToString(),nq}")]
[DebuggerTypeProxy(typeof(ServiceProviderDebugView))]
internal sealed class ServiceProvider : IServiceProvider, IKeyedServiceProvider, IDisposable, IAsyncDisposable
{
	internal sealed class ServiceProviderDebugView
	{
		private readonly ServiceProvider _serviceProvider;

		public List<ServiceDescriptor> ServiceDescriptors => new List<ServiceDescriptor>(_serviceProvider.Root.RootProvider.CallSiteFactory.Descriptors);

		public List<object> Disposables => new List<object>(_serviceProvider.Root.Disposables);

		public bool Disposed => _serviceProvider.Root.Disposed;

		public bool IsScope => !_serviceProvider.Root.IsRootScope;

		public ServiceProviderDebugView(ServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;
		}
	}

	private sealed class ServiceAccessor
	{
		public ServiceCallSite CallSite { get; set; }

		public Func<ServiceProviderEngineScope, object> RealizedService { get; set; }
	}

	private readonly CallSiteValidator _callSiteValidator;

	private readonly Func<ServiceIdentifier, ServiceAccessor> _createServiceAccessor;

	internal ServiceProviderEngine _engine;

	private bool _disposed;

	private readonly ConcurrentDictionary<ServiceIdentifier, ServiceAccessor> _serviceAccessors;

	internal CallSiteFactory CallSiteFactory { get; }

	internal ServiceProviderEngineScope Root { get; }

	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EFeatureSwitchDefinition("Microsoft.Extensions.DependencyInjection.VerifyOpenGenericServiceTrimmability")]
	internal static bool VerifyOpenGenericServiceTrimmability { get; } = AppContext.TryGetSwitch("Microsoft.Extensions.DependencyInjection.VerifyOpenGenericServiceTrimmability", out var isEnabled) && isEnabled;

	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EFeatureSwitchDefinition("Microsoft.Extensions.DependencyInjection.DisableDynamicEngine")]
	internal static bool DisableDynamicEngine { get; } = AppContext.TryGetSwitch("Microsoft.Extensions.DependencyInjection.DisableDynamicEngine", out var isEnabled2) && isEnabled2;

	internal static bool VerifyAotCompatibility => false;

	internal ServiceProvider(ICollection<ServiceDescriptor> serviceDescriptors, ServiceProviderOptions options)
	{
		Root = new ServiceProviderEngineScope(this, isRootScope: true);
		_engine = GetEngine();
		_createServiceAccessor = CreateServiceAccessor;
		_serviceAccessors = new ConcurrentDictionary<ServiceIdentifier, ServiceAccessor>();
		CallSiteFactory = new CallSiteFactory(serviceDescriptors);
		CallSiteFactory.Add(ServiceIdentifier.FromServiceType(typeof(IServiceProvider)), new ServiceProviderCallSite());
		CallSiteFactory.Add(ServiceIdentifier.FromServiceType(typeof(IServiceScopeFactory)), new ConstantCallSite(typeof(IServiceScopeFactory), Root));
		CallSiteFactory.Add(ServiceIdentifier.FromServiceType(typeof(IServiceProviderIsService)), new ConstantCallSite(typeof(IServiceProviderIsService), CallSiteFactory));
		CallSiteFactory.Add(ServiceIdentifier.FromServiceType(typeof(IServiceProviderIsKeyedService)), new ConstantCallSite(typeof(IServiceProviderIsKeyedService), CallSiteFactory));
		if (options.ValidateScopes)
		{
			_callSiteValidator = new CallSiteValidator();
		}
		if (options.ValidateOnBuild)
		{
			List<Exception> list = null;
			foreach (ServiceDescriptor serviceDescriptor in serviceDescriptors)
			{
				try
				{
					ValidateService(serviceDescriptor);
				}
				catch (Exception item)
				{
					if (list == null)
					{
						list = new List<Exception>();
					}
					list.Add(item);
				}
			}
			if (list != null)
			{
				throw new AggregateException("Some services are not able to be constructed", list.ToArray());
			}
		}
		DependencyInjectionEventSource.Log.ServiceProviderBuilt(this);
	}

	public object? GetService(Type serviceType)
	{
		return GetService(ServiceIdentifier.FromServiceType(serviceType), Root);
	}

	public object? GetKeyedService(Type serviceType, object? serviceKey)
	{
		return GetKeyedService(serviceType, serviceKey, Root);
	}

	internal object? GetKeyedService(Type serviceType, object? serviceKey, ServiceProviderEngineScope serviceProviderEngineScope)
	{
		if (serviceKey == KeyedService.AnyKey && (!serviceType.IsGenericType || serviceType.GetGenericTypeDefinition() != typeof(IEnumerable<>)))
		{
			Microsoft.Extensions.DependencyInjection.ServiceLookup.ThrowHelper.ThrowInvalidOperationException_KeyedServiceAnyKeyUsedToResolveService();
		}
		return GetService(new ServiceIdentifier(serviceKey, serviceType), serviceProviderEngineScope);
	}

	public object GetRequiredKeyedService(Type serviceType, object? serviceKey)
	{
		if (serviceKey == KeyedService.AnyKey && (!serviceType.IsGenericType || serviceType.GetGenericTypeDefinition() != typeof(IEnumerable<>)))
		{
			Microsoft.Extensions.DependencyInjection.ServiceLookup.ThrowHelper.ThrowInvalidOperationException_KeyedServiceAnyKeyUsedToResolveService();
		}
		return GetRequiredKeyedService(serviceType, serviceKey, Root);
	}

	internal object GetRequiredKeyedService(Type serviceType, object? serviceKey, ServiceProviderEngineScope serviceProviderEngineScope)
	{
		object? keyedService = GetKeyedService(serviceType, serviceKey, serviceProviderEngineScope);
		if (keyedService == null)
		{
			if (serviceKey == null)
			{
				Microsoft.Extensions.DependencyInjection.ServiceLookup.ThrowHelper.ThrowInvalidOperationException_NoServiceRegistered(serviceType);
				return keyedService;
			}
			Microsoft.Extensions.DependencyInjection.ServiceLookup.ThrowHelper.ThrowInvalidOperationException_NoKeyedServiceRegistered(serviceType, serviceKey.GetType());
		}
		return keyedService;
	}

	internal bool IsDisposed()
	{
		return _disposed;
	}

	public void Dispose()
	{
		DisposeCore();
		Root.Dispose();
	}

	public ValueTask DisposeAsync()
	{
		DisposeCore();
		return Root.DisposeAsync();
	}

	private void DisposeCore()
	{
		_disposed = true;
		DependencyInjectionEventSource.Log.ServiceProviderDisposed(this);
	}

	private void OnCreate(ServiceCallSite callSite)
	{
		_callSiteValidator?.ValidateCallSite(callSite);
	}

	private void OnResolve(ServiceCallSite callSite, IServiceScope scope)
	{
		if (callSite != null)
		{
			_callSiteValidator?.ValidateResolution(callSite, scope, Root);
		}
	}

	internal object? GetService(ServiceIdentifier serviceIdentifier, ServiceProviderEngineScope serviceProviderEngineScope)
	{
		if (_disposed)
		{
			Microsoft.Extensions.DependencyInjection.ServiceLookup.ThrowHelper.ThrowObjectDisposedException();
		}
		ServiceAccessor orAdd = _serviceAccessors.GetOrAdd(serviceIdentifier, _createServiceAccessor);
		OnResolve(orAdd.CallSite, serviceProviderEngineScope);
		DependencyInjectionEventSource.Log.ServiceResolved(this, serviceIdentifier.ServiceType);
		return orAdd.RealizedService?.Invoke(serviceProviderEngineScope);
	}

	private void ValidateService(ServiceDescriptor descriptor)
	{
		if (descriptor.ServiceType.IsGenericType && !descriptor.ServiceType.IsConstructedGenericType)
		{
			return;
		}
		try
		{
			ServiceCallSite callSite = CallSiteFactory.GetCallSite(descriptor, new CallSiteChain());
			if (callSite != null)
			{
				OnCreate(callSite);
			}
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException($"Error while validating the service descriptor '{descriptor}': {ex.Message}", ex);
		}
	}

	private ServiceAccessor CreateServiceAccessor(ServiceIdentifier serviceIdentifier)
	{
		ServiceCallSite callSite = CallSiteFactory.GetCallSite(serviceIdentifier, new CallSiteChain());
		if (callSite != null)
		{
			DependencyInjectionEventSource.Log.CallSiteBuilt(this, serviceIdentifier.ServiceType, callSite);
			OnCreate(callSite);
			if (callSite.Cache.Location == CallSiteResultCacheLocation.Root)
			{
				object value = CallSiteRuntimeResolver.Instance.Resolve(callSite, Root);
				return new ServiceAccessor
				{
					CallSite = callSite,
					RealizedService = (ServiceProviderEngineScope scope) => value
				};
			}
			Func<ServiceProviderEngineScope, object> realizedService = _engine.RealizeService(callSite);
			return new ServiceAccessor
			{
				CallSite = callSite,
				RealizedService = realizedService
			};
		}
		return new ServiceAccessor
		{
			CallSite = callSite,
			RealizedService = (ServiceProviderEngineScope _) => (object)null
		};
	}

	internal void ReplaceServiceAccessor(ServiceCallSite callSite, Func<ServiceProviderEngineScope, object?> accessor)
	{
		_serviceAccessors[new ServiceIdentifier(callSite.Key, callSite.ServiceType)] = new ServiceAccessor
		{
			CallSite = callSite,
			RealizedService = accessor
		};
	}

	internal IServiceScope CreateScope()
	{
		if (_disposed)
		{
			Microsoft.Extensions.DependencyInjection.ServiceLookup.ThrowHelper.ThrowObjectDisposedException();
		}
		return new ServiceProviderEngineScope(this, isRootScope: false);
	}

	private ServiceProviderEngine GetEngine()
	{
		return CreateDynamicEngine();
		[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EUnconditionalSuppressMessage("AotAnalysis", "IL3050:RequiresDynamicCode", Justification = "CreateDynamicEngine won't be called when using NativeAOT.")]
		ServiceProviderEngine CreateDynamicEngine()
		{
			return new DynamicServiceProviderEngine(this);
		}
	}

	private string DebuggerToString()
	{
		return Root.DebuggerToString();
	}
}
