using System;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BimContour.Export.Domain.Settings;

public abstract class SettingsStorageBase
{
	public abstract SettingsStorageBase ReadSettings();

	public abstract void ShowAlert(string message);

	public T ReadSettings<T>(string filepath) where T : SettingsStorageBase, new()
	{
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), filepath);
		if (File.Exists(path))
		{
			StreamReader streamReader = new StreamReader(path);
			string value = streamReader.ReadToEnd();
			streamReader.Close();
			try
			{
				T val = JsonConvert.DeserializeObject<T>(value);
				if (val == null)
				{
					throw new Exception("Settings read failed");
				}
				return val;
			}
			catch (Exception)
			{
				return new T();
			}
		}
		return new T();
	}

	public abstract void WriteSettings();

	public void WriteSettings<T>(string filepath, T instance) where T : SettingsStorageBase
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), filepath);
		try
		{
			if (!File.Exists(text))
			{
				if (!Directory.Exists(Path.GetDirectoryName(text)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(text));
				}
				File.Create(text).Dispose();
			}
			StreamWriter streamWriter = new StreamWriter(text);
			streamWriter.Write(JObject.FromObject(instance).ToString());
			streamWriter.Close();
		}
		catch (Exception)
		{
			ShowAlert("Can`t Save settings file: " + text);
		}
	}
}
