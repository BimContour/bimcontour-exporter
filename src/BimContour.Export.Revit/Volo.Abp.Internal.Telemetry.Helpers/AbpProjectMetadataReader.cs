using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace Volo.Abp.Internal.Telemetry.Helpers;

internal static class AbpProjectMetadataReader
{
	private const string AbpPackageSearchPattern = "*.abppkg";

	private const string AbpSolutionSearchPattern = "*.abpsln";

	private const int MaxDepth = 10;

	public static AbpProjectMetaData? ReadProjectMetadata(Assembly assembly)
	{
		string location = assembly.Location;
		try
		{
			string directoryName = Path.GetDirectoryName(location);
			if (directoryName == null)
			{
				return null;
			}
			string text = FindFileUpwards(directoryName, "*.abppkg");
			if (text.IsNullOrEmpty())
			{
				return null;
			}
			AbpProjectMetaData abpProjectMetaData = ReadOrCreateMetadata(text);
			string text2 = FindFileUpwards(directoryName, "*.abpsln");
			if (!text2.IsNullOrEmpty())
			{
				abpProjectMetaData.AbpSlnPath = text2;
			}
			return abpProjectMetaData;
		}
		catch
		{
			return null;
		}
	}

	private static AbpProjectMetaData ReadOrCreateMetadata(string packagePath)
	{
		string json = File.ReadAllText(packagePath);
		AbpProjectMetaData abpProjectMetaData = new AbpProjectMetaData();
		using JsonDocument jsonDocument = JsonDocument.Parse(json, new JsonDocumentOptions
		{
			AllowTrailingCommas = true
		});
		JsonElement rootElement = jsonDocument.RootElement;
		if (TryGetProjectId(rootElement, out var projectId))
		{
			abpProjectMetaData.ProjectId = projectId;
		}
		else
		{
			abpProjectMetaData.ProjectId = Guid.NewGuid();
			WriteProjectIdToPackageFile(rootElement, packagePath, abpProjectMetaData.ProjectId.Value);
		}
		if (rootElement.TryGetProperty("role", out var value) && value.ValueKind == JsonValueKind.String)
		{
			abpProjectMetaData.Role = value.GetString();
		}
		return abpProjectMetaData;
	}

	private static void WriteProjectIdToPackageFile(JsonElement root, string packagePath, Guid projectId)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(memoryStream, new JsonWriterOptions
		{
			Indented = true
		}))
		{
			utf8JsonWriter.WriteStartObject();
			if (root.ValueKind == JsonValueKind.Object)
			{
				foreach (JsonProperty item in root.EnumerateObject())
				{
					if (item.Name != "projectId")
					{
						item.WriteTo(utf8JsonWriter);
					}
				}
			}
			utf8JsonWriter.WriteString("projectId", projectId.ToString());
			utf8JsonWriter.WriteEndObject();
		}
		string contents = Encoding.UTF8.GetString(memoryStream.ToArray());
		File.WriteAllText(packagePath, contents);
	}

	private static string? FindFileUpwards(string startingDir, string searchPattern)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(startingDir);
		int num = 0;
		while (directoryInfo != null && num < 10)
		{
			FileInfo fileInfo = directoryInfo.GetFiles(searchPattern).FirstOrDefault();
			if (fileInfo != null)
			{
				return fileInfo.FullName;
			}
			directoryInfo = directoryInfo.Parent;
			num++;
		}
		return null;
	}

	private static bool TryGetProjectId(JsonElement element, out Guid projectId)
	{
		if (element.TryGetProperty("projectId", out var value) && value.ValueKind == JsonValueKind.String && Guid.TryParse(value.GetString(), out projectId))
		{
			return true;
		}
		projectId = Guid.Empty;
		return false;
	}
}
