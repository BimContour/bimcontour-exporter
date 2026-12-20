using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.Extensions.Internal;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal sealed class CallSiteFactory : IServiceProviderIsService, IServiceProviderIsKeyedService
{
	private struct ServiceDescriptorCacheItem
	{
		[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDisallowNull]
		private ServiceDescriptor _item;

		[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDisallowNull]
		private List<ServiceDescriptor> _items;

		public ServiceDescriptor Last
		{
			get
			{
				if (_items != null && _items.Count > 0)
				{
					return _items[_items.Count - 1];
				}
				return _item;
			}
		}

		public int Count
		{
			get
			{
				if (_item == null)
				{
					return 0;
				}
				return 1 + (_items?.Count ?? 0);
			}
		}

		public ServiceDescriptor this[int index]
		{
			get
			{
				if (index >= Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (index == 0)
				{
					return _item;
				}
				return _items[index - 1];
			}
		}

		public int GetSlot(ServiceDescriptor descriptor)
		{
			if (descriptor == _item)
			{
				return Count - 1;
			}
			if (_items != null)
			{
				int num = _items.IndexOf(descriptor);
				if (num != -1)
				{
					return _items.Count - (num + 1);
				}
			}
			throw new InvalidOperationException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.ServiceDescriptorNotExist);
		}

		public ServiceDescriptorCacheItem Add(ServiceDescriptor descriptor)
		{
			ServiceDescriptorCacheItem result = default;
			if (_item == null)
			{
				result._item = descriptor;
			}
			else
			{
				result._item = _item;
				result._items = _items ?? new List<ServiceDescriptor>();
				result._items.Add(descriptor);
			}
			return result;
		}
	}

	private const int DefaultSlot = 0;

	private readonly ServiceDescriptor[] _descriptors;

	private readonly ConcurrentDictionary<ServiceCacheKey, ServiceCallSite> _callSiteCache = new ConcurrentDictionary<ServiceCacheKey, ServiceCallSite>();

	private readonly Dictionary<ServiceIdentifier, ServiceDescriptorCacheItem> _descriptorLookup = new Dictionary<ServiceIdentifier, ServiceDescriptorCacheItem>();

	private readonly ConcurrentDictionary<ServiceIdentifier, object> _callSiteLocks = new ConcurrentDictionary<ServiceIdentifier, object>();

	private readonly StackGuard _stackGuard;

	internal ServiceDescriptor[] Descriptors => _descriptors;

	public CallSiteFactory(ICollection<ServiceDescriptor> descriptors)
	{
		_stackGuard = new StackGuard();
		_descriptors = new ServiceDescriptor[descriptors.Count];
		descriptors.CopyTo(_descriptors, 0);
		Populate();
	}

	private void Populate()
	{
		ServiceDescriptor[] descriptors = _descriptors;
		foreach (ServiceDescriptor serviceDescriptor in descriptors)
		{
			Type serviceType = serviceDescriptor.ServiceType;
			Type type;
			if (serviceType.IsGenericTypeDefinition)
			{
				Type implementationType = ServiceDescriptorExtensions.GetImplementationType(serviceDescriptor);
				if (implementationType == null || !implementationType.IsGenericTypeDefinition)
				{
					throw new ArgumentException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.OpenGenericServiceRequiresOpenGenericImplementation, serviceType), "descriptors");
				}
				if (implementationType.IsAbstract || implementationType.IsInterface)
				{
					throw new ArgumentException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.TypeCannotBeActivated, implementationType, serviceType));
				}
				Type[] genericArguments = serviceType.GetGenericArguments();
				Type[] genericArguments2 = implementationType.GetGenericArguments();
				if (genericArguments.Length != genericArguments2.Length)
				{
					throw new ArgumentException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.ArityOfOpenGenericServiceNotEqualArityOfOpenGenericImplementation, serviceType, implementationType), "descriptors");
				}
				if (ServiceProvider.VerifyOpenGenericServiceTrimmability)
				{
					ValidateTrimmingAnnotations(serviceType, genericArguments, implementationType, genericArguments2);
				}
			}
			else if (serviceDescriptor.TryGetImplementationType(out type) && (type.IsGenericTypeDefinition || type.IsAbstract || type.IsInterface))
			{
				throw new ArgumentException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.TypeCannotBeActivated, type, serviceType));
			}
			ServiceIdentifier key = ServiceIdentifier.FromDescriptor(serviceDescriptor);
			_descriptorLookup.TryGetValue(key, out var value);
			_descriptorLookup[key] = value.Add(serviceDescriptor);
		}
	}

	private static void ValidateTrimmingAnnotations(Type serviceType, Type[] serviceTypeGenericArguments, Type implementationType, Type[] implementationTypeGenericArguments)
	{
		for (int i = 0; i < serviceTypeGenericArguments.Length; i++)
		{
			Type obj = serviceTypeGenericArguments[i];
			Type type = implementationTypeGenericArguments[i];
			_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMemberTypes dynamicallyAccessedMemberTypes = GetDynamicallyAccessedMemberTypes(obj);
			_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMemberTypes dynamicallyAccessedMemberTypes2 = GetDynamicallyAccessedMemberTypes(type);
			if (!AreCompatible(dynamicallyAccessedMemberTypes, dynamicallyAccessedMemberTypes2))
			{
				throw new ArgumentException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.TrimmingAnnotationsDoNotMatch, implementationType.FullName, serviceType.FullName));
			}
			bool flag = obj.GenericParameterAttributes.HasFlag(GenericParameterAttributes.DefaultConstructorConstraint);
			if (type.GenericParameterAttributes.HasFlag(GenericParameterAttributes.DefaultConstructorConstraint) && !flag)
			{
				throw new ArgumentException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.TrimmingAnnotationsDoNotMatch_NewConstraint, implementationType.FullName, serviceType.FullName));
			}
		}
	}

	private static _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMemberTypes GetDynamicallyAccessedMemberTypes(Type serviceGenericType)
	{
		foreach (CustomAttributeData customAttributesDatum in serviceGenericType.GetCustomAttributesData())
		{
			if (customAttributesDatum.AttributeType.FullName == "System.Diagnostics.CodeAnalysis.DynamicallyAccessedMembersAttribute" && customAttributesDatum.ConstructorArguments.Count == 1 && customAttributesDatum.ConstructorArguments[0].ArgumentType.FullName == "System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes")
			{
				return (_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMemberTypes)(int)customAttributesDatum.ConstructorArguments[0].Value;
			}
		}
		return _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMemberTypes.None;
	}

	private static bool AreCompatible(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMemberTypes serviceDynamicallyAccessedMembers, _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMemberTypes implementationDynamicallyAccessedMembers)
	{
		return serviceDynamicallyAccessedMembers.HasFlag(implementationDynamicallyAccessedMembers);
	}

	internal int? GetSlot(ServiceDescriptor serviceDescriptor)
	{
		if (_descriptorLookup.TryGetValue(ServiceIdentifier.FromDescriptor(serviceDescriptor), out var value))
		{
			return value.GetSlot(serviceDescriptor);
		}
		return null;
	}

	internal ServiceCallSite? GetCallSite(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
	{
		if (!_callSiteCache.TryGetValue(new ServiceCacheKey(serviceIdentifier, 0), out ServiceCallSite value))
		{
			return CreateCallSite(serviceIdentifier, callSiteChain);
		}
		return value;
	}

	internal ServiceCallSite? GetCallSite(ServiceDescriptor serviceDescriptor, CallSiteChain callSiteChain)
	{
		ServiceIdentifier serviceIdentifier = ServiceIdentifier.FromDescriptor(serviceDescriptor);
		if (_descriptorLookup.TryGetValue(serviceIdentifier, out var value))
		{
			return TryCreateExact(serviceDescriptor, serviceIdentifier, callSiteChain, value.GetSlot(serviceDescriptor));
		}
		return null;
	}

	private ServiceCallSite CreateCallSite(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
	{
		if (!_stackGuard.TryEnterOnCurrentStack())
		{
			return _stackGuard.RunOnEmptyStack(CreateCallSite, serviceIdentifier, callSiteChain);
		}
		lock (_callSiteLocks.GetOrAdd(serviceIdentifier, (ServiceIdentifier _) => new object()))
		{
			callSiteChain.CheckCircularDependency(serviceIdentifier);
			return TryCreateExact(serviceIdentifier, callSiteChain) ?? TryCreateOpenGeneric(serviceIdentifier, callSiteChain) ?? TryCreateEnumerable(serviceIdentifier, callSiteChain);
		}
	}

	private ServiceCallSite TryCreateExact(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
	{
		if (_descriptorLookup.TryGetValue(serviceIdentifier, out var value))
		{
			return TryCreateExact(value.Last, serviceIdentifier, callSiteChain, 0);
		}
		if (serviceIdentifier.ServiceKey != null)
		{
			ServiceIdentifier key = new ServiceIdentifier(KeyedService.AnyKey, serviceIdentifier.ServiceType);
			if (_descriptorLookup.TryGetValue(key, out value))
			{
				return TryCreateExact(value.Last, serviceIdentifier, callSiteChain, 0);
			}
		}
		return null;
	}

	private ServiceCallSite TryCreateOpenGeneric(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
	{
		if (serviceIdentifier.ServiceType.IsConstructedGenericType)
		{
			ServiceIdentifier genericTypeDefinition = serviceIdentifier.GetGenericTypeDefinition();
			if (_descriptorLookup.TryGetValue(genericTypeDefinition, out var value))
			{
				return TryCreateOpenGeneric(value.Last, serviceIdentifier, callSiteChain, 0, throwOnConstraintViolation: true);
			}
			if (serviceIdentifier.ServiceKey != null)
			{
				ServiceIdentifier key = new ServiceIdentifier(KeyedService.AnyKey, genericTypeDefinition.ServiceType);
				if (_descriptorLookup.TryGetValue(key, out value))
				{
					return TryCreateOpenGeneric(value.Last, serviceIdentifier, callSiteChain, 0, throwOnConstraintViolation: true);
				}
			}
		}
		return null;
	}

	private ServiceCallSite TryCreateEnumerable(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
	{
		ServiceCacheKey serviceCacheKey = new ServiceCacheKey(serviceIdentifier, 0);
		if (_callSiteCache.TryGetValue(serviceCacheKey, out ServiceCallSite value))
		{
			return value;
		}
		try
		{
			callSiteChain.Add(serviceIdentifier);
			Type serviceType = serviceIdentifier.ServiceType;
			if (!serviceType.IsConstructedGenericType || serviceType.GetGenericTypeDefinition() != typeof(IEnumerable<>))
			{
				return null;
			}
			Type type = serviceType.GenericTypeArguments[0];
			ServiceIdentifier serviceIdentifier2 = new ServiceIdentifier(serviceIdentifier.ServiceKey, type);
			if (ServiceProvider.VerifyAotCompatibility && type.IsValueType)
			{
				throw new InvalidOperationException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.AotCannotCreateEnumerableValueType, type));
			}
			CallSiteResultCacheLocation cacheLocation = CallSiteResultCacheLocation.Root;
			bool isAnyKeyLookup = serviceIdentifier.ServiceKey == KeyedService.AnyKey;
			ServiceCallSite[] array;
			List<KeyValuePair<int, ServiceCallSite>> callSitesByIndex;
			Dictionary<ServiceIdentifier, int> keyedSlotAssignment;
			int slot;
			if (!type.IsConstructedGenericType && !isAnyKeyLookup && _descriptorLookup.TryGetValue(serviceIdentifier2, out var value2))
			{
				int num = value2.Count;
				array = new ServiceCallSite[value2.Count];
				for (int i = 0; i < value2.Count; i++)
				{
					ServiceDescriptor descriptor = value2[i];
					ServiceCallSite serviceCallSite = CreateExact(descriptor, serviceIdentifier2, callSiteChain, --num);
					cacheLocation = GetCommonCacheLocation(cacheLocation, serviceCallSite.Cache.Location);
					array[i] = serviceCallSite;
				}
			}
			else
			{
				callSitesByIndex = new List<KeyValuePair<int, ServiceCallSite>>();
				keyedSlotAssignment = null;
				slot = 0;
				for (int num2 = _descriptors.Length - 1; num2 >= 0; num2--)
				{
					if (KeysMatch(serviceIdentifier2.ServiceKey, _descriptors[num2].ServiceKey) && ShouldCreateExact(_descriptors[num2].ServiceType, serviceIdentifier2.ServiceType))
					{
						ServiceIdentifier serviceIdentifier3 = (isAnyKeyLookup ? ServiceIdentifier.FromDescriptor(_descriptors[num2]) : serviceIdentifier2);
						slot = GetSlot(serviceIdentifier3);
						AddCallSite(CreateExact(_descriptors[num2], serviceIdentifier3, callSiteChain, slot), num2);
						UpdateSlot(serviceIdentifier3);
					}
				}
				for (int num3 = _descriptors.Length - 1; num3 >= 0; num3--)
				{
					if (KeysMatch(serviceIdentifier2.ServiceKey, _descriptors[num3].ServiceKey) && ShouldCreateOpenGeneric(_descriptors[num3].ServiceType, serviceIdentifier2.ServiceType))
					{
						ServiceIdentifier serviceIdentifier4 = (isAnyKeyLookup ? ServiceIdentifier.FromDescriptor(_descriptors[num3]) : serviceIdentifier2);
						slot = GetSlot(serviceIdentifier4);
						ServiceCallSite serviceCallSite2 = CreateOpenGeneric(_descriptors[num3], serviceIdentifier4, callSiteChain, slot, throwOnConstraintViolation: false);
						if (serviceCallSite2 != null)
						{
							AddCallSite(serviceCallSite2, num3);
							UpdateSlot(serviceIdentifier4);
						}
					}
				}
				callSitesByIndex.Sort((KeyValuePair<int, ServiceCallSite> a, KeyValuePair<int, ServiceCallSite> b) => a.Key.CompareTo(b.Key));
				array = new ServiceCallSite[callSitesByIndex.Count];
				for (int num4 = 0; num4 < array.Length; num4++)
				{
					array[num4] = callSitesByIndex[num4].Value;
				}
			}
			ResultCache cache = ((cacheLocation == CallSiteResultCacheLocation.Scope || cacheLocation == CallSiteResultCacheLocation.Root) ? new ResultCache(cacheLocation, serviceCacheKey) : new ResultCache(CallSiteResultCacheLocation.None, serviceCacheKey));
			return _callSiteCache[serviceCacheKey] = new IEnumerableCallSite(cache, type, array, serviceIdentifier.ServiceKey);
			void AddCallSite(ServiceCallSite callSite, int index)
			{
				cacheLocation = GetCommonCacheLocation(cacheLocation, callSite.Cache.Location);
				callSitesByIndex.Add(new KeyValuePair<int, ServiceCallSite>(index, callSite));
			}
			int GetSlot(ServiceIdentifier key)
			{
				if (!isAnyKeyLookup)
				{
					return slot;
				}
				if (keyedSlotAssignment == null)
				{
					keyedSlotAssignment = new Dictionary<ServiceIdentifier, int>(_descriptors.Length) { { key, 0 } };
					return 0;
				}
				if (keyedSlotAssignment.TryGetValue(key, out var value3))
				{
					return value3;
				}
				keyedSlotAssignment.Add(key, 0);
				return 0;
			}
			void UpdateSlot(ServiceIdentifier key)
			{
				if (!isAnyKeyLookup)
				{
					slot++;
				}
				else
				{
					keyedSlotAssignment[key] = slot + 1;
				}
			}
		}
		finally
		{
			callSiteChain.Remove(serviceIdentifier);
		}
		static bool KeysMatch(object? lookupKey, object? descriptorKey)
		{
			if (lookupKey == null && descriptorKey == null)
			{
				return true;
			}
			if (lookupKey != null && descriptorKey != null)
			{
				if (descriptorKey.Equals(KeyedService.AnyKey))
				{
					return false;
				}
				if (!lookupKey.Equals(descriptorKey))
				{
					return lookupKey.Equals(KeyedService.AnyKey);
				}
				return true;
			}
			return false;
		}
	}

	private static CallSiteResultCacheLocation GetCommonCacheLocation(CallSiteResultCacheLocation locationA, CallSiteResultCacheLocation locationB)
	{
		return (CallSiteResultCacheLocation)Math.Max((int)locationA, (int)locationB);
	}

	private ServiceCallSite TryCreateExact(ServiceDescriptor descriptor, ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain, int slot)
	{
		if (ShouldCreateExact(descriptor.ServiceType, serviceIdentifier.ServiceType))
		{
			return CreateExact(descriptor, serviceIdentifier, callSiteChain, slot);
		}
		return null;
	}

	private static bool ShouldCreateExact(Type descriptorType, Type serviceType)
	{
		return descriptorType == serviceType;
	}

	private ServiceCallSite CreateExact(ServiceDescriptor descriptor, ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain, int slot)
	{
		ServiceCacheKey key = new ServiceCacheKey(serviceIdentifier, slot);
		if (_callSiteCache.TryGetValue(key, out ServiceCallSite value))
		{
			return value;
		}
		ResultCache resultCache = new ResultCache(descriptor.Lifetime, serviceIdentifier, slot);
		ServiceCallSite serviceCallSite;
		if (descriptor.HasImplementationInstance())
		{
			serviceCallSite = new ConstantCallSite(descriptor.ServiceType, descriptor.GetImplementationInstance(), descriptor.ServiceKey);
		}
		else if (!descriptor.IsKeyedService && descriptor.ImplementationFactory != null)
		{
			serviceCallSite = new FactoryCallSite(resultCache, descriptor.ServiceType, descriptor.ImplementationFactory);
		}
		else if (descriptor.IsKeyedService && descriptor.KeyedImplementationFactory != null)
		{
			serviceCallSite = new FactoryCallSite(resultCache, descriptor.ServiceType, serviceIdentifier.ServiceKey, descriptor.KeyedImplementationFactory);
		}
		else
		{
			if (!descriptor.HasImplementationType())
			{
				throw new InvalidOperationException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.InvalidServiceDescriptor);
			}
			serviceCallSite = CreateConstructorCallSite(resultCache, serviceIdentifier, ServiceDescriptorExtensions.GetImplementationType(descriptor), callSiteChain);
		}
		return _callSiteCache[key] = serviceCallSite;
	}

	private ServiceCallSite TryCreateOpenGeneric(ServiceDescriptor descriptor, ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain, int slot, bool throwOnConstraintViolation)
	{
		if (ShouldCreateOpenGeneric(descriptor.ServiceType, serviceIdentifier.ServiceType))
		{
			return CreateOpenGeneric(descriptor, serviceIdentifier, callSiteChain, slot, throwOnConstraintViolation);
		}
		return null;
	}

	private static bool ShouldCreateOpenGeneric(Type descriptorType, Type serviceType)
	{
		if (serviceType.IsConstructedGenericType)
		{
			return serviceType.GetGenericTypeDefinition() == descriptorType;
		}
		return false;
	}

	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EUnconditionalSuppressMessage("ReflectionAnalysis", "IL2055:MakeGenericType", Justification = "MakeGenericType here is used to create a closed generic implementation type given the closed service type. Trimming annotations on the generic types are verified when 'Microsoft.Extensions.DependencyInjection.VerifyOpenGenericServiceTrimmability' is set, which is set by default when PublishTrimmed=true. That check informs developers when these generic types don't have compatible trimming annotations.")]
	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EUnconditionalSuppressMessage("AotAnalysis", "IL3050:RequiresDynamicCode", Justification = "When ServiceProvider.VerifyAotCompatibility is true, which it is by default when PublishAot=true, this method ensures the generic types being created aren't using ValueTypes.")]
	private ServiceCallSite CreateOpenGeneric(ServiceDescriptor descriptor, ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain, int slot, bool throwOnConstraintViolation)
	{
		ServiceCacheKey key = new ServiceCacheKey(serviceIdentifier, slot);
		if (_callSiteCache.TryGetValue(key, out ServiceCallSite value))
		{
			return value;
		}
		Type implementationType = ServiceDescriptorExtensions.GetImplementationType(descriptor);
		ResultCache lifetime = new ResultCache(descriptor.Lifetime, serviceIdentifier, slot);
		Type implementationType2;
		try
		{
			Type[] genericTypeArguments = serviceIdentifier.ServiceType.GenericTypeArguments;
			if (ServiceProvider.VerifyAotCompatibility)
			{
				VerifyOpenGenericAotCompatibility(serviceIdentifier.ServiceType, genericTypeArguments);
			}
			implementationType2 = implementationType.MakeGenericType(genericTypeArguments);
		}
		catch (ArgumentException)
		{
			if (throwOnConstraintViolation)
			{
				throw;
			}
			return null;
		}
		ConstructorCallSite constructorCallSite = CreateConstructorCallSite(lifetime, serviceIdentifier, implementationType2, callSiteChain);
		return _callSiteCache[key] = constructorCallSite;
	}

	private ConstructorCallSite CreateConstructorCallSite(ResultCache lifetime, ServiceIdentifier serviceIdentifier, [_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMembers(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMemberTypes.PublicConstructors)] Type implementationType, CallSiteChain callSiteChain)
	{
		try
		{
			callSiteChain.Add(serviceIdentifier, implementationType);
			ConstructorInfo[] constructors = implementationType.GetConstructors();
			ServiceCallSite[] parameterCallSites = null;
			if (constructors.Length == 0)
			{
				throw new InvalidOperationException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.NoConstructorMatch, implementationType));
			}
			if (constructors.Length == 1)
			{
				ConstructorInfo constructorInfo = constructors[0];
				ParameterInfo[] parameters = constructorInfo.GetParameters();
				if (parameters.Length == 0)
				{
					return new ConstructorCallSite(lifetime, serviceIdentifier.ServiceType, constructorInfo, serviceIdentifier.ServiceKey);
				}
				parameterCallSites = CreateArgumentCallSites(serviceIdentifier, implementationType, callSiteChain, parameters, throwIfCallSiteNotFound: true);
				return new ConstructorCallSite(lifetime, serviceIdentifier.ServiceType, constructorInfo, parameterCallSites, serviceIdentifier.ServiceKey);
			}
			Array.Sort(constructors, (ConstructorInfo a, ConstructorInfo b) => b.GetParameters().Length.CompareTo(a.GetParameters().Length));
			ConstructorInfo constructorInfo2 = null;
			HashSet<Type> hashSet = null;
			for (int num = 0; num < constructors.Length; num++)
			{
				ParameterInfo[] parameters2 = constructors[num].GetParameters();
				ServiceCallSite[] array = CreateArgumentCallSites(serviceIdentifier, implementationType, callSiteChain, parameters2, throwIfCallSiteNotFound: false);
				if (array == null)
				{
					continue;
				}
				if (constructorInfo2 == null)
				{
					constructorInfo2 = constructors[num];
					parameterCallSites = array;
					continue;
				}
				ParameterInfo[] parameters3;
				if (hashSet == null)
				{
					hashSet = new HashSet<Type>();
					parameters3 = constructorInfo2.GetParameters();
					foreach (ParameterInfo parameterInfo in parameters3)
					{
						hashSet.Add(parameterInfo.ParameterType);
					}
				}
				parameters3 = parameters2;
				foreach (ParameterInfo parameterInfo2 in parameters3)
				{
					if (!hashSet.Contains(parameterInfo2.ParameterType))
					{
						throw new InvalidOperationException(string.Join(Environment.NewLine, _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.AmbiguousConstructorException, implementationType), constructorInfo2, constructors[num]));
					}
				}
			}
			if (constructorInfo2 == null)
			{
				throw new InvalidOperationException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.UnableToActivateTypeException, implementationType));
			}
			return new ConstructorCallSite(lifetime, serviceIdentifier.ServiceType, constructorInfo2, parameterCallSites, serviceIdentifier.ServiceKey);
		}
		finally
		{
			callSiteChain.Remove(serviceIdentifier);
		}
	}

	private ServiceCallSite[] CreateArgumentCallSites(ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain, ParameterInfo[] parameters, bool throwIfCallSiteNotFound)
	{
		ServiceCallSite[] array = new ServiceCallSite[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			ServiceCallSite serviceCallSite = null;
			bool flag = false;
			Type type = parameters[i].ParameterType;
			object[] customAttributes = parameters[i].GetCustomAttributes(inherit: true);
			foreach (object obj in customAttributes)
			{
				if (serviceIdentifier.ServiceKey != null && obj is ServiceKeyAttribute)
				{
					if (serviceIdentifier.ServiceKey == KeyedService.AnyKey)
					{
						type = typeof(object);
					}
					else if (type != serviceIdentifier.ServiceKey.GetType() && type != typeof(object))
					{
						throw new InvalidOperationException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.InvalidServiceKeyType);
					}
					serviceCallSite = new ConstantCallSite(type, serviceIdentifier.ServiceKey);
					break;
				}
				if (obj is FromKeyedServicesAttribute fromKeyedServicesAttribute)
				{
					object obj2 = fromKeyedServicesAttribute.LookupMode switch
					{
						ServiceKeyLookupMode.InheritKey => serviceIdentifier.ServiceKey, 
						ServiceKeyLookupMode.ExplicitKey => fromKeyedServicesAttribute.Key, 
						ServiceKeyLookupMode.NullKey => null, 
						_ => null, 
					};
					if (obj2 != null)
					{
						serviceCallSite = GetCallSite(new ServiceIdentifier(obj2, type), callSiteChain);
						flag = true;
						break;
					}
				}
			}
			if (!flag && serviceCallSite == null)
			{
				serviceCallSite = GetCallSite(ServiceIdentifier.FromServiceType(type), callSiteChain);
			}
			if (serviceCallSite == null && ParameterDefaultValue.TryGetDefaultValue(parameters[i], out object defaultValue))
			{
				serviceCallSite = new ConstantCallSite(type, defaultValue);
			}
			if (serviceCallSite == null)
			{
				if (throwIfCallSiteNotFound)
				{
					throw new InvalidOperationException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.CannotResolveService, type, implementationType));
				}
				return null;
			}
			array[i] = serviceCallSite;
		}
		return array;
	}

	private static void VerifyOpenGenericAotCompatibility(Type serviceType, Type[] genericTypeArguments)
	{
		foreach (Type type in genericTypeArguments)
		{
			if (type.IsValueType)
			{
				throw new InvalidOperationException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.AotCannotCreateGenericValueType, serviceType, type));
			}
		}
	}

	public void Add(ServiceIdentifier serviceIdentifier, ServiceCallSite serviceCallSite)
	{
		_callSiteCache[new ServiceCacheKey(serviceIdentifier, 0)] = serviceCallSite;
	}

	public bool IsService(Type serviceType)
	{
		return IsService(new ServiceIdentifier(null, serviceType));
	}

	public bool IsKeyedService(Type serviceType, object? key)
	{
		return IsService(new ServiceIdentifier(key, serviceType));
	}

	internal bool IsService(ServiceIdentifier serviceIdentifier)
	{
		Type serviceType = serviceIdentifier.ServiceType;
		_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EExceptionPolyfills.ThrowIfNull(serviceType, "serviceType");
		if (serviceType.IsGenericTypeDefinition)
		{
			return false;
		}
		if (_descriptorLookup.ContainsKey(serviceIdentifier))
		{
			return true;
		}
		if (serviceIdentifier.ServiceKey != null && _descriptorLookup.ContainsKey(new ServiceIdentifier(KeyedService.AnyKey, serviceType)))
		{
			return true;
		}
		if (serviceType.IsConstructedGenericType)
		{
			Type genericTypeDefinition = serviceType.GetGenericTypeDefinition();
			if ((object)genericTypeDefinition != null)
			{
				if (!(genericTypeDefinition == typeof(IEnumerable<>)))
				{
					return _descriptorLookup.ContainsKey(serviceIdentifier.GetGenericTypeDefinition());
				}
				return true;
			}
		}
		if (!(serviceType == typeof(IServiceProvider)) && !(serviceType == typeof(IServiceScopeFactory)) && !(serviceType == typeof(IServiceProviderIsService)))
		{
			return serviceType == typeof(IServiceProviderIsKeyedService);
		}
		return true;
	}
}
