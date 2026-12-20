using System.IO;
using System.Reflection;
using Microsoft.AspNetCore.Shared;

namespace Microsoft.Extensions.Localization;

internal class AssemblyWrapper
{
	public Assembly Assembly { get; }

	public virtual string FullName => Assembly.FullName;

	public AssemblyWrapper(Assembly assembly)
	{
		ArgumentNullThrowHelper.ThrowIfNull(assembly, "assembly");
		Assembly = assembly;
	}

	public virtual Stream? GetManifestResourceStream(string name)
	{
		return Assembly.GetManifestResourceStream(name);
	}
}
