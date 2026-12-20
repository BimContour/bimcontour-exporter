using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Volo.Abp.Internal.Telemetry.Constants.Enums;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Contracts;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Core;

namespace Volo.Abp.Internal.Telemetry.EnvironmentInspection.Detectors;

internal sealed class VisualStudioDetector : SoftwareDetector
{
	public override string Name => "Visual Studio";

	public override Task<SoftwareInfo?> DetectAsync()
	{
		string visualStudioVersionViaVsWhere = GetVisualStudioVersionViaVsWhere();
		string visualStudioTheme = GetVisualStudioTheme();
		if (visualStudioVersionViaVsWhere == null)
		{
			return Task.FromResult<SoftwareInfo>(null);
		}
		return Task.FromResult(new SoftwareInfo(Name, visualStudioVersionViaVsWhere, visualStudioTheme, SoftwareType.Ide));
	}

	private string? GetVisualStudioVersionViaVsWhere()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Microsoft Visual Studio", "Installer", "vswhere.exe");
		if (!File.Exists(text))
		{
			return null;
		}
		Process process = new Process();
		process.StartInfo = new ProcessStartInfo
		{
			FileName = text,
			Arguments = "-latest -property catalog_productDisplayVersion",
			RedirectStandardOutput = true,
			UseShellExecute = false,
			CreateNoWindow = true
		};
		process.Start();
		string text2 = process.StandardOutput.ReadToEnd().Trim();
		process.WaitForExit();
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return text2;
		}
		return null;
	}

	private string? GetVisualStudioTheme()
	{
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "VisualStudio");
		if (!Directory.Exists(path))
		{
			return null;
		}
		string text = Directory.GetFiles(path, "CurrentSettings*.vssettings", SearchOption.AllDirectories).OrderByDescending(File.GetLastWriteTime).FirstOrDefault();
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		try
		{
			return (XDocument.Load(text).Descendants("Theme").FirstOrDefault()?.Attribute("Id")?.Value)?.ToUpperInvariant() switch
			{
				"{1DED0138-47CE-435E-84EF-9EC1F439B749}" => "Dark", 
				"{DE3DBBCD-F642-433C-8353-8F1DF4370ABA}" => "Light", 
				"{2DED0138-47CE-435E-84EF-9EC1F439B749}" => "Blue", 
				_ => "Unknown", 
			};
		}
		catch
		{
			return null;
		}
	}
}
