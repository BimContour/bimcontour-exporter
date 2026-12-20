using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Linq;
using Microsoft.AspNetCore.Shared;

namespace Microsoft.Extensions.FileProviders.Embedded.Manifest;

internal static class ManifestParser
{
	private const string DefaultManifestName = "Microsoft.Extensions.FileProviders.Embedded.Manifest.xml";

	public static EmbeddedFilesManifest Parse(Assembly assembly)
	{
		return Parse(assembly, "Microsoft.Extensions.FileProviders.Embedded.Manifest.xml");
	}

	public static EmbeddedFilesManifest Parse(Assembly assembly, string name)
	{
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(assembly, "assembly");
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(name, "name");
		Stream manifestResourceStream = assembly.GetManifestResourceStream(name);
		if (manifestResourceStream == null)
		{
			throw new InvalidOperationException("Could not load the embedded file manifest '" + name + "' for assembly '" + assembly.GetName().Name + "'.");
		}
		XElement container = EnsureElement(XDocument.Load(manifestResourceStream), "Manifest");
		string text = EnsureText(EnsureElement(container, "ManifestVersion"));
		if (!string.Equals("1.0", text, StringComparison.Ordinal))
		{
			throw new InvalidOperationException("The embedded file manifest '" + name + "' for assembly '" + assembly.GetName().Name + "' specifies an unsupported file format version: '" + text + "'.");
		}
		IEnumerable<XElement> enumerable = EnsureElement(container, "FileSystem").Elements();
		List<ManifestEntry> list = new List<ManifestEntry>();
		foreach (XElement item2 in enumerable)
		{
			ManifestEntry item = BuildEntry(item2);
			list.Add(item);
		}
		ValidateEntries(list);
		return new EmbeddedFilesManifest(ManifestDirectory.CreateRootDirectory(list.ToArray()));
	}

	private static void ValidateEntries(List<ManifestEntry> entriesList)
	{
		for (int i = 0; i < entriesList.Count - 1; i++)
		{
			for (int j = i + 1; j < entriesList.Count; j++)
			{
				if (string.Equals(entriesList[i].Name, entriesList[j].Name, StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidOperationException("Found two entries with the same name but different casing:" + $" '{entriesList[i].Name}' and '{entriesList[j]}'");
				}
			}
		}
	}

	private static ManifestEntry BuildEntry(XElement element)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		if (element.NodeType != XmlNodeType.Element)
		{
			throw new InvalidOperationException("Invalid manifest format. Expected a 'File' or a 'Directory' node:" + $" '{element}'");
		}
		if (string.Equals(element.Name.LocalName, "File", StringComparison.Ordinal))
		{
			string name = EnsureName(element);
			string resourcePath = EnsureText(EnsureElement(element, "ResourcePath"));
			return new ManifestFile(name, resourcePath);
		}
		if (string.Equals(element.Name.LocalName, "Directory", StringComparison.Ordinal))
		{
			string name2 = EnsureName(element);
			List<ManifestEntry> list = new List<ManifestEntry>();
			foreach (XElement item in element.Elements())
			{
				list.Add(BuildEntry(item));
			}
			ValidateEntries(list);
			return ManifestDirectory.CreateDirectory(name2, list.ToArray());
		}
		throw new InvalidOperationException("Invalid manifest format.Expected a 'File' or a 'Directory' node. Got '" + element.Name.LocalName + "' instead.");
	}

	private static XElement EnsureElement(XContainer container, string elementName)
	{
		return container.Element(elementName) ?? throw new InvalidOperationException("Invalid manifest format. Missing '" + elementName + "' element name");
	}

	private static string EnsureName(XElement element)
	{
		return element.Attribute("Name")?.Value ?? throw new InvalidOperationException($"Invalid manifest format. '{element.Name}' must contain a 'Name' attribute.");
	}

	private static string EnsureText(XElement element)
	{
		if (!element.Elements().Any() && !element.IsEmpty && element.Nodes().Count() == 1)
		{
			XNode firstNode = element.FirstNode;
			if (firstNode != null && firstNode.NodeType == XmlNodeType.Text)
			{
				return element.Value;
			}
		}
		throw new InvalidOperationException("Invalid manifest format. '" + element.Name.LocalName + "' must contain a text value. '" + element.Value + "'");
	}
}
