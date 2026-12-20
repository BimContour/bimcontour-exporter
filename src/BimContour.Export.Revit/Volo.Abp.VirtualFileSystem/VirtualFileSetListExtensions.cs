using System;
using System.IO;
using System.Reflection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.FileProviders.Physical;
using Volo.Abp.VirtualFileSystem.Embedded;
using Volo.Abp.VirtualFileSystem.Physical;

namespace Volo.Abp.VirtualFileSystem;

internal static class VirtualFileSetListExtensions
{
	public static void AddEmbedded<T>(this VirtualFileSetList list, string? baseNamespace = null, string? baseFolder = null)
	{
		Check.NotNull(list, "list");
		Assembly assembly = typeof(T).Assembly;
		IFileProvider fileProvider = CreateFileProvider(assembly, baseNamespace, baseFolder);
		list.Add(new EmbeddedVirtualFileSetInfo(fileProvider, assembly, baseFolder));
	}

	public static void AddPhysical(this VirtualFileSetList list, string root, ExclusionFilters exclusionFilters = ExclusionFilters.Sensitive)
	{
		Check.NotNull(list, "list");
		Check.NotNullOrWhiteSpace(root, "root");
		PhysicalFileProvider fileProvider = new PhysicalFileProvider(root, exclusionFilters);
		list.Add(new PhysicalVirtualFileSetInfo(fileProvider, root));
	}

	private static IFileProvider CreateFileProvider(Assembly assembly, string? baseNamespace = null, string? baseFolder = null)
	{
		Check.NotNull(assembly, "assembly");
		if (assembly.GetManifestResourceInfo("Microsoft.Extensions.FileProviders.Embedded.Manifest.xml") == null)
		{
			return new AbpEmbeddedFileProvider(assembly, baseNamespace);
		}
		if (baseFolder == null)
		{
			return new ManifestEmbeddedFileProvider(assembly);
		}
		return new ManifestEmbeddedFileProvider(assembly, baseFolder);
	}

	public static void ReplaceEmbeddedByPhysical<T>(this VirtualFileSetList fileSets, string physicalPath)
	{
		fileSets.ReplaceEmbeddedByPhysical<T>(physicalPath, ExclusionFilters.Sensitive);
	}

	public static void ReplaceEmbeddedByPhysical<T>(this VirtualFileSetList fileSets, string physicalPath, ExclusionFilters exclusionFilters)
	{
		Check.NotNull(fileSets, "fileSets");
		Check.NotNullOrWhiteSpace(physicalPath, "physicalPath");
		Assembly assembly = typeof(T).Assembly;
		for (int i = 0; i < fileSets.Count; i++)
		{
			if (fileSets[i] is EmbeddedVirtualFileSetInfo embeddedVirtualFileSetInfo && embeddedVirtualFileSetInfo.Assembly == assembly)
			{
				string text = physicalPath;
				if (!embeddedVirtualFileSetInfo.BaseFolder.IsNullOrEmpty())
				{
					text = Path.Combine(text, embeddedVirtualFileSetInfo.BaseFolder);
				}
				fileSets[i] = new PhysicalVirtualFileSetInfo(new PhysicalFileProvider(text, exclusionFilters), text);
			}
		}
	}
}
