using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Xml.Linq;
using Volo.Abp.Internal.Telemetry.Constants.Enums;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Contracts;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Core;

namespace Volo.Abp.Internal.Telemetry.EnvironmentInspection.Detectors;

internal sealed class RiderDetector : SoftwareDetector
{
	public override string Name => "Rider";

	public override Task<SoftwareInfo?> DetectAsync()
	{
		try
		{
			string path;
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "JetBrains");
			}
			else
			{
				path = ((!RuntimeInformation.IsOSPlatform(OSPlatform.OSX)) ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), ".config", "JetBrains") : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Library", "Application Support", "JetBrains"));
			}
			if (!Directory.Exists(path))
			{
				return Task.FromResult<SoftwareInfo>(null);
			}
			List<(string, Version)> source = (from dir in Directory.GetDirectories(path, "Rider*")
				select (!Version.TryParse(Path.GetFileName(dir).Substring("Rider".Length), out var result)) ? (Path: null, Version: null) : (Path: dir, Version: result) into x
				where x.Path != null
				select x).ToList();
			if (!source.Any())
			{
				return Task.FromResult<SoftwareInfo>(null);
			}
			(string, Version) tuple = source.OrderByDescending(((string Path, Version Version) x) => x.Version).First();
			string uiTheme = string.Empty;
			string text = Path.Combine(tuple.Item1, "options", "colors.scheme.xml");
			if (File.Exists(text))
			{
				try
				{
					string text2 = XDocument.Load(text).Descendants("global_color_scheme").FirstOrDefault()?.Attribute("name")?.Value;
					if (!text2.IsNullOrEmpty())
					{
						uiTheme = ((text2.IndexOf("dark", StringComparison.OrdinalIgnoreCase) >= 0) ? "Dark" : "Light");
					}
				}
				catch
				{
				}
			}
			return Task.FromResult(new SoftwareInfo(Name, tuple.Item2?.ToString(), uiTheme, SoftwareType.Ide));
		}
		catch (Exception)
		{
			return Task.FromResult<SoftwareInfo>(null);
		}
	}
}
