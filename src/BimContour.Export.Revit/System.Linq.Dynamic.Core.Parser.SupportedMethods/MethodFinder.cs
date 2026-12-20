using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Dynamic.Core.Validation;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Linq.Dynamic.Core.Parser.SupportedMethods;

internal class MethodFinder
{
	private interface IAggregateSignatures
	{
		void Average(decimal? selector);

		void Average(decimal selector);

		void Average(double? selector);

		void Average(double selector);

		void Average(float? selector);

		void Average(float selector);

		void Average(int? selector);

		void Average(int selector);

		void Average(long? selector);

		void Average(long selector);

		void Sum(decimal? selector);

		void Sum(decimal selector);

		void Sum(double? selector);

		void Sum(double selector);

		void Sum(float? selector);

		void Sum(float selector);

		void Sum(int? selector);

		void Sum(int selector);

		void Sum(long? selector);

		void Sum(long selector);
	}

	private readonly ParsingConfig _parsingConfig;

	private readonly IExpressionHelper _expressionHelper;

	private readonly IDictionary<Type, MethodInfo[]> _cachedMethods;

	public MethodFinder(ParsingConfig parsingConfig, IExpressionHelper expressionHelper)
	{
		_parsingConfig = Check.NotNull(parsingConfig, "parsingConfig");
		_expressionHelper = Check.NotNull(expressionHelper, "expressionHelper");
		_cachedMethods = new Dictionary<Type, MethodInfo[]>
		{
			{
				typeof(Enumerable),
				(from m in typeof(Enumerable).GetMethods()
					where !m.IsGenericMethodDefinition
					select m).ToArray()
			},
			{
				typeof(Queryable),
				(from m in typeof(Queryable).GetMethods()
					where !m.IsGenericMethodDefinition
					select m).ToArray()
			}
		};
	}

	public bool TryFindAggregateMethod(Type callType, string methodName, Type parameterType, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out MethodInfo? aggregateMethod)
	{
		MethodInfo[] source = _cachedMethods[callType].Where((MethodInfo m) => m.Name == methodName).ToArray();
		if (TypeHelper.TryGetAsEnumerable(parameterType, out Type parameterTypeAsEnumerable))
		{
			aggregateMethod = (from m in source
				from p in m.GetParameters()
				select new
				{
					Method = m,
					Parameter = p
				} into x
				where x.Parameter.ParameterType == parameterTypeAsEnumerable
				select x.Method).FirstOrDefault();
			return aggregateMethod != null;
		}
		aggregateMethod = null;
		return false;
	}

	public bool CheckAggregateMethodAndTryUpdateArgsToMatchMethodArgs(string methodName, ref Expression[] args)
	{
		if ((methodName == "Average" || methodName == "Sum") ? true : false)
		{
			ContainsMethod(typeof(IAggregateSignatures), methodName, staticAccess: false, null, ref args);
			return true;
		}
		return false;
	}

	public bool ContainsMethod(Type type, string methodName, bool staticAccess = true)
	{
		Check.NotNull(type, "type");
		BindingFlags bindingAttr = (BindingFlags)(0x12 | (staticAccess ? 8 : 4));
		return type.FindMembers(MemberTypes.Method, bindingAttr, Type.FilterNameIgnoreCase, methodName).Any();
	}

	public bool ContainsMethod(Type type, string methodName, bool staticAccess, Expression? instance, ref Expression[] args)
	{
		Check.NotNull(type, "type");
		MethodBase method;
		return FindMethod(type, methodName, staticAccess, ref instance, ref args, out method) == 1;
	}

	public int FindMethod(Type? type, string methodName, bool staticAccess, ref Expression? instance, ref Expression[] args, out MethodBase? method)
	{
		BindingFlags bindingAttr = (BindingFlags)(0x12 | (staticAccess ? 8 : 4));
		foreach (Type item in SelfAndBaseTypes(type))
		{
			MemberInfo[] source = item.FindMembers(MemberTypes.Method, bindingAttr, Type.FilterNameIgnoreCase, methodName);
			int num = FindBestMethodBasedOnArguments(source.Cast<MethodBase>(), ref args, out method);
			if (num != 0)
			{
				return num;
			}
		}
		if (instance != null && _parsingConfig.CustomTypeProvider != null)
		{
			List<MethodInfo> list = new List<MethodInfo>();
			foreach (Type item2 in SelfAndBaseTypes(type))
			{
				if (_parsingConfig.CustomTypeProvider.GetExtensionMethods().TryGetValue(item2, out List<MethodInfo> value))
				{
					list.AddRange(value.Where((MethodInfo m) => m.Name.Equals(methodName, StringComparison.OrdinalIgnoreCase)));
				}
			}
			if (list.Any())
			{
				List<Expression> list2 = args.ToList();
				list2.Insert(0, instance);
				Expression[] args2 = list2.ToArray();
				int num2 = FindBestMethodBasedOnArguments(list.Cast<MethodBase>(), ref args2, out method);
				if (num2 != 0)
				{
					instance = null;
					args = args2;
					return num2;
				}
			}
		}
		method = null;
		return 0;
	}

	public int FindBestMethodBasedOnArguments(IEnumerable<MethodBase> methods, ref Expression[] args, out MethodBase? method)
	{
		Expression[] inlineArgs = args;
		MethodData[] applicable = (from m in methods
			select new MethodData
			{
				MethodBase = m,
				Parameters = m.GetParameters()
			} into m
			where IsApplicable(m, inlineArgs)
			select m).ToArray();
		if (applicable.Length > 1)
		{
			applicable = applicable.Where((MethodData m) => applicable.All((MethodData n) => m == n || FirstIsBetterThanSecond(inlineArgs, m, n))).ToArray();
		}
		if (args.Length == 2 && applicable.Length > 1 && (args[0].Type == typeof(Guid?) || args[1].Type == typeof(Guid?)))
		{
			applicable = applicable.Take(1).ToArray();
		}
		if (applicable.Length == 1)
		{
			MethodData methodData = applicable[0];
			if (methodData.MethodBase is MethodInfo methodInfo)
			{
				method = methodInfo.GetBaseDefinition();
			}
			else
			{
				method = methodData.MethodBase;
			}
			if (args.Length == 0 || args.Length != methodData.Args.Length)
			{
				args = methodData.Args;
			}
			else
			{
				for (int num = 0; num < args.Length; num++)
				{
					if (args[num].Type != methodData.Args[num].Type && args[num].Type.IsArray && methodData.Args[num].Type.IsArray && args[num].Type != typeof(string) && methodData.Args[num].Type == typeof(object[]))
					{
						args[num] = _expressionHelper.ConvertAnyArrayToObjectArray(args[num]);
					}
					else
					{
						args[num] = methodData.Args[num];
					}
				}
			}
		}
		else
		{
			method = null;
		}
		return applicable.Length;
	}

	public int FindIndexer(Type type, Expression[] args, out MethodBase? method)
	{
		foreach (Type item in SelfAndBaseTypes(type))
		{
			MemberInfo[] defaultMembers = item.GetDefaultMembers();
			if (defaultMembers.Length != 0)
			{
				IEnumerable<MethodBase> methods = defaultMembers.OfType<PropertyInfo>().Select((Func<PropertyInfo, MethodBase>)((PropertyInfo p) => p.GetGetMethod())).OfType<MethodBase>();
				int num = FindBestMethodBasedOnArguments(methods, ref args, out method);
				if (num != 0)
				{
					return num;
				}
			}
		}
		method = null;
		return 0;
	}

	private bool IsApplicable(MethodData method, Expression[] args)
	{
		bool flag = method.Parameters.Length != 0 && method.Parameters.Last().IsDefined(typeof(ParamArrayAttribute), inherit: false);
		if ((!flag && method.Parameters.Length != args.Length) || (flag && method.Parameters.Length - 1 > args.Length))
		{
			return false;
		}
		Expression[] array = new Expression[method.Parameters.Length];
		for (int i = 0; i < method.Parameters.Length; i++)
		{
			if (flag && i == method.Parameters.Length - 1)
			{
				if (method.Parameters.Length == args.Length + 1 || (method.Parameters.Length == args.Length && args[i] is ConstantExpression { Value: null }))
				{
					array[^1] = Expression.Constant(null, method.Parameters.Last().ParameterType);
					continue;
				}
				if (method.Parameters.Length == args.Length && method.Parameters.Last().ParameterType == args.Last().Type)
				{
					array[^1] = args.Last();
					continue;
				}
				Type elementType = method.Parameters.Last().ParameterType.GetElementType();
				List<Expression> list = new List<Expression>();
				for (int j = method.Parameters.Length - 1; j < args.Length; j++)
				{
					Expression expression = _parsingConfig.ExpressionPromoter.Promote(args[j], elementType, exact: false, convertExpression: true);
					if (expression == null)
					{
						return false;
					}
					list.Add(expression);
				}
				NewArrayExpression newArrayExpression = Expression.NewArrayInit(elementType, list);
				array[^1] = newArrayExpression;
				continue;
			}
			ParameterInfo parameterInfo = method.Parameters[i];
			if (parameterInfo.IsOut && args[i] is ParameterExpression parameterExpression)
			{
				if (!parameterExpression.IsByRef)
				{
					return false;
				}
				array[i] = Expression.Parameter(parameterInfo.ParameterType, parameterInfo.Name);
				continue;
			}
			Expression expression2 = _parsingConfig.ExpressionPromoter.Promote(args[i], parameterInfo.ParameterType, exact: false, convertExpression: true);
			if (expression2 == null)
			{
				return false;
			}
			array[i] = expression2;
		}
		method.Args = array;
		return true;
	}

	private static bool FirstIsBetterThanSecond(Expression[] args, MethodData first, MethodData second)
	{
		if (args.Length == 0)
		{
			if (first.Parameters.Length == 0)
			{
				return second.Parameters.Length != 0;
			}
			return false;
		}
		bool result = false;
		for (int i = 0; i < args.Length; i++)
		{
			switch (CompareConversions(args[i].Type, first.Parameters[i].ParameterType, second.Parameters[i].ParameterType))
			{
			case CompareConversionType.Second:
				return false;
			case CompareConversionType.First:
				return true;
			case CompareConversionType.Both:
				result = true;
				break;
			}
		}
		return result;
	}

	private static CompareConversionType CompareConversions(Type source, Type first, Type second)
	{
		if (first == second)
		{
			return CompareConversionType.Both;
		}
		if (source == first)
		{
			return CompareConversionType.First;
		}
		if (source == second)
		{
			return CompareConversionType.Second;
		}
		bool flag = TypeHelper.IsCompatibleWith(first, second);
		bool flag2 = TypeHelper.IsCompatibleWith(second, first);
		if (flag && !flag2)
		{
			return CompareConversionType.First;
		}
		if (flag2 && !flag)
		{
			return CompareConversionType.Second;
		}
		if (TypeHelper.IsSignedIntegralType(first) && TypeHelper.IsUnsignedIntegralType(second))
		{
			return CompareConversionType.First;
		}
		if (TypeHelper.IsSignedIntegralType(second) && TypeHelper.IsUnsignedIntegralType(first))
		{
			return CompareConversionType.Second;
		}
		return CompareConversionType.Both;
	}

	private static IEnumerable<Type> SelfAndBaseTypes(Type? type)
	{
		if ((object)type != null && type.GetTypeInfo().IsInterface)
		{
			List<Type> list = new List<Type>();
			AddInterfaces(list, type);
			return list;
		}
		return SelfAndBaseClasses(type);
	}

	private static IEnumerable<Type> SelfAndBaseClasses(Type? type)
	{
		while (type != null)
		{
			yield return type;
			type = type.GetTypeInfo().BaseType;
		}
	}

	private static void AddInterfaces(ICollection<Type> types, Type type)
	{
		if (!types.Contains(type))
		{
			types.Add(type);
			Type[] interfaces = type.GetInterfaces();
			foreach (Type type2 in interfaces)
			{
				AddInterfaces(types, type2);
			}
		}
	}
}
