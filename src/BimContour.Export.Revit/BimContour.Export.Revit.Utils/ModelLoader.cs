using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;

namespace BimContour.Export.Revit.Utils;

public class ModelLoader
{
	public (string, bool) LoadModel(string fileAddress)
	{
		if (new Regex("(http|https):[^\\s]*").IsMatch(fileAddress))
		{
			return (DownloadModel(fileAddress), false);
		}
		return (fileAddress, true);
	}

	public string DownloadModel(string url)
	{
		try
		{
			string path = Process.GetCurrentProcess().Id.ToString();
			string text = Path.Combine(SettingsStorage.Instance.Export.LocalPathToSaveExportModel, path, Guid.NewGuid().ToString(), Guid.NewGuid().ToString() + ".rvt");
			Directory.CreateDirectory(Path.GetDirectoryName(text));
			using (WebClient webClient = new WebClient())
			{
				webClient.DownloadFile(new Uri(url), text);
			}
			return text;
		}
		catch (Exception innerException)
		{
			throw new Exception("Unable to download the model with provided URL " + url, innerException);
		}
	}
}
