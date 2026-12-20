using System.Reflection;
using System.Reflection.Emit;

namespace System.Linq.Dynamic.Core;

internal static class AssemblyBuilderFactory
{
	public static AssemblyBuilder DefineDynamicAssembly(AssemblyName name, AssemblyBuilderAccess access)
	{
		return AssemblyBuilder.DefineDynamicAssembly(name, access);
	}
}
