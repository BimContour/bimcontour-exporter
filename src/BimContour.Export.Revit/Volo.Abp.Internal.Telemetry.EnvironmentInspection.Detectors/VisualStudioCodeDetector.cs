using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using Volo.Abp.Internal.Telemetry.Constants.Enums;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Contracts;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Core;

namespace Volo.Abp.Internal.Telemetry.EnvironmentInspection.Detectors;

internal sealed class VisualStudioCodeDetector : SoftwareDetector
{
	public override string Name => "Visual Studio Code";

	public override async Task<SoftwareInfo?> DetectAsync()
	{
		string text = null;
		string path;
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
			string folderPath2 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
			text = new string[2]
			{
				Path.Combine(folderPath, "Programs", "Microsoft VS Code"),
				Path.Combine(folderPath2, "Microsoft VS Code")
			}.FirstOrDefault(Directory.Exists);
			path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Code", "User", "globalStorage", "storage.json");
		}
		else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
		{
			string text2 = "/Applications/Visual Studio Code.app";
			if (Directory.Exists(text2))
			{
				text = text2;
			}
			path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Library", "Application Support", "Code", "User", "globalStorage", "storage.json");
		}
		else
		{
			string text3 = "/usr/share/code";
			if (Directory.Exists(text3))
			{
				text = text3;
			}
			path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), ".config", "Code", "User", "globalStorage", "storage.json");
		}
		if (text == null)
		{
			return null;
		}
		Version version = null;
		string path2 = (RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? Path.Combine(text, "Contents", "Resources", "app", "product.json") : Path.Combine(text, "resources", "app", "product.json"));
		if (File.Exists(path2))
		{
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(path2), new JsonDocumentOptions
				{
					AllowTrailingCommas = true
				});
				if (jsonDocument.RootElement.TryGetProperty("version", out var value) && Version.TryParse(value.GetString(), out var result))
				{
					version = result;
				}
			}
			catch
			{
			}
		}
		if (version == null)
		{
			return null;
		}
		string uiTheme = "Unknown";
		if (File.Exists(path))
		{
			try
			{
				using JsonDocument jsonDocument2 = JsonDocument.Parse(File.ReadAllText(path), new JsonDocumentOptions
				{
					AllowTrailingCommas = true
				});
				if (jsonDocument2.RootElement.TryGetProperty("theme", out var value2))
				{
					string text4 = value2.GetString() ?? "";
					if (text4.IndexOf("dark", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						uiTheme = "Dark";
					}
					else if (text4.IndexOf("light", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						uiTheme = "Light";
					}
				}
			}
			catch
			{
			}
		}
		return new SoftwareInfo(Name, version?.ToString(), uiTheme, SoftwareType.Ide);
	}
}
