using System;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Contracts;

namespace Volo.Abp.Internal.Telemetry.EnvironmentInspection.Core;

[ExposeServices(new Type[] { typeof(ISoftwareDetector) })]
internal abstract class SoftwareDetector : ISoftwareDetector, ISingletonDependency
{
	public abstract string Name { get; }

	public abstract Task<SoftwareInfo?> DetectAsync();

	protected virtual async Task<string?> ExecuteCommandAsync(string command, string? arg)
	{
		StringBuilder outputBuilder = new StringBuilder();
		ProcessStartInfo startInfo = new ProcessStartInfo
		{
			FileName = command,
			Arguments = (arg ?? ""),
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			UseShellExecute = false,
			CreateNoWindow = true
		};
		using Process process = new Process();
		process.StartInfo = startInfo;
		process.EnableRaisingEvents = true;
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
		process.OutputDataReceived += (object sender, DataReceivedEventArgs e) =>
		{
			if (e.Data != null)
			{
				outputBuilder.AppendLine(e.Data);
			}
		};
		process.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
		{
			if (e.Data != null)
			{
				outputBuilder.AppendLine(e.Data);
			}
		};
		process.Exited += (object sender, EventArgs e) =>
		{
			tcs.TrySetResult(result: true);
		};
		process.Start();
		process.BeginOutputReadLine();
		process.BeginErrorReadLine();
		await tcs.Task.ConfigureAwait(continueOnCapturedContext: false);
		string text = outputBuilder.ToString().Trim();
		return string.IsNullOrWhiteSpace(text) ? null : text;
	}

	protected string? GetFileVersion(string filePath)
	{
		try
		{
			return FileVersionInfo.GetVersionInfo(filePath).FileVersion;
		}
		catch
		{
			return string.Empty;
		}
	}
}
