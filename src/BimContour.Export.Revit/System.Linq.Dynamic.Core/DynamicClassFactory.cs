using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq.Dynamic.Core.Parser;
using System.Linq.Dynamic.Core.Validation;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace System.Linq.Dynamic.Core;

internal static class DynamicClassFactory
{
	private const string DynamicAssemblyName = "System.Linq.Dynamic.Core.DynamicClasses, Version=1.0.0.0";

	private const string DynamicModuleName = "System.Linq.Dynamic.Core.DynamicClasses";

	private static readonly CustomAttributeBuilder CompilerGeneratedAttributeBuilder;

	private static readonly CustomAttributeBuilder DebuggerBrowsableAttributeBuilder;

	private static readonly CustomAttributeBuilder DebuggerHiddenAttributeBuilder;

	private static readonly ConstructorInfo ObjectCtor;

	private static readonly ConstructorInfo StringBuilderCtor;

	private static readonly MethodInfo StringBuilderAppendString;

	private static readonly MethodInfo StringBuilderAppendObject;

	private static readonly Type EqualityComparer;

	private static readonly ConcurrentDictionary<string, Type> GeneratedTypes;

	private static readonly ModuleBuilder ModuleBuilder;

	private static int _index;

	static DynamicClassFactory()
	{
		CompilerGeneratedAttributeBuilder = new CustomAttributeBuilder(typeof(CompilerGeneratedAttribute).GetConstructor(Type.EmptyTypes), Array.Empty<object>());
		DebuggerBrowsableAttributeBuilder = new CustomAttributeBuilder(typeof(DebuggerBrowsableAttribute).GetConstructor(new Type[1] { typeof(DebuggerBrowsableState) }), new object[1] { DebuggerBrowsableState.Never });
		DebuggerHiddenAttributeBuilder = new CustomAttributeBuilder(typeof(DebuggerHiddenAttribute).GetConstructor(Type.EmptyTypes), Array.Empty<object>());
		ObjectCtor = typeof(object).GetConstructor(Type.EmptyTypes);
		StringBuilderCtor = typeof(StringBuilder).GetConstructor(Type.EmptyTypes);
		StringBuilderAppendString = typeof(StringBuilder).GetMethod("Append", BindingFlags.Instance | BindingFlags.Public, null, new Type[1] { typeof(string) }, null);
		StringBuilderAppendObject = typeof(StringBuilder).GetMethod("Append", BindingFlags.Instance | BindingFlags.Public, null, new Type[1] { typeof(object) }, null);
		EqualityComparer = typeof(EqualityComparer<>);
		GeneratedTypes = new ConcurrentDictionary<string, Type>();
		_index = -1;
		ModuleBuilder = AssemblyBuilderFactory.DefineDynamicAssembly(new AssemblyName("System.Linq.Dynamic.Core.DynamicClasses, Version=1.0.0.0"), AssemblyBuilderAccess.RunAndCollect).DefineDynamicModule("System.Linq.Dynamic.Core.DynamicClasses");
	}

	public static Type CreateGenericComparerType(Type comparerGenericType, Type comparerType)
	{
		Check.NotNull(comparerGenericType, "comparerGenericType");
		Check.NotNull(comparerType, "comparerType");
		string text = comparerGenericType.FullName + "_" + comparerType.FullName;
		if (!GeneratedTypes.TryGetValue(text, out Type value))
		{
			lock (GeneratedTypes)
			{
				if (!GeneratedTypes.TryGetValue(text, out value))
				{
					MethodInfo method = comparerGenericType.GetMethod("Compare");
					MethodInfo method2 = typeof(IComparer).GetMethod("Compare");
					ConstructorInfo constructor = comparerType.GetConstructor(Type.EmptyTypes);
					Type cls = comparerGenericType.GetGenericArguments()[0];
					TypeBuilder typeBuilder = ModuleBuilder.DefineType(text, TypeAttributes.Public, typeof(object));
					typeBuilder.AddInterfaceImplementation(comparerGenericType);
					FieldBuilder field = typeBuilder.DefineField("_c", typeof(IComparer), FieldAttributes.Private | FieldAttributes.InitOnly);
					ILGenerator iLGenerator = typeBuilder.DefineConstructor(MethodAttributes.Public | MethodAttributes.HideBySig, CallingConventions.HasThis, Type.EmptyTypes).GetILGenerator();
					iLGenerator.Emit(OpCodes.Ldarg_0);
					iLGenerator.Emit(OpCodes.Call, ObjectCtor);
					iLGenerator.Emit(OpCodes.Ldarg_0);
					iLGenerator.Emit(OpCodes.Newobj, constructor);
					iLGenerator.Emit(OpCodes.Stfld, field);
					iLGenerator.Emit(OpCodes.Ret);
					ILGenerator iLGenerator2 = typeBuilder.DefineMethod(method.Name, method.Attributes & ~MethodAttributes.Abstract, method.CallingConvention, method.ReturnType, (from p in method.GetParameters()
						select p.ParameterType).ToArray()).GetILGenerator();
					iLGenerator2.Emit(OpCodes.Ldarg_0);
					iLGenerator2.Emit(OpCodes.Ldfld, field);
					iLGenerator2.Emit(OpCodes.Ldarg_1);
					iLGenerator2.Emit(OpCodes.Box, cls);
					iLGenerator2.Emit(OpCodes.Ldarg_2);
					iLGenerator2.Emit(OpCodes.Box, cls);
					iLGenerator2.Emit(OpCodes.Callvirt, method2);
					iLGenerator2.Emit(OpCodes.Ret);
					return GeneratedTypes.GetOrAdd(text, typeBuilder.CreateType());
				}
			}
		}
		return value;
	}

	public static Type CreateType(IList<DynamicProperty> properties, bool createParameterCtor = true)
	{
		Check.HasNoNulls(properties, "properties");
		string key = GenerateKey(properties, createParameterCtor);
		if (!GeneratedTypes.TryGetValue(key, out Type value))
		{
			lock (GeneratedTypes)
			{
				return GeneratedTypes.GetOrAdd(key, (string _) => EmitType(properties, createParameterCtor));
			}
		}
		return value;
	}

	public static DynamicClass CreateInstance(IList<DynamicPropertyWithValue> dynamicPropertiesWithValue, bool createParameterCtor = true)
	{
		DynamicClass dynamicClass = (DynamicClass)Activator.CreateInstance(CreateType(dynamicPropertiesWithValue.Cast<DynamicProperty>().ToArray(), createParameterCtor));
		foreach (DynamicPropertyWithValue item in dynamicPropertiesWithValue.Where((DynamicPropertyWithValue p) => p.Value != null))
		{
			dynamicClass.SetDynamicPropertyValue(item.Name, item.Value);
		}
		return dynamicClass;
	}

	private static Type EmitType(IList<DynamicProperty> properties, bool createParameterCtor)
	{
		int num = Interlocked.Increment(ref _index);
		string name = (properties.Any() ? $"<>f__AnonymousType{num}`{properties.Count}" : $"<>f__AnonymousType{num}");
		TypeBuilder typeBuilder = ModuleBuilder.DefineType(name, TypeAttributes.Public | TypeAttributes.BeforeFieldInit, typeof(DynamicClass));
		typeBuilder.SetCustomAttribute(CompilerGeneratedAttributeBuilder);
		FieldBuilder[] array = new FieldBuilder[properties.Count];
		for (int i = 0; i < properties.Count; i++)
		{
			string name2 = properties[i].Name;
			Type type = properties[i].Type;
			array[i] = typeBuilder.DefineField("<" + name2 + ">i__Field", type, FieldAttributes.Private | FieldAttributes.InitOnly);
			array[i].SetCustomAttribute(DebuggerBrowsableAttributeBuilder);
			PropertyBuilder propertyBuilder = typeBuilder.DefineProperty(name2, PropertyAttributes.None, CallingConventions.HasThis, type, Type.EmptyTypes);
			MethodBuilder methodBuilder = typeBuilder.DefineMethod("get_" + name2, MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName, CallingConventions.HasThis, type, null);
			methodBuilder.SetCustomAttribute(CompilerGeneratedAttributeBuilder);
			ILGenerator iLGenerator = methodBuilder.GetILGenerator();
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Ldfld, array[i]);
			iLGenerator.Emit(OpCodes.Ret);
			propertyBuilder.SetGetMethod(methodBuilder);
			MethodBuilder methodBuilder2 = typeBuilder.DefineMethod("set_" + name2, MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName, CallingConventions.HasThis, null, new Type[1] { type });
			methodBuilder2.SetCustomAttribute(CompilerGeneratedAttributeBuilder);
			methodBuilder2.DefineParameter(1, ParameterAttributes.In, properties[i].Name);
			ILGenerator iLGenerator2 = methodBuilder2.GetILGenerator();
			iLGenerator2.Emit(OpCodes.Ldarg_0);
			iLGenerator2.Emit(OpCodes.Ldarg_1);
			iLGenerator2.Emit(OpCodes.Stfld, array[i]);
			iLGenerator2.Emit(OpCodes.Ret);
			propertyBuilder.SetSetMethod(methodBuilder2);
		}
		MethodBuilder methodBuilder3 = typeBuilder.DefineMethod("ToString", MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.HideBySig, CallingConventions.HasThis, typeof(string), Type.EmptyTypes);
		methodBuilder3.SetCustomAttribute(DebuggerHiddenAttributeBuilder);
		ILGenerator iLGenerator3 = methodBuilder3.GetILGenerator();
		iLGenerator3.DeclareLocal(typeof(StringBuilder));
		iLGenerator3.Emit(OpCodes.Newobj, StringBuilderCtor);
		iLGenerator3.Emit(OpCodes.Stloc_0);
		MethodBuilder methodBuilder4 = typeBuilder.DefineMethod("Equals", MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.HideBySig, CallingConventions.HasThis, typeof(bool), new Type[1] { typeof(object) });
		methodBuilder4.DefineParameter(1, ParameterAttributes.In, "value");
		methodBuilder4.SetCustomAttribute(DebuggerHiddenAttributeBuilder);
		ILGenerator iLGenerator4 = methodBuilder4.GetILGenerator();
		iLGenerator4.DeclareLocal(typeBuilder.AsType());
		iLGenerator4.Emit(OpCodes.Ldarg_1);
		iLGenerator4.Emit(OpCodes.Isinst, typeBuilder.AsType());
		iLGenerator4.Emit(OpCodes.Stloc_0);
		iLGenerator4.Emit(OpCodes.Ldloc_0);
		MethodBuilder methodBuilder5 = typeBuilder.DefineMethod("GetHashCode", MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.HideBySig, CallingConventions.HasThis, typeof(int), Type.EmptyTypes);
		methodBuilder5.SetCustomAttribute(DebuggerHiddenAttributeBuilder);
		ILGenerator iLGenerator5 = methodBuilder5.GetILGenerator();
		iLGenerator5.DeclareLocal(typeof(int));
		if (properties.Count == 0)
		{
			iLGenerator5.Emit(OpCodes.Ldc_I4_0);
		}
		else
		{
			int num2 = 0;
			for (int j = 0; j < properties.Count; j++)
			{
				num2 = num2 * -1521134295 + array[j].Name.GetHashCode();
			}
			iLGenerator5.Emit(OpCodes.Ldc_I4, num2);
		}
		Label label = iLGenerator4.DefineLabel();
		for (int k = 0; k < properties.Count; k++)
		{
			string name3 = properties[k].Name;
			Type type2 = properties[k].Type;
			Type type3 = EqualityComparer.MakeGenericType(type2);
			MethodInfo method = type3.GetMethod("get_Default", BindingFlags.Static | BindingFlags.Public);
			MethodInfo method2 = type3.GetMethod("Equals", BindingFlags.Instance | BindingFlags.Public, null, new Type[2] { type2, type2 }, null);
			iLGenerator4.Emit(OpCodes.Brfalse, label);
			iLGenerator4.Emit(OpCodes.Call, method);
			iLGenerator4.Emit(OpCodes.Ldarg_0);
			iLGenerator4.Emit(OpCodes.Ldfld, array[k]);
			iLGenerator4.Emit(OpCodes.Ldloc_0);
			iLGenerator4.Emit(OpCodes.Ldfld, array[k]);
			iLGenerator4.Emit(OpCodes.Callvirt, method2);
			MethodInfo method3 = type3.GetMethod("GetHashCode", BindingFlags.Instance | BindingFlags.Public, null, new Type[1] { type2 }, null);
			iLGenerator5.Emit(OpCodes.Stloc_0);
			iLGenerator5.Emit(OpCodes.Ldc_I4, -1521134295);
			iLGenerator5.Emit(OpCodes.Ldloc_0);
			iLGenerator5.Emit(OpCodes.Mul);
			iLGenerator5.Emit(OpCodes.Call, method);
			iLGenerator5.Emit(OpCodes.Ldarg_0);
			iLGenerator5.Emit(OpCodes.Ldfld, array[k]);
			iLGenerator5.Emit(OpCodes.Callvirt, method3);
			iLGenerator5.Emit(OpCodes.Add);
			iLGenerator3.Emit(OpCodes.Ldloc_0);
			iLGenerator3.Emit(OpCodes.Ldstr, (k == 0) ? ("{ " + name3 + " = ") : (", " + name3 + " = "));
			iLGenerator3.Emit(OpCodes.Callvirt, StringBuilderAppendString);
			iLGenerator3.Emit(OpCodes.Pop);
			iLGenerator3.Emit(OpCodes.Ldloc_0);
			iLGenerator3.Emit(OpCodes.Ldarg_0);
			iLGenerator3.Emit(OpCodes.Ldfld, array[k]);
			iLGenerator3.Emit(OpCodes.Box, properties[k].Type);
			iLGenerator3.Emit(OpCodes.Callvirt, StringBuilderAppendObject);
			iLGenerator3.Emit(OpCodes.Pop);
		}
		if (createParameterCtor && properties.Any())
		{
			ConstructorBuilder constructorBuilder = typeBuilder.DefineConstructor(MethodAttributes.Public | MethodAttributes.HideBySig, CallingConventions.HasThis, Type.EmptyTypes);
			constructorBuilder.SetCustomAttribute(DebuggerHiddenAttributeBuilder);
			ILGenerator iLGenerator6 = constructorBuilder.GetILGenerator();
			iLGenerator6.Emit(OpCodes.Ldarg_0);
			iLGenerator6.Emit(OpCodes.Call, ObjectCtor);
			iLGenerator6.Emit(OpCodes.Ret);
			Type[] parameterTypes = properties.Select((DynamicProperty p) => p.Type).ToArray();
			ConstructorBuilder constructorBuilder2 = typeBuilder.DefineConstructor(MethodAttributes.Public | MethodAttributes.HideBySig, CallingConventions.HasThis, parameterTypes);
			constructorBuilder2.SetCustomAttribute(DebuggerHiddenAttributeBuilder);
			ILGenerator iLGenerator7 = constructorBuilder2.GetILGenerator();
			iLGenerator7.Emit(OpCodes.Ldarg_0);
			iLGenerator7.Emit(OpCodes.Call, ObjectCtor);
			for (int num3 = 0; num3 < properties.Count; num3++)
			{
				constructorBuilder2.DefineParameter(num3 + 1, ParameterAttributes.None, properties[num3].Name);
				iLGenerator7.Emit(OpCodes.Ldarg_0);
				if (num3 == 0)
				{
					iLGenerator7.Emit(OpCodes.Ldarg_1);
				}
				else if (num3 == 1)
				{
					iLGenerator7.Emit(OpCodes.Ldarg_2);
				}
				else if (num3 == 2)
				{
					iLGenerator7.Emit(OpCodes.Ldarg_3);
				}
				else if (num3 < 255)
				{
					iLGenerator7.Emit(OpCodes.Ldarg_S, (byte)(num3 + 1));
				}
				else
				{
					iLGenerator7.Emit(OpCodes.Ldarg, (short)(num3 + 1));
				}
				iLGenerator7.Emit(OpCodes.Stfld, array[num3]);
			}
			iLGenerator7.Emit(OpCodes.Ret);
		}
		if (properties.Count == 0)
		{
			iLGenerator4.Emit(OpCodes.Ldnull);
			iLGenerator4.Emit(OpCodes.Ceq);
			iLGenerator4.Emit(OpCodes.Ldc_I4_0);
			iLGenerator4.Emit(OpCodes.Ceq);
		}
		else
		{
			iLGenerator4.Emit(OpCodes.Ret);
			iLGenerator4.MarkLabel(label);
			iLGenerator4.Emit(OpCodes.Ldc_I4_0);
		}
		iLGenerator4.Emit(OpCodes.Ret);
		iLGenerator5.Emit(OpCodes.Stloc_0);
		iLGenerator5.Emit(OpCodes.Ldloc_0);
		iLGenerator5.Emit(OpCodes.Ret);
		iLGenerator3.Emit(OpCodes.Ldloc_0);
		iLGenerator3.Emit(OpCodes.Ldstr, (properties.Count == 0) ? "{ }" : " }");
		iLGenerator3.Emit(OpCodes.Callvirt, StringBuilderAppendString);
		iLGenerator3.Emit(OpCodes.Pop);
		iLGenerator3.Emit(OpCodes.Ldloc_0);
		iLGenerator3.Emit(OpCodes.Callvirt, PredefinedMethodsHelper.ObjectToString);
		iLGenerator3.Emit(OpCodes.Ret);
		EmitEqualityOperators(typeBuilder, methodBuilder4);
		return typeBuilder.CreateType();
	}

	private static void EmitEqualityOperators(TypeBuilder typeBuilder, MethodBuilder equals)
	{
		MethodBuilder methodBuilder = typeBuilder.DefineMethod("op_Equality", MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig | MethodAttributes.SpecialName, typeof(bool), new Type[2]
		{
			typeBuilder.AsType(),
			typeBuilder.AsType()
		});
		ILGenerator iLGenerator = methodBuilder.GetILGenerator();
		Label label = iLGenerator.DefineLabel();
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Brfalse_S, label);
		iLGenerator.Emit(OpCodes.Ldarg_1);
		iLGenerator.Emit(OpCodes.Brfalse_S, label);
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Ldarg_1);
		iLGenerator.Emit(OpCodes.Callvirt, equals);
		iLGenerator.Emit(OpCodes.Ret);
		iLGenerator.MarkLabel(label);
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Ldarg_1);
		iLGenerator.Emit(OpCodes.Call, typeof(object).GetMethod("ReferenceEquals"));
		iLGenerator.Emit(OpCodes.Ret);
		ILGenerator iLGenerator2 = typeBuilder.DefineMethod("op_Inequality", MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig | MethodAttributes.SpecialName, typeof(bool), new Type[2]
		{
			typeBuilder.AsType(),
			typeBuilder.AsType()
		}).GetILGenerator();
		iLGenerator2.Emit(OpCodes.Ldarg_0);
		iLGenerator2.Emit(OpCodes.Ldarg_1);
		iLGenerator2.Emit(OpCodes.Call, methodBuilder);
		iLGenerator2.Emit(OpCodes.Ldc_I4_0);
		iLGenerator2.Emit(OpCodes.Ceq);
		iLGenerator2.Emit(OpCodes.Ret);
	}

	private static string GenerateKey(IEnumerable<DynamicProperty> dynamicProperties, bool createParameterCtor)
	{
		return string.Join("|", dynamicProperties.Select((DynamicProperty p) => Escape(p.Name) + "~" + p.Type.FullName).ToArray()) + "_" + (createParameterCtor ? "c" : string.Empty);
	}

	private static string Escape(string str)
	{
		str = str.Replace("\\", "\\\\");
		str = str.Replace("|", "\\|");
		return str;
	}

	internal static void ClearGeneratedTypes()
	{
		lock (GeneratedTypes)
		{
			GeneratedTypes.Clear();
		}
	}
}
