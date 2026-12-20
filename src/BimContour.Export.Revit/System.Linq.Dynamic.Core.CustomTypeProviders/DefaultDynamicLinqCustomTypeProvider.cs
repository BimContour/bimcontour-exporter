using System.Collections.Generic;
using System.Linq.Dynamic.Core.Validation;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Linq.Dynamic.Core.CustomTypeProviders;

internal class DefaultDynamicLinqCustomTypeProvider : AbstractDynamicLinqCustomTypeProvider, IDynamicLinqCustomTypeProvider
{
	private readonly IAssemblyHelper _assemblyHelper;

	private readonly bool _cacheCustomTypes;

	private HashSet<Type>? _cachedCustomTypes;

	private Dictionary<Type, List<MethodInfo>>? _cachedExtensionMethods;

	[Obsolete("Please use the DefaultDynamicLinqCustomTypeProvider(ParsingConfig config, IList<Type> additionalTypes, bool cacheCustomTypes = true) constructor.")]
	public DefaultDynamicLinqCustomTypeProvider(bool cacheCustomTypes = true)
		: this(ParsingConfig.Default, cacheCustomTypes)
	{
	}

	public DefaultDynamicLinqCustomTypeProvider(ParsingConfig config, bool cacheCustomTypes = true)
		: this(config, new List<Type>(), cacheCustomTypes)
	{
	}

	public DefaultDynamicLinqCustomTypeProvider(ParsingConfig config, IList<Type> additionalTypes, bool cacheCustomTypes = true)
		: base(additionalTypes)
	{
		_assemblyHelper = new DefaultAssemblyHelper(Check.NotNull(config, "config"));
		_cacheCustomTypes = cacheCustomTypes;
	}

	public virtual HashSet<Type> GetCustomTypes()
	{
		if (_cacheCustomTypes)
		{
			if (_cachedCustomTypes == null)
			{
				_cachedCustomTypes = GetCustomTypesInternal();
			}
			return _cachedCustomTypes;
		}
		return GetCustomTypesInternal();
	}

	public Dictionary<Type, List<MethodInfo>> GetExtensionMethods()
	{
		if (_cacheCustomTypes)
		{
			if (_cachedExtensionMethods == null)
			{
				_cachedExtensionMethods = GetExtensionMethodsInternal();
			}
			return _cachedExtensionMethods;
		}
		return GetExtensionMethodsInternal();
	}

	public Type? ResolveType(string typeName)
	{
		Check.NotEmpty(typeName, "typeName");
		IEnumerable<Assembly> assemblies = _assemblyHelper.GetAssemblies();
		return ResolveType(assemblies, typeName);
	}

	public Type? ResolveTypeBySimpleName(string simpleTypeName)
	{
		Check.NotEmpty(simpleTypeName, "simpleTypeName");
		IEnumerable<Assembly> assemblies = _assemblyHelper.GetAssemblies();
		return ResolveTypeBySimpleName(assemblies, simpleTypeName);
	}

	private HashSet<Type> GetCustomTypesInternal()
	{
		IEnumerable<Assembly> assemblies = _assemblyHelper.GetAssemblies();
		return new HashSet<Type>(FindTypesMarkedWithDynamicLinqTypeAttribute(assemblies).Union(AdditionalTypes));
	}

	private Dictionary<Type, List<MethodInfo>> GetExtensionMethodsInternal()
	{
		HashSet<Type> customTypes = GetCustomTypes();
		List<Tuple<Type, MethodInfo>> list = new List<Tuple<Type, MethodInfo>>();
		foreach (Type item in customTypes)
		{
			(from x in item.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
				where x.IsDefined(typeof(ExtensionAttribute), inherit: false)
				select x).ToList().ForEach((MethodInfo x) =>
			{
				list.Add(new Tuple<Type, MethodInfo>(x.GetParameters()[0].ParameterType, x));
			});
		}
		return list.GroupBy((Tuple<Type, MethodInfo> x) => x.Item1, (Tuple<Type, MethodInfo> tuple) => tuple.Item2).ToDictionary((IGrouping<Type, MethodInfo> key) => key.Key, (IGrouping<Type, MethodInfo> methods) => methods.ToList());
	}
}
